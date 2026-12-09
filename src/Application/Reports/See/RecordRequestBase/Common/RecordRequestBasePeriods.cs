using Application.Common.Interfaces;
using Domain.Entities.Sad.Tables.dbo;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.See.RecordRequestBase.Common;

internal static class RecordRequestBasePeriods
{
    public static IQueryable<PeriodoAcademico> Eligible(ISadContext context) =>
        context.PeriodosAcademicos.AsNoTracking().Where(row =>
            row.Escuela == "PREGRADO" && row.Periodo.Length == 5 && row.Periodo.CompareTo("20140") >= 0);
}
