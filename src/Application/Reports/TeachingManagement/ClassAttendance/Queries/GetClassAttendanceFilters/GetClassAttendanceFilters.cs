using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.TeachingManagement.ClassAttendance.Common;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.TeachingManagement.ClassAttendance.Queries.GetClassAttendanceFilters;

public sealed record GetClassAttendanceFilters(bool CanEdit) : IRequest<ApiResponse<ClassAttendanceOptionsDTO>>;

public sealed class GetClassAttendanceFiltersHandler(ISadContext db, IApiResponseService responses)
    : IRequestHandler<GetClassAttendanceFilters, ApiResponse<ClassAttendanceOptionsDTO>>
{
    public async Task<ApiResponse<ClassAttendanceOptionsDTO>> Handle(GetClassAttendanceFilters request, CancellationToken cancellationToken)
    {
        var sectors = await ClassAttendanceQuery.Sectors(db).Where(row => row.Estado).OrderBy(row => row.IdSector)
            .Select(row => new ClassAttendanceSectorDTO(row.CodSector.Trim(), row.NombreSector.Trim()))
            .ToArrayAsync(cancellationToken);
        return responses.Success(new ClassAttendanceOptionsDTO([new("TODOS", "Todos"), .. sectors], request.CanEdit));
    }
}
