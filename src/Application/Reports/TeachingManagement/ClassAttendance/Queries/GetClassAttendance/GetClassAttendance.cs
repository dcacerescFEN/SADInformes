using System.Linq.Expressions;
using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.TeachingManagement.ClassAttendance.Common;
using Domain.Common;
using Domain.Entities.Sad.Tables.dbo;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.TeachingManagement.ClassAttendance.Queries.GetClassAttendance;

public sealed record GetClassAttendance(
    ClassAttendanceFilterDTO Filters, int Page = 1, int PageSize = 10, string? Search = null,
    string? Sort = null, bool Descending = false, bool Export = false) : IRequest<ApiResponse<ClassAttendanceReportDTO>>;

public sealed class GetClassAttendanceHandler(ISadContext db, IApiResponseService responses)
    : IRequestHandler<GetClassAttendance, ApiResponse<ClassAttendanceReportDTO>>
{
    public async Task<ApiResponse<ClassAttendanceReportDTO>> Handle(GetClassAttendance request, CancellationToken cancellationToken)
    {
        var range = ClassAttendanceRange.Parse(request.Filters);
        var term = request.Search?.Trim() ?? "";
        if (request.Page < 1 || request.PageSize is < 1 or > 100 || request.Page > int.MaxValue / request.PageSize
            || term.Length > 120)
            throw new ArgumentException("La búsqueda o la página solicitada no es válida.");

        var query = BuildQuery(db, range, request.Filters.PendingOnly, term);
        var ordered = Sort(query, request.Sort, request.Descending).ThenBy(row => row.Activity.Id);
        var total = request.Export ? 0 : await query.CountAsync(cancellationToken);
        var results = request.Export ? ordered : ordered.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize);
        var rows = (await results.ToArrayAsync(cancellationToken)).Select(Map).ToArray();
        return responses.Success(new ClassAttendanceReportDTO(rows, request.Export ? rows.Length : total));
    }

    internal static IQueryable<MarkedActivity> BuildQuery(ISadContext context, ClassAttendanceRange range, bool pending, string term)
    {
        var query = from activity in ClassAttendanceQuery.Activities(context, range)
                    join mark in context.AsistenciaClases.AsNoTracking() on activity.Id equals mark.IdActividad into marks
                    from mark in marks.DefaultIfEmpty()
                    select new MarkedActivity { Activity = activity, Mark = mark };

        if (pending)
            query = query.Where(row => row.Mark == null || (row.Mark.Asistencia != true &&
                (row.Mark.Observaciones == null || row.Mark.Observaciones.Trim() == "" ||
                 row.Mark.Observaciones.Trim() == ClassAttendanceRules.Pending)));

        if (term.Length > 0)
            query = query.Where(row => row.Activity.Rooms.Contains(term) || row.Activity.Professor.Contains(term)
                || row.Activity.Subject.Contains(term) || row.Activity.Course.Contains(term)
                || row.Activity.Type.Contains(term) || row.Activity.School.Contains(term)
                || (row.Mark != null && ((row.Mark.Usuario ?? "").Contains(term) || (row.Mark.Observaciones ?? "").Contains(term))));

        return query;
    }

    private static IOrderedQueryable<MarkedActivity> Sort(IQueryable<MarkedActivity> query, string? sort, bool descending) =>
        sort switch
        {
            "date" => Order(query, row => row.Activity.Start.Date, descending).ThenBy(row => row.Activity.Start),
            "time" => Order(query, row => row.Activity.Start.TimeOfDay, descending),
            "room" => Order(query, row => row.Activity.Rooms, descending),
            "professor" => Order(query, row => row.Activity.Professor, descending),
            "attended" => Order(query, row => row.Mark != null && row.Mark.Asistencia == true, descending),
            "observation" => Order(query, row => row.Mark == null ? null : row.Mark.Observaciones, descending),
            "user" => Order(query, row => row.Mark == null ? null : row.Mark.Usuario, descending),
            "type" => Order(query, row => row.Activity.Type, descending),
            "subject" => Order(query, row => row.Activity.Subject, descending),
            "course" => Order(query, row => row.Activity.Course, descending),
            "school" => Order(query, row => row.Activity.School, descending),
            null or "" => query.OrderByDescending(row => row.Activity.Start.Date).ThenBy(row => row.Activity.Start),
            _ => throw new ArgumentException("La columna de ordenamiento no es válida."),
        };

    private static IOrderedQueryable<MarkedActivity> Order<TKey>(
        IQueryable<MarkedActivity> query, Expression<Func<MarkedActivity, TKey>> key, bool descending) =>
        descending ? query.OrderByDescending(key) : query.OrderBy(key);

    private static ClassAttendanceRowDTO Map(MarkedActivity row)
    {
        var activity = row.Activity;
        return new(activity.Id, DateOnly.FromDateTime(activity.Start), TimeOnly.FromDateTime(activity.Start),
            activity.Rooms.Replace("|", " / ", StringComparison.Ordinal), activity.Professor,
            row.Mark?.Asistencia == true, ClassAttendanceRules.DisplayObservation(row.Mark), row.Mark?.Usuario ?? "",
            activity.Type, activity.Subject, activity.Course, activity.School, ClassAttendanceRules.Version(activity.Id, row.Mark));
    }

    internal sealed class MarkedActivity
    {
        public required ClassAttendanceActivity Activity { get; init; }
        public AsistenciaClase? Mark { get; init; }
    }
}
