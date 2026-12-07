using System.Data;
using System.Data.Common;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using Application.Common.Interfaces;
using Application.Reports.TeachingManagement.ClassAttendance.Commands.UpdateClassAttendance;
using Application.Reports.TeachingManagement.ClassAttendance.Common;
using Application.Reports.TeachingManagement.ClassAttendance.Queries.GetClassAttendance;
using Domain.Constants;
using Domain.Entities.Sad.Tables.dbo;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace WebApi.Tests;

public sealed class ClassAttendanceTests
{
    private const string Route = "/api/reports/teaching-management/class-attendance";
    private static readonly ClassAttendanceFilterDTO Filters = new("TODOS", "2024-05-08", "2024-05-31", "PREGRADO", "all", true);

    [Fact]
    public async Task Report_translates_room_matching_pending_rows_search_and_sort_to_SQL()
    {
        var reader = new ReaderCapture();
        await using var db = new IsolatedContext(reader);
        var handler = new GetClassAttendanceHandler(db, new ApiResponseService());

        var result = await handler.Handle(new GetClassAttendance(Filters, Search: "Finanzas", Sort: "time", Export: true), default);

        Assert.Empty(result.Data.Rows);
        var sql = Assert.Single(reader.Commands);
        Assert.Contains("[dbo].[ActividadSalas]", sql);
        Assert.Contains("[dbo].[ProfesoresCurso]", sql);
        Assert.Contains("LEFT JOIN [dbo].[AsistenciaClases]", sql);
        Assert.Contains("no_marcada", sql);
        Assert.Contains("ORDER BY", sql);
    }

    [Fact]
    public async Task Save_inserts_missing_attendance_and_reports_stale_versions_without_audit()
    {
        var reader = new ReaderCapture(11, 12);
        await using var db = new IsolatedContext(reader);
        var result = await new UpdateClassAttendanceHandler(db, new TestUser(), new ApiResponseService())
            .Handle(new UpdateClassAttendance(new UpdateClassAttendanceRequestDTO(Filters,
            [
                new(11, true, null, VersionForMissing(11)),
                new(12, false, "ausencia", new string('0', 64)),
            ])), default);

        Assert.Equal(1, result.Data.Saved);
        Assert.Equal(new[] { 12 }, result.Data.Conflicts);
        var row = Assert.Single(db.Writes);
        Assert.Equal(11, row.IdActividad);
        Assert.True(row.Asistencia);
        Assert.Equal("operador", row.Usuario);
        var audit = Assert.Single(db.AuditWrites);
        Assert.Equal(11, audit.IdActividad);
        Assert.True(audit.Asistencia);
        Assert.Equal("operador", audit.Usuario);
        Assert.Equal(row.Fecha, audit.Fecha);
        Assert.Equal(1, db.SaveCalls);
        Assert.Equal(1, db.Commits);
    }

    [Fact]
    public async Task Persistence_failure_does_not_commit_either_change()
    {
        await using var db = new IsolatedContext(new ReaderCapture(11), failSave: true);
        var handler = new UpdateClassAttendanceHandler(db, new TestUser(), new ApiResponseService());
        await Assert.ThrowsAsync<DbUpdateException>(() => handler.Handle(new UpdateClassAttendance(
            new UpdateClassAttendanceRequestDTO(Filters, [new(11, true, null, VersionForMissing(11))])), default));
        Assert.Single(db.Writes);
        Assert.Single(db.AuditWrites);
        Assert.Equal(0, db.Commits);
    }

    [Fact]
    public async Task Ef_generates_an_insert_using_only_columns_present_in_the_audit_table()
    {
        var capture = new AuditInsertCapture();
        await using var db = new SadContext(new DbContextOptionsBuilder<SadContext>()
            .UseSqlServer("Server=unused.invalid;Database=isolated;Integrated Security=true")
            .AddInterceptors(new NoNetwork(), capture).Options);
        db.Database.AutoTransactionBehavior = AutoTransactionBehavior.Never;
        db.AsistenciaClasesAuditoria.Add(new AsistenciaClasesAuditorium
        {
            IdActividad = 11, Fecha = new DateTime(2024, 5, 8), Asistencia = true, Usuario = "operador",
        });

        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.IsType<AuditInsertCapturedException>(exception.InnerException);
        var insert = Regex.Match(capture.Command, @"INSERT INTO \[dbo\]\.\[AsistenciaClases_Auditoria\]\s*\(([^)]+)\)");
        Assert.True(insert.Success, capture.Command);
        var columns = insert.Groups[1].Value.Split(',', StringSplitOptions.TrimEntries).Order(StringComparer.Ordinal);
        Assert.Equal(new[] { "[Asistencia]", "[Fecha]", "[Id_Actividad]", "[Observaciones]", "[Usuario]" }, columns);
    }

