using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.HealthForm.Common;
using Domain.Common;

namespace Application.Reports.Others.HealthForm.Queries.GetHealthForm;

public sealed record GetHealthForm(int Filter, string? EntryPeriod) : IRequest<ApiResponse<HealthFormDTO>>;

public sealed class GetHealthFormHandler(
    IDocenciaWebProcedures procedures, IStudentPhotoSettings photos, IApiResponseService responses)
    : IRequestHandler<GetHealthForm, ApiResponse<HealthFormDTO>>
{
    public async Task<ApiResponse<HealthFormDTO>> Handle(GetHealthForm request, CancellationToken ct)
    {
        if (request.Filter is < 0 or > 18)
            throw new ArgumentException("Seleccione un filtro de salud válido.");

        var period = request.EntryPeriod?.Trim();
        if (string.IsNullOrEmpty(period) && request.Filter != 0)
            throw new ArgumentException("Seleccione un período de ingreso para filtrar por condición.");
        if (!string.IsNullOrEmpty(period) && !HealthFormPeriods.IsValid(period))
            throw new ArgumentException("Seleccione un período de ingreso válido.");

        var results = string.IsNullOrEmpty(period)
            ? await procedures.SpRec_FormularioSaludAsync(cancellationToken: ct)
            : await procedures.SpRec_FormularioSaludFiltrosAsync(request.Filter, period, cancellationToken: ct);
        var defaultPhoto = photos.BaseUrl + "perfilNN.jpg";
        var rows = results.Select(row => new HealthFormRowDTO(
            string.IsNullOrWhiteSpace(row.Cod_Persona)
                ? defaultPhoto : photos.BaseUrl + Uri.EscapeDataString(row.Cod_Persona.Trim()) + ".jpg",
            row.Nombre, row.Peso, row.Estatura, Lines(row.Prevision, row.PrevisionDetalle),
            Lines(row.NombreContacto, row.NumeroContacto), Lines(row.TrasladarHospital, row.TrasladarClinica),
            Lines(row.Diabetes, row.DiabetesSiNo), Lines(row.Hipertension, row.HipertensionSiNo),
            Lines(row.Colesterol, row.ColesterolSiNo), Lines(row.Sobrepeso, row.SobrepesoSiNo),
            Lines(row.EnfermedadFamiliar, row.EnfermedadFamiliarDetalle), Lines(row.Alcohol, row.Fuma, row.Drogas),
            Lines(row.EnfermedadImportante, row.EnfermedadImportanteDetalle), Lines(row.Alergia, row.AlergiaDetalle),
            Lines(row.Cirugia, row.CirugiaDetalle), Lines(row.Antecedentes, row.AntecedentesDetalles),
            Lines(row.Medicamentos, row.MedicamentosDetalle),
            Lines(row.DolorPecho, row.FaltaAire, row.Cansacio, row.Taquicardia, row.PerdidaConciencia))).ToArray();
        return responses.Success(new HealthFormDTO(rows, defaultPhoto));
    }

    private static string Lines(params string?[] values) =>
        string.Join('\n', values.Select(value => value?.Trim()).Where(value => !string.IsNullOrEmpty(value)));
}
