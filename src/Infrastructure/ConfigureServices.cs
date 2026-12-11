using Application.Navigation;
using Application.Reports.Accreditation.PublicationMaster.Common;
using Application.Reports.AcademicEnrollment.StudentsWithoutPhoto.Common.Email;
using Application.Reports.AcademicEnrollment.TeacherAvailability.Common.Email;
using Application.Common.Interfaces;
using Infrastructure.Data;
using Infrastructure.Configuration;
using Infrastructure.Photos;
using Infrastructure.Services;
using Infrastructure.Reporting;
using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class ConfigureServices
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppConfigContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("AppConfig"),
                sql => sql.CommandTimeout(10)));

        services.AddDbContext<SadContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Sad"),
                sql => sql.CommandTimeout(60)));

        services.AddDbContext<DocenciaWebContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DocenciaWeb"),
                sql => sql.CommandTimeout(60)));

        services.AddDbContext<SigmaRemuneracionesContext>(options =>
            options.UseMySQL(configuration.GetConnectionString("SigmaRemuneraciones")!));


        services.AddScoped<ISadContext>(provider => provider.GetRequiredService<SadContext>());
        services.AddScoped<ISadContextProcedures, SadContextProcedures>();
        services.AddScoped<IPublicationDocuments, PublicationDocuments>();
        services.AddScoped<IDocenciaWebContext>(provider => provider.GetRequiredService<DocenciaWebContext>());
        services.AddScoped<IDocenciaWebProcedures, DocenciaWebContextProcedures>();
        services.AddScoped<ISigmaRemuneracionesContext>(provider => provider.GetRequiredService<SigmaRemuneracionesContext>());

        services.AddScoped<IApiResponseService, ApiResponseService>();
        services.AddScoped<ConfigurationInitialiser>();
        services.AddSingleton<SiteSettings>();
        services.AddSingleton<PostgraduateSettings>();
        services.AddSingleton<AcademicPeriodSettings>();
        services.AddSingleton<IAcademicPeriodSettings>(provider => provider.GetRequiredService<AcademicPeriodSettings>());
        services.AddSingleton(TimeProvider.System);
        services.AddHostedService<AcademicConfigurationRefreshService>();
        services.AddSingleton<StudentPhotoSettings>();
        services.AddSingleton<ReportingSettings>();
        services.AddSingleton<PublicationDocumentSettings>();
        services.AddScoped<IReportRenderer, SsrsReportRenderer>();
        services.AddSingleton<IEmailSender, SmtpEmailSender>();
        services.AddSingleton<EmailDispatchRegistry>();
        services.AddSingleton<EmailDispatchQueue>();
        services.AddHostedService<EmailDispatchWorker>();
        services.AddSingleton<TeacherAvailabilityEmailRegistry>();
        services.AddSingleton<TeacherAvailabilityEmailQueue>();
        services.AddHostedService<TeacherAvailabilityEmailWorker>();
        services.AddHttpClient(SsrsReportRenderer.ClientName, client => client.Timeout = Timeout.InfiniteTimeSpan)
            .ConfigurePrimaryHttpMessageHandler(provider =>
            {
                var settings = provider.GetRequiredService<ReportingSettings>();
                return new HttpClientHandler
                {
                    Credentials = new NetworkCredential(settings.Username, settings.Password, settings.Domain),
                    PreAuthenticate = true,
                    AllowAutoRedirect = false,
                    UseCookies = false,
                };
            });
        services.AddMemoryCache();
        services.AddHttpClient<IStudentPhotoProbe, HttpStudentPhotoProbe>(client =>
                client.Timeout = TimeSpan.FromSeconds(2))
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                AllowAutoRedirect = false,
                UseCookies = false,
            });
        services.AddSingleton<IPostgraduateSettings>(
            provider => provider.GetRequiredService<PostgraduateSettings>());
        services.AddSingleton<IStudentPhotoSettings>(
            provider => provider.GetRequiredService<StudentPhotoSettings>());
        services.AddSingleton<ISiteMenuProvider, SiteMenuProvider>();
        return services;
    }
}
