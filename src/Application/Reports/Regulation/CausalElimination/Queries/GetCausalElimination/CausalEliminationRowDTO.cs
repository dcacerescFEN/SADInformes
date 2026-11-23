namespace Application.Reports.Regulation.CausalElimination.Queries.GetCausalElimination;

public sealed record CausalEliminationRowDTO(
    string StudentCode,
    string Name,
    string Career,
    string Situation,
    bool AproboMenosUdPrimerSem,
    bool AproboMenosUdPrimerAno,
    bool AproboMenosUdSemVerano,
    bool AproboMenosUdSemNormal,
    bool Reprobo2Vez,
    bool Reprobo3Vez,
    bool Reprobo4Vez,
    bool ReproboMas100Ud,
    bool Ausencia,
    bool MasDe8Anios,
    bool AproboMenosUdNuevasSemestre,
    bool Confirmed,
    string Responsible,
    string ConfirmedAt);
