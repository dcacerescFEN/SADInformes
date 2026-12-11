using Infrastructure;
using Infrastructure.Configuration;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using ConfigurationRow = Domain.Entities.AppConfig.Configuration;

namespace WebApi.Tests;

public sealed class PostgraduateSettingsTests
{
    [Fact]
    public async Task Active_user_is_loaded_trimmed_from_the_selected_application_and_environment()
    {
        using var services = CreateServices(
            Row("postgraduateuser", "  report-user  "),
            Row("PostgraduateUser", "other-app", application: "SADAlumnos"),
            Row("PostgraduateUser", "other-env", environment: "PROD"),
            Row("PostgraduateUser", "inactive", active: false));
        await Initialise(services);
        Assert.Equal("report-user", services.GetRequiredService<PostgraduateSettings>().User);
        Assert.Equal("SADInformes", services.GetRequiredService<SiteSettings>().ApplicationName);
        Assert.DoesNotContain(services.GetRequiredService<SiteSettings>().Menu.Keys,
            key => key.Contains("postgraduate", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task User_accepts_the_procedure_parameter_length_boundary()
    {
        using var services = CreateServices(Row("PostgraduateUser", "abcdefghijklmnopqrst"));
        await Initialise(services);
        Assert.Equal("abcdefghijklmnopqrst", services.GetRequiredService<PostgraduateSettings>().User);
    }

    [Fact]
    public async Task Student_photo_base_url_is_loaded_and_normalized_from_AppConfig()
    {
        using var services = CreateServices(Row("StudentPhotoBaseUrl", "https://photos.fen.uchile.cl/test"));
        await Initialise(services);
        Assert.Equal("https://photos.fen.uchile.cl/test/",
            services.GetRequiredService<StudentPhotoSettings>().BaseUrl);
    }

    [Fact]
    public async Task Missing_student_photo_base_url_uses_the_institutional_default()
    {
        using var services = CreateServices();
        await Initialise(services);
        Assert.Equal("https://fotos.fen.uchile.cl/",
            services.GetRequiredService<StudentPhotoSettings>().BaseUrl);
    }

    [Fact]
    public async Task Publication_directory_loads_the_active_AppConfig_value()
    {
        using var services = CreateServices(
            Row("directory", @"  \\configured\Publicaciones  "),
            Row("Directory", @"\\other\Publicaciones", environment: "PROD"),
            Row("Directory", @"\\inactive\Publicaciones", active: false));
        await Initialise(services);
        Assert.Equal(@"\\configured\Publicaciones", services.GetRequiredService<PublicationDocumentSettings>().Directory);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Missing_or_blank_publication_directory_uses_the_initialiser_default(string? appConfigValue)
    {
        using var services = appConfigValue is null
            ? CreateServices()
            : CreateServices(Row("Directory", appConfigValue));
        await Initialise(services);
        Assert.Equal(@"\\fendevweb001\Uploads\Sad\Publicaciones",
            services.GetRequiredService<PublicationDocumentSettings>().Directory);
    }

    [Fact]
    public async Task Missing_user_uses_mvenegas_as_the_default()
    {
        using var services = CreateServices();
        await Initialise(services);
        Assert.Equal("mvenegas", services.GetRequiredService<PostgraduateSettings>().User);
        Assert.Equal("SADInformes", services.GetRequiredService<SiteSettings>().ApplicationName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abcdefghijklmnopqrstu")]
    public async Task Invalid_user_is_unavailable_without_disabling_navigation(string user)
    {
        using var services = CreateServices(Row("PostgraduateUser", user));
        await Initialise(services);
        Assert.Throws<InvalidOperationException>(() => services.GetRequiredService<PostgraduateSettings>().User);
        Assert.Equal("https://sadinformes-dev.fen.uchile.cl",
            services.GetRequiredService<SiteSettings>().Menu["reportsMenuUrl"]);
    }

    [Fact]
    public async Task Missing_AppConfig_selectors_publish_the_defaults()
    {
        using var services = CreateServices();
        await services.GetRequiredService<ConfigurationInitialiser>().InitialiseAsync(new ConfigurationBuilder().Build());
        Assert.Equal("mvenegas", services.GetRequiredService<PostgraduateSettings>().User);
        Assert.Equal("SADInformes", services.GetRequiredService<SiteSettings>().ApplicationName);
    }

    [Fact]
    public async Task Invalid_photo_settings_do_not_discard_valid_publication_settings()
    {
        using var services = CreateServices(
            Row("StudentPhotoBaseUrl", "https://invalid.example.test"),
            Row("Directory", @"\\configured\Publicaciones"));
        await Initialise(services);
        Assert.Equal(StudentPhotoSettings.DefaultBaseUrl, services.GetRequiredService<StudentPhotoSettings>().BaseUrl);
        Assert.Equal(@"\\configured\Publicaciones", services.GetRequiredService<PublicationDocumentSettings>().Directory);
    }

    private static ServiceProvider CreateServices(params ConfigurationRow[] rows)
    {
        var configuration = Configuration();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInfrastructureServices(configuration);
        var options = new DbContextOptionsBuilder<AppConfigContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        services.AddScoped(_ => new AppConfigContext(options));
        var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppConfigContext>();
        context.Configurations.AddRange(rows);
        context.SaveChanges();
        return provider;
    }

    private static Task Initialise(ServiceProvider services) => services
        .GetRequiredService<ConfigurationInitialiser>().InitialiseAsync(Configuration());

    private static IConfiguration Configuration() => new ConfigurationBuilder().AddInMemoryCollection(
        new Dictionary<string, string?>
        {
            ["ConfigureSite:ApplicationName"] = "SADInformes",
            ["ConfigureSite:EnvironmentName"] = "DEV",
            ["Directory"] = @"\\ignored\AppSettings",
        }).Build();

    private static ConfigurationRow Row(string key, string value, string application = "SADInformes",
        string environment = "DEV", bool active = true) => new()
    {
        ConfigurationName = key, ConfigurationValue = value, IsActive = active,
        Application = new() { ApplicationName = application, IsActive = true },
        Environment = new() { EnvironmentName = environment, IsActive = true },
    };
}
