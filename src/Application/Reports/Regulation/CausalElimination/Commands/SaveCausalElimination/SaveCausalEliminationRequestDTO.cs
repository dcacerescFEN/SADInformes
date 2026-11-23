namespace Application.Reports.Regulation.CausalElimination.Commands.SaveCausalElimination;

/// <summary>
/// Cuerpo del guardado de la causal de eliminación. El usuario y la dirección del
/// cliente no viajan en el cuerpo: los toma el endpoint del contexto autenticado.
/// </summary>
public sealed record SaveCausalEliminationRequestDTO(
    string? StudentCode,
    string? Period,
    bool AproboMenosUdPrimerSem,
    bool AproboMenosUdSemNormal,
    bool AproboMenosUdNuevasSemestre,
    bool AproboMenosUdSemVerano,
    bool Reprobo2Vez,
    bool Reprobo3Vez,
    bool Reprobo4Vez,
    bool ReproboMas100Ud,
    bool Ausencia,
    bool MasDe8Anios,
    string? Mode);
