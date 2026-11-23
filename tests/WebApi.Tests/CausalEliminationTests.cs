using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Application.Common.Interfaces;
using Application.Reports.Regulation.CausalElimination.Commands.SaveCausalElimination;
using Application.Reports.Regulation.CausalElimination.Queries.GetCausalElimination;
using Application.Reports.Regulation.CausalElimination.Queries.GetCausalEliminationFilters;
using Domain.Common;
using Domain.Entities.Sad.Sp;
using Domain.Entities.Sad.Tables.dbo;
using Infrastructure.Data;
using Infrastructure.Services;
using WebApi.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace WebApi.Tests;

public sealed class CausalEliminationTests
{
    private const string FiltersRoute = "/api/reports/regulation/causal-elimination/filters";
    private const string ReportRoute = "/api/reports/regulation/causal-elimination/report";
    private const string ConfirmRoute = "/api/reports/regulation/causal-elimination/confirm";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string View = "PERMISSION_REPORT_VIEW_REGULATION";
    private const string Edit = "PERMISSION_REPORT_EDIT_CAUSAL_CONFIRMATION";

    [Fact]
    public async Task Filters_use_the_legacy_period_call()
    {
        using var data = Data();
        var procedures = new Procedures(data);
        var response = await new GetCausalEliminationFiltersHandler(procedures, new ApiResponseService())
            .Handle(new GetCausalEliminationFilters(), default);

        Assert.Equal(("20040", 0, "NO", "SEMESTRAL"), procedures.ReceivedFilter);
        Assert.Equal(new[] { ("20252", "20252") },
            response.Data.Periods.Select(option => (option.Value, option.Text)).ToArray());
    }

    [Fact]
    public async Task Report_maps_the_legacy_columns_and_flags()
    {
        using var data = Data();
        var procedures = new Procedures(data) { Confirmed = true };
        var response = await new GetCausalEliminationHandler(procedures, new ApiResponseService())
            .Handle(new GetCausalElimination(" 20252 "), default);

        Assert.Equal("20252", procedures.ReceivedPeriod);
        var row = Assert.Single(response.Data.Rows, item => item.StudentCode == "A1");
        Assert.Equal(("A1", "PEREZ SOTO ANA", "IC", "REGULAR  Motivo"),
            (row.StudentCode, row.Name, row.Career, row.Situation));
        Assert.True(row.AproboMenosUdPrimerSem);
        Assert.True(row.ReproboMas100Ud);
        Assert.True(row.MasDe8Anios);
        Assert.True(row.Confirmed);
        Assert.Equal(("usuario", "24-07-2026 10:00"), (row.Responsible, row.ConfirmedAt));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("123456")]
    public async Task Report_rejects_an_invalid_period(string? period)
    {
        using var data = Data();
        var procedures = new Procedures(data);
        var error = await Assert.ThrowsAsync<ArgumentException>(() =>
            new GetCausalEliminationHandler(procedures, new ApiResponseService())
                .Handle(new GetCausalElimination(period), default));
        Assert.Equal("El período no es válido.", error.Message);
        Assert.Equal(0, procedures.ReportCalls);
    }

