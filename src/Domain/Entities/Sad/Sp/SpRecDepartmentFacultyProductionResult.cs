using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Sad.Sp;

public sealed class SpRecDepartmentFacultyProductionResult
{
    public string? Año { get; set; }

    [Column("PRJ ISI")]
    public int PrjIsi { get; set; }

    [Column("PRJ Nacional")]
    public int PrjNational { get; set; }

    [Column("PRJ Internacional no ISI")]
    public int PrjInternational { get; set; }

    [Column("Libro")]
    public int Book { get; set; }

    [Column("Capitulo de Libro")]
    public int BookChapter { get; set; }

    [Column("Research Monographs")]
    public int ResearchMonographs { get; set; }

    [Column("Peer Reviewed Proceedings")]
    public int PeerReviewedProceedings { get; set; }

    [Column("Peer Reviewed Paper Presentations")]
    public int PeerReviewedPaperPresentations { get; set; }

    [Column("Non Peer Reviewed Journals")]
    public int NonPeerReviewedJournals { get; set; }

    [Column("Faculty Research Seminar")]
    public int FacultyResearchSeminar { get; set; }

    [Column("Revista Profesional con comité editorial")]
    public int EditorialJournal { get; set; }

    [Column("Caso")]
    public int Case { get; set; }

    [Column("Columna de Opinion")]
    public int OpinionColumn { get; set; }

    [Column("Others")]
    public int Others { get; set; }

    [Column("Learning Pedagogical Research")]
    public int LearningPedagogicalResearch { get; set; }

    [Column("Contributions Practice")]
    public int ContributionsPractice { get; set; }

    [Column("Discipline Based Research")]
    public int DisciplineBasedResearch { get; set; }
}
