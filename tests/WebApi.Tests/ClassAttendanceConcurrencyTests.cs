using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Application.Reports.TeachingManagement.ClassAttendance.Commands.UpdateClassAttendance;
using Application.Reports.TeachingManagement.ClassAttendance.Common;
using Domain.Common;
using Domain.Constants;
using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace WebApi.Tests;

public sealed class ClassAttendanceConcurrencyTests
{
    private const string MasterConnection = @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=true;TrustServerCertificate=true";
    private const string Route = "/api/reports/teaching-management/class-attendance";
    private static readonly ClassAttendanceFilterDTO Filters = new("TODOS", "2024-05-15", "2024-05-15", "PREGRADO", "all");

    [LocalDbTheory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task Concurrent_batches_commit_each_accepted_activity_once(bool alreadyRegistered, bool mixedBatch)
    {
        var database = "SADAttendanceConcurrency_" + Guid.NewGuid().ToString("N");
        var connection = new SqlConnectionStringBuilder(MasterConnection) { InitialCatalog = database }.ConnectionString;
        await using var master = new SqlConnection(MasterConnection);
        await master.OpenAsync();
        await Execute(master, $"CREATE DATABASE [{database}]");
        try
        {
            await Seed(connection, alreadyRegistered, mixedBatch);
            var barrier = new SaveBarrier();
            using var tokens = new TokenFactory();
            using var host = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["ConnectionStrings:AppConfig"] = "",
                        ["ConnectionStrings:Sad"] = connection,
                    }));
                builder.ConfigureServices(services =>
                {
                    services.AddDbContext<SadContext>(options => options.AddInterceptors(barrier));
                    tokens.Configure(services);
                    tokens.UseClient(services, "SADInformes");
                });
            });
            using var first = CreateClient(host, tokens, "operador-1");
            using var second = CreateClient(host, tokens, "operador-2");
            var report = await first.GetFromJsonAsync<JsonElement>(
                Route + "/report?from=2024-05-15&to=2024-05-15&courseStatus=all");
            var versions = report.GetProperty("data").GetProperty("rows").EnumerateArray()
                .ToDictionary(row => row.GetProperty("id").GetInt32(), row => row.GetProperty("version").GetString());
            var firstChanges = new List<ClassAttendanceChangeDTO> { new(11, true, null, versions[11]) };
            var secondChanges = new List<ClassAttendanceChangeDTO> { new(11, false, "ausencia", versions[11]) };
            if (mixedBatch)
            {
                firstChanges.Add(new(12, true, null, versions[12]));
                secondChanges.Add(new(13, false, "ausencia", versions[13]));
            }

            var responses = await Task.WhenAll(
                first.PostAsJsonAsync(Route + "/save", new UpdateClassAttendanceRequestDTO(Filters, firstChanges.ToArray())),
                second.PostAsJsonAsync(Route + "/save", new UpdateClassAttendanceRequestDTO(Filters, secondChanges.ToArray())));
            using var firstResponse = responses[0];
            using var secondResponse = responses[1];
            var statuses = responses.Select(response => response.StatusCode).Order().ToArray();
            Assert.True(statuses.SequenceEqual([HttpStatusCode.OK, HttpStatusCode.Conflict]),
                $"Responses: {string.Join(", ", statuses)}. Save errors: {string.Join(Environment.NewLine, barrier.Errors)}");
            var rejected = Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Conflict);
            var result = await rejected.Content.ReadFromJsonAsync<ApiResponse<UpdateClassAttendanceResultDTO>>();
            Assert.Equal(mixedBatch ? 1 : 0, result!.Data.Saved);
            Assert.Equal(new[] { 11 }, result.Data.Conflicts);

            var winner = firstResponse.IsSuccessStatusCode ? "operador-1" : "operador-2";
            await using var verification = new SadContext(new DbContextOptionsBuilder<SadContext>()
                .UseSqlServer(connection).Options);
            var marks = await verification.AsistenciaClases.AsNoTracking().OrderBy(row => row.IdActividad).ToArrayAsync();
            var audit = await verification.AsistenciaClasesAuditoria.AsNoTracking().OrderBy(row => row.IdActividad).ToArrayAsync();
            Assert.Equal(mixedBatch ? [11, 12, 13] : new[] { 11 }, marks.Select(row => row.IdActividad));
            Assert.Equal(winner, marks[0].Usuario);
            if (mixedBatch)
            {
                Assert.Equal("operador-1", marks[1].Usuario);
                Assert.Equal("operador-2", marks[2].Usuario);
            }
            Assert.Equal(marks.Select(row => (row.IdActividad, row.Asistencia, row.Observaciones, row.Usuario, row.Fecha)),
                audit.Select(row => (row.IdActividad, row.Asistencia, row.Observaciones, row.Usuario, (DateTime?)row.Fecha)));
        }
        finally
        {
            using var pooled = new SqlConnection(connection);
            SqlConnection.ClearPool(pooled);
            await Execute(master, $"ALTER DATABASE [{database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{database}];");
        }
    }

    private static HttpClient CreateClient(WebApplicationFactory<Program> host, TokenFactory tokens, string username)
    {
        var client = host.CreateClient();
        client.SetBearer(tokens.CreateTokenWithUser("SADInformes", username, "PERMISSION_" + Permission.REPORT_ACCESS,
            "PERMISSION_" + Permission.REPORT_VIEW_TEACHING_MANAGEMENT, "PERMISSION_" + Permission.REPORT_EDIT_CLASS_ATTENDANCE));
        return client;
    }

    private static async Task Seed(string connection, bool alreadyRegistered, bool mixedBatch)
    {
        await using var sql = new SqlConnection(connection);
        await sql.OpenAsync();
        await Execute(sql, """
            CREATE TABLE dbo.Sector (IdSector int PRIMARY KEY, CodSector varchar(50), NombreSector varchar(300), Estado bit);
            CREATE TABLE dbo.Salas (Cod_Sala varchar(15) PRIMARY KEY, Sector varchar(50));
            CREATE TABLE dbo.Cursos (Periodo varchar(20), Cod_Catedra varchar(30), Cod_Seccion varchar(2), Coordinacion varchar(10), Termino datetime);
            CREATE TABLE dbo.Catedras (Cod_Catedra varchar(30) PRIMARY KEY, Nom_Catedra varchar(60));
            CREATE TABLE dbo.UnidadesResponsablesCursos (Coordinacion varchar(10) PRIMARY KEY, Escuela varchar(100));
            CREATE TABLE dbo.Actividades (Id int PRIMARY KEY, Tipo varchar(30), Desde datetime, Hasta datetime, Periodo varchar(20),
                Cod_Catedra varchar(30), Cod_Seccion varchar(2), Eliminada int);
            CREATE TABLE dbo.AsistenciaClases (Id_Actividad int PRIMARY KEY, Asistencia bit NULL, Observaciones varchar(500) NULL,
                Usuario varchar(20) NULL, Fecha datetime NULL);
            CREATE TABLE dbo.AsistenciaClases_Auditoria (Id_Actividad int NULL, Asistencia bit NULL, Observaciones varchar(500) NULL,
                Usuario varchar(20) NULL, Fecha datetime NULL);

            INSERT dbo.Sector VALUES (1, 'NORTE', 'Norte', 1);
            INSERT dbo.Salas VALUES ('F101', 'NORTE');
            INSERT dbo.Catedras VALUES ('CUR1', 'Curso de prueba');
            INSERT dbo.Cursos VALUES ('2024A', 'CUR1', '1', 'U1', '2024-06-01');
            INSERT dbo.UnidadesResponsablesCursos VALUES ('U1', 'PREGRADO');
            INSERT dbo.Actividades VALUES (11, 'AYUDANTÍA', '2024-05-15T10:00:00', '2024-05-15T11:00:00', '2024A', 'CUR1', '1', 0);
            """);
        await Execute(sql, "CREATE FUNCTION dbo.ActividadSalas(@Id int, @Modo int) RETURNS varchar(50) AS BEGIN RETURN 'F101'; END");
        await Execute(sql, "CREATE FUNCTION dbo.ProfesoresCurso(@Periodo varchar(20), @Catedra varchar(30), @Seccion varchar(2), @Modo int) RETURNS varchar(50) AS BEGIN RETURN 'Docente'; END");
        if (alreadyRegistered)
            await Execute(sql, "INSERT dbo.AsistenciaClases VALUES (11, 0, 'no_marcada', 'original', '2024-05-15T09:00:00');");
        if (mixedBatch)
            await Execute(sql, """
                INSERT dbo.Actividades VALUES
                    (12, 'AYUDANTÍA', '2024-05-15T11:00:00', '2024-05-15T12:00:00', '2024A', 'CUR1', '1', 0),
                    (13, 'AYUDANTÍA', '2024-05-15T12:00:00', '2024-05-15T13:00:00', '2024A', 'CUR1', '1', 0);
                """);
    }

    private static async Task Execute(SqlConnection connection, string command)
    {
        using var sql = new SqlCommand(command, connection);
        await sql.ExecuteNonQueryAsync();
    }

    private sealed class SaveBarrier : SaveChangesInterceptor
    {
        private readonly TaskCompletionSource _ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _arrivals;
        public ConcurrentQueue<Exception> Errors { get; } = new();

        public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
        {
            Errors.Enqueue(eventData.Exception);
            return Task.CompletedTask;
        }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (Interlocked.Increment(ref _arrivals) == 2) _ready.TrySetResult();
            await _ready.Task.WaitAsync(TimeSpan.FromSeconds(10), cancellationToken);
            return result;
        }
    }

    private sealed class LocalDbTheoryAttribute : TheoryAttribute
    {
        public LocalDbTheoryAttribute()
        {
            if (Environment.GetEnvironmentVariable("SAD_ATTENDANCE_LOCALDB_TESTS") != "1")
                Skip = "Set SAD_ATTENDANCE_LOCALDB_TESTS=1 to use SQL Server LocalDB.";
        }
    }
}
