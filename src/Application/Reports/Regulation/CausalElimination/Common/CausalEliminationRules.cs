namespace Application.Reports.Regulation.CausalElimination.Common;

/// <summary>
/// Validación y catálogo de causales del informe Causal de eliminación, migrado
/// desde <c>AplicacionReglamento/CausalEliminacion.aspx</c>.
/// </summary>
internal static class CausalEliminationRules
{
    public const string ConfirmMode = "confirm";
    public const string NoConfirmMode = "no-confirm";
    public const string EditMode = "edit";

    public const string ConfirmAction = "CONFIRMACION CAUSAL ELIMINACION";
    public const string EditAction = "EDICION CONFIRMACION CAUSAL ELIMINACION";
    public const string CausalSituation = "EN CAUSAL DE ELIMINACION";

    public static string Period(string? value)
    {
        var period = value?.Trim() ?? "";
        return period.Length is > 0 and <= 5
            ? period
            : throw new ArgumentException("El período no es válido.");
    }

    public static string StudentCode(string? value)
    {
        var code = value?.Trim() ?? "";
        return code.Length is > 0 and <= 20
            ? code
            : throw new ArgumentException("El alumno no es válido.");
    }

    public static string Mode(string? value)
    {
        var mode = value?.Trim().ToLowerInvariant() ?? "";
        return mode is ConfirmMode or NoConfirmMode or EditMode
            ? mode
            : throw new ArgumentException("El modo de confirmación no es válido.");
    }

    public static string Text(string? value) => value?.Trim() ?? "";

    /// <summary>El procedimiento marca las causales detectadas con <c>-1</c>; cualquier valor distinto de cero equivale a marcada.</summary>
    public static bool Flag(int? value) => value is not null and not 0;

    public static bool AnyCausal(
        bool aproboMenosUdPrimerSem, bool aproboMenosUdSemNormal,
        bool aproboMenosUdNuevasSemestre, bool aproboMenosUdSemVerano,
        bool reprobo2Vez, bool reprobo3Vez, bool reprobo4Vez,
        bool reproboMas100Ud, bool ausencia, bool masDe8Anos) =>
        aproboMenosUdPrimerSem || aproboMenosUdSemNormal || aproboMenosUdNuevasSemestre
        || aproboMenosUdSemVerano || reprobo2Vez || reprobo3Vez || reprobo4Vez
        || reproboMas100Ud || ausencia || masDe8Anos;

    /// <summary>Textos de las causales seleccionadas, en el orden en que las muestra el legacy.</summary>
    public static IReadOnlyList<string> SelectedCausals(
        bool aproboMenosUdPrimerSem, bool aproboMenosUdSemNormal,
        bool aproboMenosUdNuevasSemestre, bool aproboMenosUdSemVerano,
        bool reprobo2Vez, bool reprobo3Vez, bool reprobo4Vez,
        bool reproboMas100Ud, bool ausencia, bool masDe8Anos)
    {
        var labels = new List<string>(10);
        if (aproboMenosUdPrimerSem) labels.Add("Aprobó menos de 14 UD en el primer semestre.");
        if (aproboMenosUdSemNormal) labels.Add("Aprobó menos de 20 UD obligatorias/electivas en un semestre normal.");
        if (aproboMenosUdNuevasSemestre) labels.Add("Aprobó menos de las unidades docentes nuevas exigidas en un semestre normal.");
        if (aproboMenosUdSemVerano) labels.Add("Aprobó menos de las unidades docentes obligatorias/electivas exigidas en un semestre de verano.");
        if (reprobo2Vez) labels.Add("Reprobó al menos una cátedra en segunda oportunidad.");
        if (reprobo3Vez) labels.Add("Reprobó al menos una cátedra en tercera oportunidad.");
        if (reprobo4Vez) labels.Add("Reprobó al menos una cátedra en cuarta oportunidad.");
        if (reproboMas100Ud) labels.Add("Reprobó más de 100 UD durante la carrera.");
        if (ausencia) labels.Add("Presentó ausencia académica.");
        if (masDe8Anos) labels.Add("Han transcurrido más de 8 años desde su ingreso a la carrera.");
        return labels;
    }
}
