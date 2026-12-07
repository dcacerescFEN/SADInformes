using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.SelectiveStudentLists.Common;
using Domain.Common;

namespace Application.Reports.Others.SelectiveStudentLists.Queries.GetSelectiveStudentListFilters;

public sealed record GetSelectiveStudentListFilters(string? StudentType)
    : IRequest<ApiResponse<SelectiveStudentListFiltersDTO>>;

public sealed class GetSelectiveStudentListFiltersHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetSelectiveStudentListFilters, ApiResponse<SelectiveStudentListFiltersDTO>>
{
    public async Task<ApiResponse<SelectiveStudentListFiltersDTO>> Handle(
        GetSelectiveStudentListFilters request, CancellationToken cancellationToken)
    {
        if (request.StudentType is not null && !SelectiveStudentListCatalogues.HasCode(request.StudentType, 30))
            throw new ArgumentException("El tipo de alumno no es válido.");

        var types = await SelectiveStudentListCatalogues.GetTypes(procedures, cancellationToken);
        if (request.StudentType is not null && !types.Any(row => row.Tipo == request.StudentType))
            throw new ArgumentException("El tipo de alumno no es válido.");

        var studentType = request.StudentType ?? types.FirstOrDefault()?.Tipo;
        var situations = studentType is null
            ? []
            : await SelectiveStudentListCatalogues.GetSituations(procedures, studentType, cancellationToken);
        var periods = await SelectiveStudentListCatalogues.GetPeriods(procedures, cancellationToken);

        return responses.Success(new SelectiveStudentListFiltersDTO(
            types.Select(row => new SelectiveStudentListOptionDTO(row.Tipo, row.Nombre ?? row.Tipo)).ToArray(),
            situations.Select(row => new SelectiveStudentListOptionDTO(row.Codigo, row.Descripcion)).ToArray(),
            periods.Where(row => row.Periodo is not null)
                .Select(row => new SelectiveStudentListOptionDTO(row.Periodo!, row.PeriodoLargo ?? row.Periodo!)).ToArray(),
            SelectiveStudentListCatalogues.Majors.Select(row => new SelectiveStudentListOptionDTO(row.Value, row.Text)).ToArray(),
            SelectiveStudentListColumns.Optional.Select(column => new SelectiveStudentListOptionDTO(column.Key, column.Label)).ToArray(),
            studentType,
            studentType is not null && SelectiveStudentListCatalogues.ShowsMajor(studentType)));
    }
}
