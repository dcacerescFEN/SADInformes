using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Ceremony.RegistrationStatus.Common;
using Domain.Common;

namespace Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyStudents;

public sealed record GetCeremonyStudents(
    string? Period, string? Promotion, string? Career, string? Text)
    : IRequest<ApiResponse<IReadOnlyList<CeremonyStudentDTO>>>;

public sealed class GetCeremonyStudentsHandler(
    ISadContext context, ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetCeremonyStudents, ApiResponse<IReadOnlyList<CeremonyStudentDTO>>>
{
    public async Task<ApiResponse<IReadOnlyList<CeremonyStudentDTO>>> Handle(
        GetCeremonyStudents request, CancellationToken cancellationToken)
    {
        var period = CeremonyRegistrationRules.Period(request.Period);
        var promotion = CeremonyRegistrationRules.Period(request.Promotion);
        var rows = await CeremonyStudentRules.SearchAsync(
            procedures, context, period, promotion, request.Career ?? "", request.Text, cancellationToken);
        return responses.Success(rows);
    }
}