    [Fact]
    public async Task View_permission_grants_filters_but_save_requires_separate_edit_permission()
    {
        using var tokens = new TokenFactory();
        await using var db = new SadContext(new DbContextOptionsBuilder<SadContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        db.Sectores.Add(new Sector { IdSector = 1, CodSector = "A", NombreSector = "Sector A", Estado = true });
        await db.SaveChangesAsync();
        using var host = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:AppConfig"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<ISadContext>(db);
                tokens.Configure(services);
                tokens.UseClient(services, "SADInformes");
            });
        });
        using var client = host.CreateClient();
        const string access = "PERMISSION_" + Permission.REPORT_ACCESS;
        const string view = "PERMISSION_" + Permission.REPORT_VIEW_TEACHING_MANAGEMENT;
        client.SetBearer(tokens.CreateToken("SADInformes", access, view));
        var result = await client.GetFromJsonAsync<JsonElement>(Route + "/filters");
        Assert.False(result.GetProperty("data").GetProperty("canEdit").GetBoolean());
        using var forbidden = await client.PostAsJsonAsync(Route + "/save", new { });
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);

        client.SetBearer(tokens.CreateToken("SADInformes", access, view, "PERMISSION_" + Permission.REPORT_EDIT_CLASS_ATTENDANCE));
        result = await client.GetFromJsonAsync<JsonElement>(Route + "/filters");
        Assert.True(result.GetProperty("data").GetProperty("canEdit").GetBoolean());
        using var invalid = await client.GetAsync(Route + "/report?from=invalid&to=2024-05-31");
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }

    private static string VersionForMissing(int id) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
            new { Id = id, Exists = false, Attendance = (bool?)null, Observation = (string?)null,
                User = (string?)null, UpdatedTicks = (long?)null })));

    private sealed class TestUser : IAuthService
    {
        public string UserName => "sesion";
        public string AuditUserName => "operador";
    }

    private sealed class IsolatedContext(ReaderCapture reader, bool failSave = false) : SadContext(new DbContextOptionsBuilder<SadContext>()
        .UseSqlServer("Server=unused.invalid;Database=isolated;Integrated Security=true")
        .AddInterceptors(new NoNetwork(), reader).Options)
    {
        public List<AsistenciaClase> Writes { get; } = [];
        public List<AsistenciaClasesAuditorium> AuditWrites { get; } = [];
        public int SaveCalls { get; private set; }
        public int Commits { get; private set; }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveCalls++;
            Writes.AddRange(ChangeTracker.Entries<AsistenciaClase>()
                .Where(row => row.State is EntityState.Added or EntityState.Modified).Select(row => row.Entity));
            AuditWrites.AddRange(ChangeTracker.Entries<AsistenciaClasesAuditorium>()
                .Where(row => row.State == EntityState.Added).Select(row => row.Entity));
            if (failSave) throw new DbUpdateException("Error de escritura simulado");
            return Task.FromResult(Writes.Count + AuditWrites.Count);
        }

        public override Task<IDbContextTransaction> BeginTransactionAsync(IsolationLevel isolationLevel, CancellationToken ct = default)
        {
            Assert.Equal(IsolationLevel.Serializable, isolationLevel);
            return Task.FromResult<IDbContextTransaction>(new Transaction(this));
        }

        private sealed class Transaction(IsolatedContext owner) : IDbContextTransaction
        {
            public Guid TransactionId { get; } = Guid.NewGuid();
            public void Commit() => owner.Commits++;
            public Task CommitAsync(CancellationToken ct = default) { Commit(); return Task.CompletedTask; }
            public void Rollback() { }
            public Task RollbackAsync(CancellationToken ct = default) => Task.CompletedTask;
            public void Dispose() { }
            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        }
    }

    private sealed class NoNetwork : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(DbConnection connection,
            ConnectionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(InterceptionResult.Suppress());
    }

    private sealed class AuditInsertCapturedException : Exception;

    private sealed class AuditInsertCapture : DbCommandInterceptor
    {
        public string Command { get; private set; } = "";

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
            CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            Command = command.CommandText;
            throw new AuditInsertCapturedException();
        }
    }

    private sealed class ReaderCapture(params int[] eligible) : DbCommandInterceptor
    {
        public List<string> Commands { get; } = [];

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
            CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            Commands.Add(command.CommandText);
            var data = new DataTable();
            data.Columns.Add("Id", typeof(int));
            if (command.CommandText.Contains("[dbo].[Actividades]", StringComparison.Ordinal)
                && !command.CommandText.Contains("LEFT JOIN [dbo].[AsistenciaClases]", StringComparison.Ordinal))
            {
                foreach (var id in eligible) data.Rows.Add(id);
            }
            return ValueTask.FromResult(InterceptionResult<DbDataReader>.SuppressWithResult(data.CreateDataReader()));
        }
    }
}
