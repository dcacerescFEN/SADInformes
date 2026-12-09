using System.IO.Compression;
using System.Net;
using System.Text.Json;
using System.Xml.Linq;
using Application.Common.Interfaces;
using Domain.Common;
using Domain.Entities.Sad.Sp;
using Domain.Entities.Sad.Tables.dbo;
using Infrastructure.Data;
using AppConfigRow = Domain.Entities.AppConfig.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace WebApi.Tests;

public sealed class PublicationMasterTests
{
    private const string Route = "/api/reports/accreditation/publication-master";
    private const string Module = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string Accreditation = "PERMISSION_REPORT_VIEW_ACCREDITATION";
    private const string Pdf = "%PDF-1.4\n%%EOF";

    [Fact]
    public async Task Only_accepted_publications_with_existing_files_can_be_downloaded()
    {
        var directory = Directory.CreateTempSubdirectory("sad-publications-").FullName;
        var accepted = Path.Combine(directory, "paper1.pdf");
        var rejected = Path.Combine(directory, "paper2.pdf");
        try
        {
            await File.WriteAllTextAsync(accepted, Pdf);
            await File.WriteAllTextAsync(rejected, Pdf);

            using var tokens = new TokenFactory();
            using var context = CreateContext();
            using var host = Create(context, tokens, directory);
            using var client = host.CreateClient();
            client.SetBearer(tokens.CreateToken("SADInformes", Module, Accreditation));

            using var json = JsonDocument.Parse(await client.GetStringAsync(Route + "/report"));
            var data = json.RootElement.GetProperty("data");
            Assert.True(data.GetProperty("documentsVerified").GetBoolean());
            var rows = data.GetProperty("rows");
            Assert.True(rows[0].GetProperty("hasDocument").GetBoolean());
            Assert.False(rows[1].GetProperty("hasDocument").GetBoolean());
            Assert.False(rows[2].GetProperty("hasDocument").GetBoolean());
            Assert.True(rows[0].GetProperty("forthcoming").GetBoolean());

            using var file = await client.GetAsync(Route + "/1/document");
            file.EnsureSuccessStatusCode();
            Assert.True(file.Headers.CacheControl!.NoStore);
            Assert.Equal("application/pdf", file.Content.Headers.ContentType?.MediaType);
            Assert.Equal(Pdf, await file.Content.ReadAsStringAsync());
            foreach (var id in new[] { -1, 2, 3, 999 })
            {
                using var unavailable = await client.GetAsync($"{Route}/{id}/document");
                Assert.Equal(HttpStatusCode.NotFound, unavailable.StatusCode);
            }

            Assert.Equal(new[] { "Con archivo", "Sin archivo", "Sin archivo" }, await ExportFileStatuses(client));
        }
        finally
        {
            File.Delete(accepted);
            File.Delete(rejected);
            Directory.Delete(directory);
        }
    }

    [Fact]
    public async Task Missing_document_storage_preserves_the_catalogue_and_reports_unknown_availability()
    {
        using var tokens = new TokenFactory();
        using var context = CreateContext();
        using var host = Create(context, tokens, null);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Module, Accreditation));

        using var json = JsonDocument.Parse(await client.GetStringAsync(Route + "/report"));
        var data = json.RootElement.GetProperty("data");
        Assert.False(data.GetProperty("documentsVerified").GetBoolean());
        var rows = data.GetProperty("rows");
        Assert.Equal(JsonValueKind.Null, rows[0].GetProperty("hasDocument").ValueKind);
        Assert.False(rows[1].GetProperty("hasDocument").GetBoolean());
        Assert.Equal(new[] { "Sin verificar", "Sin archivo", "Sin verificar" }, await ExportFileStatuses(client));
        using var file = await client.GetAsync(Route + "/1/document");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, file.StatusCode);
    }

    [Theory]
    [InlineData(Module)]
    [InlineData(Accreditation)]
    public async Task Every_route_requires_module_and_accreditation_access(string permission)
    {
        using var tokens = new TokenFactory();
        using var context = CreateContext();
        using var host = Create(context, tokens, null);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", permission));

        foreach (var path in new[] { "/report", "/export", "/1/document" })
        {
            using var response = await client.GetAsync(Route + path);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }

    private static async Task<string[]> ExportFileStatuses(HttpClient client)
    {
        using var excel = await client.GetAsync(Route + "/export");
        excel.EnsureSuccessStatusCode();
        using var archive = new ZipArchive(await excel.Content.ReadAsStreamAsync());
        using var sheet = archive.GetEntry("xl/worksheets/sheet1.xml")!.Open();
        XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        var rows = XDocument.Load(sheet).Descendants(ns + "row").ToArray();
        Assert.Equal("Archivo", rows[0].Elements(ns + "c").Last().Value);
        return rows.Skip(1).Select(row => row.Elements(ns + "c").Last().Value).ToArray();
    }

    private static SadContext CreateContext()
    {
        var context = new SadContext(new DbContextOptionsBuilder<SadContext>()
            .UseInMemoryDatabase("publication-master-" + Guid.NewGuid()).Options);
        context.PublicationDetails.AddRange(
            new PublicationDetail { Id = 1, SubmissionStatus = "ACEPTADO" },
            new PublicationDetail { Id = 2, SubmissionStatus = "RECHAZADO" },
            new PublicationDetail { Id = 3, SubmissionStatus = "ACEPTADO" });
        context.SaveChanges();
        return context;
    }

    private static WebApplicationFactory<Program> Create(SadContext context, TokenFactory tokens, string? directory) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:AppConfig"] = "",
                ["ConfigureSite:ApplicationName"] = "SADInformes",
                ["ConfigureSite:EnvironmentName"] = "Testing",
            }));
            builder.ConfigureServices(services =>
            {
                var options = new DbContextOptionsBuilder<AppConfigContext>()
                    .UseInMemoryDatabase("publication-appconfig-" + Guid.NewGuid()).Options;
                using (var appConfig = new AppConfigContext(options))
                {
                    appConfig.Configurations.Add(new AppConfigRow
                    {
                        ConfigurationName = "Directory",
                        ConfigurationValue = directory ?? Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")),
                        IsActive = true,
                        Application = new() { ApplicationName = "SADInformes", IsActive = true },
                        Environment = new() { EnvironmentName = "Testing", IsActive = true },
                    });
                    appConfig.SaveChanges();
                }
                services.AddScoped(_ => new AppConfigContext(options));
                services.AddSingleton<ISadContext>(context);
                services.AddSingleton<ISadContextProcedures>(new Procedures(context));
                tokens.Configure(services);
                tokens.UseClient(services, "SADInformes");
            });
        });

    private sealed class Procedures(SadContext context) : SadContextProcedures(context)
    {
        public override Task<List<SpRecPublicationMasterResult>?> SpRec_PublicacionesAsync(
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
            Task.FromResult<List<SpRecPublicationMasterResult>?>([
                new() { Id_Publicacion = 1, Titulo = "Aceptada", EstadoEnvio = "ACEPTADO", Forthcoming = true },
                new() { Id_Publicacion = 2, Titulo = "Rechazada", EstadoEnvio = "RECHAZADO" },
                new() { Id_Publicacion = 3, Titulo = "PDF faltante", EstadoEnvio = "ACEPTADO" },
            ]);
    }
}
