using System.IO.Compression;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Domain.Constants;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace WebApi.Tests;

public sealed class TeacherPayrollTests
{
    private const string Route = "/api/reports/cadfpreg/teacher-payroll";
    private const string Master = @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=true;TrustServerCertificate=true";

    [LocalDbFact]
    public async Task Payroll_combines_catalogs_applies_payment_rules_and_exports_the_selected_teachers()
    {
        var database = "SADTeacherPayroll_" + Guid.NewGuid().ToString("N");
        var connection = new SqlConnectionStringBuilder(Master) { InitialCatalog = database }.ConnectionString;
        await using var master = new SqlConnection(Master);
        await master.OpenAsync();
        await Execute(master, $"CREATE DATABASE [{database}]");
        try
        {
            await using (var sql = new SqlConnection(connection))
            {
                await sql.OpenAsync();
                await Execute(sql, "CREATE SCHEMA SAD");
                await Execute(sql, Seed);
                await Execute(sql, """
                    CREATE PROCEDURE dbo.spRec_PeriodosAcademicosXTipo @Tipo varchar(20), @Escuela varchar(30), @Limite varchar(20)
                    AS
                    SELECT Periodo, PeriodoLargo FROM (VALUES ('20241', 'Período 2024'), ('20242', 'Otro período 2024'),
                        ('20251', 'Período 2025')) AS p(Periodo, PeriodoLargo)
                    WHERE @Tipo = 'PERÍODO' AND @Escuela = 'PREGRADO' AND @Limite = '19000';
                    """);
            }

            using var tokens = new TokenFactory();
            using var host = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:AppConfig"] = "",
                    ["ConnectionStrings:Sad"] = connection
                }));
                builder.ConfigureServices(services =>
                {
                    tokens.Configure(services);
                    tokens.UseClient(services, "SADInformes");
                });
            });
            using var client = host.CreateClient();
            client.SetBearer(tokens.CreateToken("SADInformes", "PERMISSION_" + Permission.REPORT_ACCESS));
            foreach (var endpoint in new[] { "/filters", "/report", "/export" })
            {
                using var forbidden = await client.GetAsync(Route + endpoint);
                Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
            }
            client.SetBearer(tokens.CreateToken("SADInformes", "PERMISSION_" + Permission.REPORT_ACCESS,
                "PERMISSION_" + Permission.REPORT_VIEW_CADFPREG));

            var filters = await client.GetFromJsonAsync<JsonElement>(Route + "/filters");
            Assert.Equal("20241", filters.GetProperty("data").GetProperty("defaultPeriod").GetString());
            using var invalid = await client.GetAsync(Route + "/report?period=%25");
            Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);

            var report = await client.GetFromJsonAsync<JsonElement>(Route + "/report?period=20241");
            var teachers = report.GetProperty("data").GetProperty("rows").EnumerateArray().ToArray();
            Assert.Equal(2, teachers.Length);
            var teacher = teachers[0];
            Assert.Equal("Doctorado", teacher.GetProperty("degree").GetString());
            Assert.Equal("Economía", teacher.GetProperty("department").GetString());
            Assert.Equal("PART TIME", teacher.GetProperty("rank").GetString());
            Assert.Equal("ana@fen.uchile.cl", teacher.GetProperty("email").GetString());
            var courses = teacher.GetProperty("courses").EnumerateArray().ToArray();
            Assert.Equal(["NUEVA", "NUEVA", "VIEJA"], courses.Select(course => course.GetProperty("code").GetString()));
            Assert.Equal(["COMPLETO", "MEDIO PAGO", "UN TERCIO DE PAGO"],
                courses.Select(course => course.GetProperty("payment").GetString()));
            Assert.Equal("CORE", courses[0].GetProperty("core").GetString());
            Assert.Equal("SÍ", courses[0].GetProperty("oneClassPerWeek").GetString());
            Assert.Equal("", courses[1].GetProperty("oneClassPerWeek").GetString());
            Assert.Equal("PART TIME", teachers[1].GetProperty("department").GetString());

            var export = Route + "/export?period=20241&search=ana&format=";
            var csv = await client.GetByteArrayAsync(export + "csv");
            Assert.True(csv.AsSpan().StartsWith(Encoding.UTF8.Preamble));
            var text = Encoding.UTF8.GetString(csv);
            Assert.Contains("\"'=Ana\"", text);
            Assert.Contains("1 clase a la semana (3)", text);
            Assert.DoesNotContain("Beto", text);

            using var workbook = new ZipArchive(new MemoryStream(await client.GetByteArrayAsync(export + "xlsx")));
            using var worksheet = new StreamReader(workbook.GetEntry("xl/worksheets/sheet1.xml")!.Open());
            var xml = await worksheet.ReadToEndAsync();
            Assert.Contains("r=\"AA1\"", xml);
            Assert.Contains("VIEJA", xml);
            Assert.DoesNotContain("Beto", xml);

            var pdf = await client.GetByteArrayAsync(export + "pdf");
            Assert.True(pdf.AsSpan().StartsWith("%PDF-"u8));

            await using var changedCalendar = new SqlConnection(connection);
            await changedCalendar.OpenAsync();
            await Execute(changedCalendar, "UPDATE dbo.Periodos_Academicos SET FinPeriodo = DATEADD(day, -1, CAST(GETDATE() AS date)) WHERE Periodo = '20241'");
            var withoutActiveSemester = await client.GetFromJsonAsync<JsonElement>(Route + "/filters");
            Assert.Equal(JsonValueKind.Null, withoutActiveSemester.GetProperty("data").GetProperty("defaultPeriod").ValueKind);
        }
        finally
        {
            using var pooled = new SqlConnection(connection);
            SqlConnection.ClearPool(pooled);
            await Execute(master, $"ALTER DATABASE [{database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{database}];");
        }
    }

    private static async Task Execute(SqlConnection sql, string command)
    {
        using var statement = new SqlCommand(command, sql);
        await statement.ExecuteNonQueryAsync();
    }

    private sealed class LocalDbFactAttribute : FactAttribute
    {
        public LocalDbFactAttribute()
        {
            if (Environment.GetEnvironmentVariable("SAD_PAYROLL_LOCALDB_TESTS") != "1")
                Skip = "Set SAD_PAYROLL_LOCALDB_TESTS=1 to use SQL Server LocalDB.";
        }
    }

    private const string Seed = """
        CREATE TABLE dbo.Personas (Cod_Persona varchar(20), Nombre1 varchar(50), Nombre2 varchar(50),
            Apellido1 varchar(50), Apellido2 varchar(50), UName varchar(50));
        CREATE TABLE dbo.Cursos (Periodo varchar(20), Cod_Catedra varchar(30), Cod_Seccion varchar(2), Eliminado bit, PDCore bit);
        CREATE TABLE dbo.Cursos_Profesores (Periodo varchar(20), Cod_Catedra varchar(30), Cod_Seccion varchar(2),
            Cod_Profesor varchar(20), Tipo varchar(20), HorasDedicadas float NULL);
        CREATE TABLE dbo.Docentes (Cod_Persona varchar(20), Departamento varchar(100),
            DepartamentoVigente varchar(100), Jerarquia varchar(50));
        CREATE TABLE dbo.Clases (Periodo varchar(20), Cod_Catedra varchar(30), Cod_Seccion varchar(2), Tipo varchar(10));
        CREATE TABLE SAD.Catedra (IdCatedra int, Cod_Catedra varchar(30) COLLATE Modern_Spanish_CI_AS, IdArea int, Catedra varchar(300));
        CREATE TABLE SAD.PlanEstudioCatedra (IdPlanEstudioCatedra int, IdCatedra int);
        CREATE TABLE SAD.Area (IdArea int, Descripcion varchar(255));
        CREATE TABLE dbo.Catedras (Cod_Catedra varchar(30), Area varchar(50), Nom_Catedra nvarchar(300));
        CREATE TABLE dbo.Areas_Catedras (Area varchar(50), Descripcion varchar(255));
        CREATE TABLE dbo.Curriculum_Formacion_Academica (Formacion_Academica_ID int, Cod_Persona varchar(20),
            Cargo_Nombre varchar(255), Cargo_Tipo_ID int, Estado_ID int);
        CREATE TABLE dbo.Curriculum_Formacion_Academica_Cargo_Tipo (Cargo_Tipo_ID int, Jerarquia varchar(30));
        CREATE TABLE dbo.Periodos_Academicos (Periodo varchar(20), Tipo varchar(20), InicioPeriodo datetime, FinPeriodo datetime);
        DECLARE @today date = CAST(GETDATE() AS date);
        INSERT dbo.Periodos_Academicos VALUES
            ('20241','SEMESTRAL',DATEADD(minute, 720, CAST(@today AS datetime)),DATEADD(minute, 750, CAST(@today AS datetime))),
            ('20251','SEMESTRAL',DATEADD(day, 1, @today),DATEADD(day, 120, @today)),
            ('20242','OTRO',@today,@today);
        INSERT dbo.Personas VALUES ('1-9','=Ana',NULL,'Pérez',NULL,'ana'), ('2-7','Beto',NULL,'Lagos',NULL,NULL);
        INSERT dbo.Docentes VALUES ('1-9','Economía','SIN DATOS','PENDIENTE');
        INSERT SAD.Area VALUES (1,'Economía');
        INSERT SAD.Catedra VALUES (1,'NUEVA',1,'Econometría');
        INSERT SAD.PlanEstudioCatedra VALUES (1,1),(2,1);
        INSERT dbo.Areas_Catedras VALUES ('E','Economía');
        INSERT dbo.Catedras VALUES ('NUEVA','E',N'Econometría'),('VIEJA','E',N'Estadística'),('ENMEM010','E',N'Excluida');
        INSERT dbo.Cursos VALUES ('20241','NUEVA','01',0,1),('20241','NUEVA','02',0,0),('20241','VIEJA','01',0,0),
            ('20241','VIEJA','02',1,0),('20241','ENMEM010','01',0,0),('20251','NUEVA','01',0,0);
        INSERT dbo.Cursos_Profesores VALUES ('20241','NUEVA','01','1-9','CATEDRA',21),('20241','NUEVA','02','1-9','CATEDRA',21),
            ('20241','VIEJA','01','1-9','CATEDRA',7),('20241','VIEJA','02','1-9','CATEDRA',42),('20241','ENMEM010','01','1-9','CATEDRA',42),
            ('20241','NUEVA','01','1-9','AYUDANTIA',42),('20251','NUEVA','01','1-9','CATEDRA',42),
            ('20241','VIEJA','01','2-7','CATEDRA',NULL);
        INSERT dbo.Clases VALUES ('20241','NUEVA','01','CATEDRA'),('20241','NUEVA','01','AYUDANTIA'),
            ('20241','NUEVA','02','CATEDRA'),('20241','NUEVA','02','CATEDRA');
        INSERT dbo.Curriculum_Formacion_Academica_Cargo_Tipo VALUES (1,'1'),(2,'2'),(3,'3');
        INSERT dbo.Curriculum_Formacion_Academica VALUES (1,'1-9','Magíster',1,2),(2,'1-9','Doctorado',2,2),(3,'1-9','Pendiente',3,1);
        """;
}
