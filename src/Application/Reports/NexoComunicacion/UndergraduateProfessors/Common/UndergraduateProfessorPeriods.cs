using Application.Common.Interfaces;
using Domain.Entities.Sad.Tables.dbo;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.NexoComunicacion.UndergraduateProfessors.Common;

internal static class UndergraduateProfessorPeriods
{
    public static IQueryable<PeriodoAcademico> Eligible(ISadContext context) =>
        context.PeriodosAcademicos.AsNoTracking()
            .Where(row => row.Escuela == "PREGRADO" && row.Periodo.Length > 0 && row.Periodo.Length <= 5);
}
