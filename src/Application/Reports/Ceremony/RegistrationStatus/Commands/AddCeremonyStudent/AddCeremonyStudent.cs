using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Ceremony.RegistrationStatus.Common;
using Domain.Common;

namespace Application.Reports.Ceremony.RegistrationStatus.Commands.AddCeremonyStudent;

public sealed record AddCeremonyStudent(
    string? Period, string? Promotion, string? Career, string? StudentCode, string? Text, string User)
    : IRequest<ApiResponse<AddCeremonyStudentResultDTO>>;

public sealed record AddCeremonyStudentResultDTO(bool Added);

public sealed class AddCeremonyStudentHandler(
    ISadContext context, ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<AddCeremonyStudent, ApiResponse<AddCeremonyStudentResultDTO>>
{
    public async Task<ApiResponse<AddCeremonyStudentResultDTO>> Handle(
        AddCeremonyStudent request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.User) || request.User.Length > 20)
            throw new ArgumentException("No se pudo identificar al usuario.");
        var period = CeremonyRegistrationRules.Period(request.Period);
        var promotion = CeremonyRegistrationRules.Period(request.Promotion);
        var rows = await CeremonyStudentRules.SearchAsync(procedures, context, period, promotion,
            request.Career ?? "", request.Text, cancellationToken);
        var candidate = rows.FirstOrDefault(row => row.StudentCode == (request.StudentCode ?? "").Trim())
            ?? throw new ArgumentException("El alumno no está disponible para agregar a la ceremonia.");
        if (context.CeremoniasTitulacionAlumnos.Any(row =>
                row.Periodo == period && row.CodAlumno == candidate.StudentCode))
            throw new ArgumentException("El alumno ya está inscrito en la ceremonia para el período seleccionado.");
        context.CeremoniasTitulacionAlumnos.Add(new Domain.Entities.Sad.Tables.dbo.CeremoniaTitulacionAlumno
        {
            Periodo = period,
            CodAlumno = candidate.StudentCode,
            Estado = "PENDIENTE",
            Notas = candidate.Average,
            UsuarioFuncionario = request.User,
            FechaActualizacionFuncionario = DateTime.Now,
        });
        await context.SaveChangesAsync(cancellationToken);
        return responses.Success(new AddCeremonyStudentResultDTO(true));
    }
}
