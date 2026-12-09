using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;

namespace Application.Reports.Others.AcademicLoadAudit.Queries.GetAcademicLoadAudit;

public sealed record GetAcademicLoadAudit(string? Course, string? Professor, string? Username)
    : IRequest<ApiResponse<AcademicLoadAuditDTO>>;

public sealed class GetAcademicLoadAuditHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetAcademicLoadAudit, ApiResponse<AcademicLoadAuditDTO>>
{
    public async Task<ApiResponse<AcademicLoadAuditDTO>> Handle(GetAcademicLoadAudit request, CancellationToken ct)
    {
        var course = Filter(request.Course, "Cátedra");
        var professor = Filter(request.Professor, "Profesor");
        var username = Filter(request.Username, "Username");
        var results = await procedures.SpRec_TipoCargaAuditoriaAsync(course, professor, username, cancellationToken: ct) ?? [];
        var rows = results.OrderByDescending(row => row.Fecha_Mod).Select(row => new AcademicLoadAuditRowDTO(
            row.Periodo, row.Cod_Catedra, row.Nom_Catedra, row.Nom_Catedra_Ingles, row.Cod_Seccion,
            row.Cod_Profesor, row.Nombre_Apellidos, row.TieneCargaAntiguo, row.TieneCargaNuevo,
            row.Usuario_Mod, row.Fecha_Mod)).ToArray();
        return responses.Success(new AcademicLoadAuditDTO(rows));
    }

    private static string Filter(string? input, string label)
    {
        var value = input?.Trim();
        if (value is { Length: > 50 })
            throw new ArgumentException($"El filtro {label} admite hasta 50 caracteres.");
        return string.IsNullOrEmpty(value) ? "Todos" : value;
    }
}
