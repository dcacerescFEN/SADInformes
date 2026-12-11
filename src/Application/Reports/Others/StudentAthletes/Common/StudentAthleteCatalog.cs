using Application.Common.Interfaces;
using Domain.Entities.Sad.Tables.dbo;

namespace Application.Reports.Others.StudentAthletes.Common;

internal static class StudentAthleteCatalog
{
    public static IQueryable<string> Periods(ISadContext context) => context.PeriodosAcademicos
        .Where(row => row.Periodo.Trim().Length >= 1 && row.Periodo.Trim().Length <= 5)
        .Select(row => row.Periodo.Trim())
        .Distinct();

    public static IQueryable<DisciplinaDeportiva> Disciplines(ISadContext context) =>
        context.DisciplinasDeportivas.Where(row => row.Activo);

    public static string PeriodLabel(string period)
    {
        if (period.Length != 5) return period;
        var term = period[4] switch
        {
            '0' => "Verano",
            '1' => "Otoño",
            '2' => "Primavera",
            'A' => "Verano Grad.",
            'B' => "Otoño I Grad.",
            'C' => "Otoño II Grad.",
            'D' => "Invierno Grad.",
            'E' => "Primavera I Grad.",
            'F' => "Primavera II Grad.",
            _ => null,
        };
        return term is null ? period : $"{term} {period[..4]}";
    }
}
