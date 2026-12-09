using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Sad.Sp;

public sealed class SpRecAuthorPublicationsResult
{
    public string? Nombre { get; set; }

    [Column("Cod_Persona")]
    public string? PersonCode { get; set; }

    [Column("PRJ ISI")]
    public int PrjIsi { get; set; }

    [Column("PRJ ISI Corregido")]
    public decimal PrjIsiWeighted { get; set; }

    [Column("PRJ INTERNACIONAL NO ISI")]
    public int PrjInternational { get; set; }

    [Column("PRJ INTERNACIONAL NO ISI Corregido")]
    public decimal PrjInternationalWeighted { get; set; }

    [Column("PRJ NACIONAL")]
    public int PrjNational { get; set; }

    [Column("PRJ NACIONAL Corregido")]
    public decimal PrjNationalWeighted { get; set; }

    [Column("Research Monographs")]
    public int ResearchMonographs { get; set; }

    [Column("Research Monographs Corregido")]
    public decimal ResearchMonographsWeighted { get; set; }

    [Column("Libro")]
    public int Book { get; set; }

    [Column("Libro Corregido")]
    public decimal BookWeighted { get; set; }

    [Column("Capítulo de Libro")]
    public int BookChapter { get; set; }

    [Column("Capitulo de Libro Corregido")]
    public decimal BookChapterWeighted { get; set; }

    [Column("Peer Reviewed Proceedings")]
    public int PeerReviewedProceedings { get; set; }

    [Column("Peer Reviewed Proceedings Corregido")]
    public decimal PeerReviewedProceedingsWeighted { get; set; }

    [Column("Peer Reviewed Paper Presentations")]
    public int PeerReviewedPaperPresentations { get; set; }

    [Column("Peer Reviewed Paper Presentations Corregido")]
    public decimal PeerReviewedPaperPresentationsWeighted { get; set; }

    [Column("Faculty Research Seminar")]
    public int FacultyResearchSeminar { get; set; }

    [Column("Faculty Research Seminar Corregido")]
    public decimal FacultyResearchSeminarWeighted { get; set; }

    [Column("Non Peer Reviewed Journals")]
    public int NonPeerReviewedJournals { get; set; }

    [Column("Non Peer Reviewed Journals Corregido")]
    public decimal NonPeerReviewedJournalsWeighted { get; set; }

    [Column("Others")]
    public int Others { get; set; }

    [Column("Others Corregido")]
    public decimal OthersWeighted { get; set; }

    [Column("Learning Pedagogical Research")]
    public int LearningPedagogicalResearch { get; set; }

    [Column("Learning Pedagogical Corregido")]
    public decimal LearningPedagogicalResearchWeighted { get; set; }

    [Column("Contributions Practice")]
    public int ContributionsPractice { get; set; }

    [Column("Contributions Practice Corregido")]
    public decimal ContributionsPracticeWeighted { get; set; }

    [Column("Discipline Based Research")]
    public int DisciplineBasedResearch { get; set; }

    [Column("Discipline Based Research Corregido")]
    public decimal DisciplineBasedResearchWeighted { get; set; }

    [Column("Sin Datos")]
    public int NoData { get; set; }

    [Column("Sin Datos Corregido")]
    public decimal NoDataWeighted { get; set; }
}
