using Application.Common.Interfaces;

namespace Application.Reports.See.PendingRecords.Common;

internal static class PendingRecordPeriods
{
    public static async Task<string[]> Load(ISadContextProcedures procedures, CancellationToken ct)
    {
        var rows = await procedures.SpRec_SAD_Periodos_Academicos_Listado_Solicitud_ActasAsync(cancellationToken: ct);
        return rows.Select(row => row.Periodo.Trim()).Where(period => period.Length == 5)
            .Distinct(StringComparer.Ordinal).OrderDescending(StringComparer.Ordinal).ToArray();
    }
}
