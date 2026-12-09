using System.Net;
using System.Text.Json;
using Application.Common.Interfaces;
using Domain.Common;
using Domain.Entities.Sad.Sp;
using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace WebApi.Tests;

public sealed class AcademicLoadAuditTests
{
    private const string Report = "/api/reports/others/academic-load-audit/report";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string Others = "PERMISSION_REPORT_VIEW_OTHER";
    private const string View = "PERMISSION_REPORT_VIEW_ACADEMIC_LOAD_AUDIT";

    [Fact]
    public async Task Applies_the_legacy_filters_and_preserves_the_audit_values()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, View));

        using var initial = await client.GetAsync(Report);
        initial.EnsureSuccessStatusCode();
        Assert.Equal(("Todos", "Todos", "Todos"), Assert.Single(procedures.Calls));

        using var result = await client.GetAsync(Report + "?course=Econom%C3%ADa&professor=Mu%C3%B1oz&username=%20audit.user%20");
        result.EnsureSuccessStatusCode();
        Assert.True(result.Headers.CacheControl!.NoStore);
        Assert.Equal(("Economía", "Muñoz", "audit.user"), procedures.Calls[1]);

        using var report = JsonDocument.Parse(await result.Content.ReadAsStringAsync());
        var rows = report.RootElement.GetProperty("data").GetProperty("rows");
        Assert.Equal("20262", rows[0].GetProperty("period").GetString());
        Assert.Equal("Economics", rows[0].GetProperty("courseNameEnglish").GetString());
        Assert.Equal("NULO", rows[0].GetProperty("previousLoad").GetString());
        Assert.Equal("SI", rows[0].GetProperty("currentLoad").GetString());
        Assert.Equal("NO", rows[1].GetProperty("currentLoad").GetString());
    }

    [Theory]
    [InlineData(Access, Others)]
    [InlineData(Access, View)]
    [InlineData(Others, View)]
    public async Task Requires_all_permissions_before_accessing_the_report(string first, string second)
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", first, second));

        using var result = await client.GetAsync(Report);
        Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);
        Assert.Empty(procedures.Calls);
    }

    [Theory]
    [InlineData("course")]
    [InlineData("professor")]
    [InlineData("username")]
    public async Task Rejects_filters_that_would_be_truncated_by_the_procedure(string filter)
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, View));

        using var result = await client.GetAsync($"{Report}?{filter}={new string('a', 51)}");
        Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        Assert.Empty(procedures.Calls);
    }

    private static WebApplicationFactory<Program> Create(Procedures procedures, TokenFactory tokens) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:AppConfig"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<ISadContextProcedures>(procedures);
                tokens.Configure(services);
                tokens.UseClient(services, "SADInformes");
            });
        });

    private sealed class Procedures() : SadContextProcedures(new SadContext(new DbContextOptionsBuilder<SadContext>().Options))
    {
        public List<(string? Course, string? Professor, string? Username)> Calls { get; } = [];

        public override Task<List<SpRecTipoCargaAuditoriaResult>?> SpRec_TipoCargaAuditoriaAsync(
            string? catedra, string? profesor, string? username,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Calls.Add((catedra, profesor, username));
            return Task.FromResult<List<SpRecTipoCargaAuditoriaResult>?>([
                new() { Periodo = "20261", Cod_Catedra = "ECO", TieneCargaAntiguo = "SI",
                        TieneCargaNuevo = "NO", Fecha_Mod = new DateTime(2026, 6, 1) },
                new() { Periodo = "20262", Cod_Catedra = "ECO", Nom_Catedra_Ingles = "Economics",
                        TieneCargaAntiguo = "NULO", TieneCargaNuevo = "SI", Fecha_Mod = new DateTime(2026, 8, 1) },
            ]);
        }
    }
}