    [Fact]
    public void Auth_service_uses_the_actor_username_for_audit()
    {
        var http = new DefaultHttpContext();
        http.User = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim("preferred_username", "preferred"),
            new Claim("actor_username", "actor"),
        ], "test"));
        var service = new AuthService(new HttpContextAccessor { HttpContext = http });

        Assert.Equal("preferred", service.UserName);
        Assert.Equal("actor", service.AuditUserName);
    }

    [Fact]
    public async Task Confirm_writes_all_sixteen_parameters_and_the_causal_situation()
    {
        using var data = Data();
        var procedures = new Procedures(data);
        var email = new Sender();
        var response = await Handler(procedures, data, email).Handle(
            new SaveCausalElimination(
                new(" A1 ", " 20252 ", true, false, true, false, true, false, false, false, false, false, "confirm"),
                "usuario", "10.0.0.9"), default);

        var write = Assert.Single(procedures.Writes);
        Assert.Equal(new Write("A1", "20252", true, false, true, false, true, false, false,
            false, false, false, "usuario", "10.0.0.9", "CONFIRMACION CAUSAL ELIMINACION",
            "EN CAUSAL DE ELIMINACION"), write);
        Assert.True(response.Data.EmailSent);
    }

    [Fact]
    public async Task No_confirm_forces_false_and_clears_the_situation()
    {
        using var data = Data();
        var procedures = new Procedures(data);
        await Handler(procedures, data, new Sender()).Handle(
            new SaveCausalElimination(
                new("A1", "20252", true, true, true, true, true, true, true, true, true, true, "no-confirm"),
                "usuario", ""), default);

        var write = Assert.Single(procedures.Writes);
        Assert.False(write.PrimerSem);
        Assert.False(write.SemNormal);
        Assert.Equal("", write.Situation);
        Assert.Equal("CONFIRMACION CAUSAL ELIMINACION", write.Process);
    }

    [Fact]
    public async Task Edit_requires_a_previously_confirmed_row_with_causal()
    {
        using var data = Data();
        var procedures = new Procedures(data);
        var error = await Assert.ThrowsAsync<ArgumentException>(() =>
            Handler(procedures, data, new Sender()).Handle(
                new SaveCausalElimination(
                    new("A1", "20252", true, false, false, false, false, false, false, false, false, false, "edit"),
                    "usuario", ""), default));

        Assert.Equal("El registro seleccionado no está confirmado con causal.", error.Message);
        Assert.Empty(procedures.Writes);
    }

    [Fact]
    public async Task Edit_uses_the_edit_action_and_keeps_the_situation_empty()
    {
        using var data = Data(revision: true);
        var procedures = new Procedures(data);
        await Handler(procedures, data, new Sender()).Handle(
            new SaveCausalElimination(
                new("A1", "20252", true, false, false, false, false, false, false, false, false, false, "edit"),
                "usuario", ""), default);

        var write = Assert.Single(procedures.Writes);
        Assert.Equal("EDICION CONFIRMACION CAUSAL ELIMINACION", write.Process);
        Assert.Equal("", write.Situation);
    }

    [Fact]
    public async Task Confirm_sends_the_legacy_template_with_inline_images()
    {
        using var data = Data();
        var email = new Sender();
        await Handler(new Procedures(data), data, email).Handle(
            new SaveCausalElimination(
                new("A1", "20252", true, false, false, false, false, false, false, false, false, false, "confirm"),
                "usuario", ""), default);

        var message = Assert.Single(email.Messages);
        Assert.Equal("ana@fen.uchile.cl", message.To);
        Assert.Equal("IMPORTANTE – Situación Académica En Causal de Eliminación", message.Subject);
        Assert.Contains("Secretaría de Estudios", message.Body);
        Assert.Contains("cid:logo-fen-white.png", message.Body);
        Assert.Contains("Aprobó menos de 14 UD en el primer semestre.", message.Body);
        Assert.Equal(2, message.Attachments.Count);
        Assert.Contains(message.Attachments, item => item.ContentId == "logo-fen-white.png");
    }

    [Fact]
    public async Task Confirm_does_not_notify_an_already_confirmed_student()
    {
        using var data = Data(revision: true);
        var email = new Sender();
        await Handler(new Procedures(data), data, email).Handle(
            new SaveCausalElimination(
                new("A1", "20252", true, false, false, false, false, false, false, false, false, false, "confirm"),
                "usuario", ""), default);
        Assert.Empty(email.Messages);
    }

    [Fact]
    public async Task Email_failure_does_not_rollback_the_write()
    {
        using var data = Data();
        var email = new Sender { Fail = true };
        var response = await Handler(new Procedures(data), data, email).Handle(
            new SaveCausalElimination(
                new("A1", "20252", true, false, false, false, false, false, false, false, false, false, "confirm"),
                "usuario", ""), default);
    
        Assert.False(response.Data.EmailSent);
        Assert.Contains("no fue posible enviar", response.Data.Message);
    }

    [Fact]
    public async Task Endpoints_require_the_expected_permissions()
    {
        using var data = Data();
        var procedures = new Procedures(data);
        var (factory, tokens) = Create(procedures, data, new Sender());
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(ReportRoute)).StatusCode);
        client.SetBearer(tokens.CreateToken("SADInformes", Access));
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(ReportRoute)).StatusCode);
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(ReportRoute + "?period=20252")).StatusCode);
    }

    [Fact]
    public async Task Confirm_endpoint_requires_the_edit_permission()
    {
        using var data = Data();
        var (factory, tokens) = Create(new Procedures(data), data, new Sender());
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));

        using var response = await client.PostAsJsonAsync(ConfirmRoute, Body());
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Confirm_endpoint_returns_the_email_status()
    {
        using var data = Data();
        var (factory, tokens) = Create(new Procedures(data), data, new Sender());
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View, Edit));

        using var response = await client.PostAsJsonAsync(ConfirmRoute, Body());
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("data").GetProperty("emailSent").GetBoolean());
    }

    private static SaveCausalEliminationHandler Handler(
        Procedures procedures, FakeData data, IEmailSender email) =>
        new(procedures, data, email, new ApiResponseService());

    private static (WebApplicationFactory<Program>, TokenFactory) Create(
        Procedures procedures, FakeData data, IEmailSender email)
    {
        var tokens = new TokenFactory();
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:AppConfig"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<ISadContextProcedures>(procedures);
                services.AddSingleton<ISadContext>(data);
                services.AddSingleton(email);
                tokens.Configure(services);
                tokens.UseClient(services, "SADInformes");
            });
        });
        return (factory, tokens);
    }

    private static object Body() => new
    {
        studentCode = "A1", period = "20252", mode = "confirm",
        aproboMenosUdPrimerSem = true, aproboMenosUdSemNormal = false,
        aproboMenosUdNuevasSemestre = false, aproboMenosUdSemVerano = false,
        reprobo2Vez = false, reprobo3Vez = false, reprobo4Vez = false,
        reproboMas100Ud = false, ausencia = false, masDe8Anios = false,
    };

    private static FakeData Data(bool revision = false)
    {
        var data = new FakeData();
        data.Alumnos.AddRange(
            new Alumno { Matricula = "1", SemIngresoDecreto = "2020F", CodAlumno = "A1", CodPersona = "P1", TipoAlumno = "IC" },
            new Alumno { Matricula = "2", SemIngresoDecreto = "2020F", CodAlumno = "A2", CodPersona = "P2", TipoAlumno = "IC" });
        data.Personas.AddRange(
            new Persona { CodPersona = "P1", Nombre1 = "ANA", Apellido1 = "PEREZ", Uname = "ana", Genero = "FEMENINO" },
            new Persona { CodPersona = "P2", Nombre1 = "BETO", Apellido1 = "DIAZ" });
        if (revision)
        {
            data.CausalEliminacionRevisiones.Add(new CausalEliminacionRevision
            {
                CodAlumno = "A1", Periodo = "20252", AproboMenosUdPrimerSem = true,
                UsuarioConfirma = "usuario", FechaConfirma = new DateTime(2026, 7, 24, 10, 0, 0),
            });
        }
        data.SaveChanges();
        return data;
    }

    internal sealed record Write(
        string? Code, string? Period, bool PrimerSem, bool SemNormal, bool Nuevas, bool Verano,
        bool Reprobo2, bool Reprobo3, bool Reprobo4, bool Mas100, bool Ausencia, bool Mas8,
        string? User, string? Pc, string? Process, string? Situation);

    internal sealed class FakeData() : SadContext(new DbContextOptionsBuilder<SadContext>()
        .UseInMemoryDatabase("causal-elimination-" + Guid.NewGuid()).Options);

    internal sealed class Sender : IEmailSender
    {
        public List<EmailMessage> Messages { get; } = [];
        public bool Fail { get; init; }

        public Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
        {
            Messages.Add(message);
            if (Fail) throw new InvalidOperationException("smtp-down");
            return Task.CompletedTask;
        }
    }

    private sealed class Procedures(FakeData data) : SadContextProcedures(data)
    {
        public List<Write> Writes { get; } = [];
        public int ReportCalls { get; private set; }
        public string? ReceivedPeriod { get; private set; }
        public (string? Limit, int? Modo, string? ConTodos, string? Tipo)? ReceivedFilter { get; private set; }
        public bool Confirmed { get; init; }
        public bool Fail { get; init; }

        public override Task<List<SpRecPeriodosAcademicosResult>?> SpRec_PeriodosAcademicosAsync(
            string? limite, int? modo, string? conTodos, string? tipo,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            ReceivedFilter = (limite, modo, conTodos, tipo);
            if (Fail) throw new InvalidOperationException("private-sql");
            return Task.FromResult<List<SpRecPeriodosAcademicosResult>?>([
                new() { Periodo = "20252", PeriodoLargo = "2025 Segundo Semestre" },
            ]);
        }

        public override Task<List<SpRecAlumnosCausalEliminacionResult>?> SpRec_AlumnosCausalEliminacionAsync(
            string? periodo, OutputParameter<int>? returnValue = null,
            CancellationToken? cancellationToken = default)
        {
            ReportCalls++;
            ReceivedPeriod = periodo;
            if (Fail) throw new InvalidOperationException("private-sql");
            return Task.FromResult<List<SpRecAlumnosCausalEliminacionResult>?>([
                new()
                {
                    Cod_Alumno = " A1 ", Nombre = " PEREZ SOTO ANA ", Tipo_Alumno = " IC ",
                    Cod_SitAcademica = "REGULAR", Motivo = " Motivo", Situacion = " REGULAR  Motivo ",
                    AproboMenosUdPrimerSem = -1, AproboMenosUdPrimerAño = 0,
                    AproboMenosUdSemVerano = -1, AproboMenosUdSemNormal = -1,
                    Reprobo2Vez = -1, Reprobo3Vez = -1, Reprobo4vez = -1,
                    ReproboMas100Ud = -1, Ausencia = -1, MasDe8Años = -1,
                    AproboMenosUdNuevasSemestre = -1, Confirmado = Confirmed,
                    Responsable = " usuario ", FechaConfirma = " 24-07-2026 10:00 ",
                },
                new() { Cod_Alumno = "A2", Nombre = "", Tipo_Alumno = "", Situacion = "" },
            ]);
        }

        public override Task<int> SpPro_ConfirmarCausalEliminacionAsync(
            string? codAlumno, string? periodo, bool primerSemestre, bool semestreNormal,
            bool nuevasSemestre, bool semestreVerano, bool reprobo2, bool reprobo3,
            bool reprobo4, bool mas100, bool ausencia, bool mas8, string? usuario,
            string? pc, string? proceso, string? sitAcademica,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Writes.Add(new Write(codAlumno, periodo, primerSemestre, semestreNormal,
                nuevasSemestre, semestreVerano, reprobo2, reprobo3, reprobo4, mas100,
                ausencia, mas8, usuario, pc, proceso, sitAcademica));
            return Task.FromResult(1);
        }
    }
}
