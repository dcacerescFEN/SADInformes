using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.SelectiveStudentLists.Common;
using Domain.Common;
using static Application.Reports.Others.SelectiveStudentLists.Common.SelectiveStudentListCatalogues;

namespace Application.Reports.Others.SelectiveStudentLists.Queries.GetSelectiveStudentList;

public sealed record GetSelectiveStudentList(SelectiveStudentListRequestDTO Filters)
    : IRequest<ApiResponse<SelectiveStudentListDTO>>;

public sealed class GetSelectiveStudentListHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetSelectiveStudentList, ApiResponse<SelectiveStudentListDTO>>
{
    public async Task<ApiResponse<SelectiveStudentListDTO>> Handle(
        GetSelectiveStudentList request, CancellationToken cancellationToken)
    {
        var filters = request.Filters;
        var nameColumns = filters.NameFormat switch
        {
            "junto" => SelectiveStudentListColumns.FullName,
            "separado" => SelectiveStudentListColumns.SplitName,
            _ => throw new ArgumentException("El formato del nombre no es válido."),
        };
        var fields = filters.Fields ?? [];
        var optionalColumns = SelectiveStudentListColumns.Optional;
        if (fields.Count > optionalColumns.Count
            || fields.Any(key => !optionalColumns.Any(column => column.Key == key)))
            throw new ArgumentException("Uno o más campos de la lista no son válidos.");

        if (!HasCode(filters.StudentType, 30))
            throw new ArgumentException("El tipo de alumno no es válido.");
        if (!HasCode(filters.Situation, 76))
            throw new ArgumentException("La situación académica no es válida.");
        var situationParts = filters.Situation!.Split('|', 2);
        var situation = situationParts[0];
        var reason = situationParts.Length == 2 ? situationParts[1] : "%";
        if (!HasCode(situation, 25) || !HasCode(reason, 50))
            throw new ArgumentException("La situación académica no es válida.");

        var major = filters.Major ?? "Todas";
        if (!Majors.Any(option => option.Value == major) || (major != "Todas" && !ShowsMajor(filters.StudentType!)))
            throw new ArgumentException("La mención no es válida.");
        var selectedPeriods = new[] { filters.EntryPeriod, filters.AttendedPeriod, filters.GraduationPeriod };
        if (selectedPeriods.Any(period => !HasCode(period, 5)))
            throw new ArgumentException("Uno o más períodos no son válidos.");

        var types = await GetTypes(procedures, cancellationToken);
        if (!types.Any(row => row.Tipo == filters.StudentType))
            throw new ArgumentException("El tipo de alumno no es válido.");
        var situations = await GetSituations(procedures, filters.StudentType!, cancellationToken);
        if (!situations.Any(row => row.Codigo == filters.Situation))
            throw new ArgumentException("La situación académica no es válida.");
        var periods = await GetPeriods(procedures, cancellationToken);
        if (selectedPeriods.Any(period => !periods.Any(row => row.Periodo == period)))
            throw new ArgumentException("Uno o más períodos no son válidos.");

        var columns = nameColumns.Concat(optionalColumns.Where(column => fields.Contains(column.Key))).ToArray();
        var students = await procedures.SpRec_AlumnosTodoAsync(
            AllAsWildcard(filters.StudentType!), AllAsWildcard(situation), reason, AllAsWildcard(major),
            AllAsWildcard(filters.EntryPeriod!), AllAsWildcard(filters.AttendedPeriod!),
            AllAsWildcard(filters.GraduationPeriod!), "%", cancellationToken: cancellationToken) ?? [];
        return responses.Success(new SelectiveStudentListDTO(
            columns.Select(column => new SelectiveStudentListColumnDTO(column.Key, column.Label)).ToArray(),
            students.Select(student => (IReadOnlyDictionary<string, string?>)columns.ToDictionary(
                column => column.Key, column => column.Value(student))).ToArray()));
    }

    private static string AllAsWildcard(string value) => value is "Todas" or "Todos" ? "%" : value;
}
