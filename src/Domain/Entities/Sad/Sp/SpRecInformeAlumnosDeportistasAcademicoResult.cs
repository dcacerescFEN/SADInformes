using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Sad.Sp;

public sealed class SpRecInformeAlumnosDeportistasAcademicoResult
{
    [Column("1er Apellido")]
    public string FirstLastName { get; set; } = null!;

    [Column("2do Apellido")]
    public string SecondLastName { get; set; } = null!;

    [Column("Nombre")]
    public string Name { get; set; } = null!;

    [Column("RUT")]
    public string Rut { get; set; } = null!;

    [Column("Código Estudiante")]
    public string StudentCode { get; set; } = null!;

    [Column("Carrera")]
    public string Career { get; set; } = null!;

    [Column("Deporte")]
    public string Sport { get; set; } = null!;

    [Column("Tipo Ingreso")]
    public string EntryType { get; set; } = null!;

    [Column("Nivel Deportivo")]
    public string? AthleticLevel { get; set; }

    [Column("Correo FEN")]
    public string Email { get; set; } = null!;

    [Column("Créditos en Carga")]
    public int LoadedCredits { get; set; }

    [Column("Créditos Aprobados Semestre")]
    public int PassedCredits { get; set; }

    [Column("Créditos Reprobados Actuales")]
    public int FailedCredits { get; set; }

    [Column("Ramos en Repitencia")]
    public int RepeatedCourses { get; set; }

    [Column("Solicitudes de Permanencia")]
    public int PermanenceRequests { get; set; }
}
