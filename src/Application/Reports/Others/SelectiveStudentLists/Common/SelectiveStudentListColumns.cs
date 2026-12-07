using Domain.Entities.Sad.Sp;

namespace Application.Reports.Others.SelectiveStudentLists.Common;

internal static class SelectiveStudentListColumns
{
    internal sealed record Column(string Key, string Label, Func<SpRecAlumnosTodoResult, string?> Value);

    public static readonly IReadOnlyList<Column> FullName =
    [
        new("Nombre", "Nombre", row => row.Nombre),
    ];

    public static readonly IReadOnlyList<Column> SplitName =
    [
        new("Apellido1", "Apellido1", row => row.Apellido1),
        new("Apellido2", "Apellido2", row => row.Apellido2),
        new("Nombre1", "Nombre1", row => row.Nombre1),
        new("Nombre2", "Nombre2", row => row.Nombre2),
    ];

    public static readonly IReadOnlyList<Column> Optional =
    [
        new("Matricula", "Matrícula", row => row.Matricula),
        new("Rut", "Rut", row => row.Rut),
        new("Cod_Alumno", "Código de Alumno", row => row.Cod_Alumno),
        new("Cod_Persona", "Código de Persona", row => row.Cod_Persona),
        new("Situacion", "Situación Académica", row => row.Situacion),
        new("Mencion", "Mención", row => row.Mencion),
        new("Decreto", "Decreto", row => row.Decreto),
        new("Prioridad", "Prioridad", row => row.Prioridad),
        new("EMail", "Correo Electrónico FEN", row => row.EMail),
        new("CorreoPersonal", "Correo Electrónico Personal", row => row.CorreoPersonal),
        new("Telefono", "Teléfono", row => row.Telefono),
        new("Direccion", "Dirección", row => row.Direccion),
        new("Comuna", "Comuna", row => row.Comuna),
        new("Ciudad", "Ciudad", row => row.Ciudad),
        new("Region", "Región", row => row.Region),
        new("Sexo", "Sexo", row => row.Sexo),
        new("FechaNacimiento", "Fecha de Nacimiento", row => row.FechaNacimiento),
        new("EstadoCivil", "Estado Civil", row => row.EstadoCivil),
        new("Colegio", "Colegio", row => row.Colegio),
        new("AñoEgresoColegio", "Año de Egreso del Colegio", row => row.AñoEgresoColegio),
        new("TipoIngreso", "Tipo Ingreso", row => row.TipoIngreso),
        new("PuntajeIngreso", "Puntaje Ingreso", row => row.PuntajeIngreso),
        new("PreferenciaPostulacion", "Preferencia Postulación", row => row.PreferenciaPostulacion),
        new("SemestreIngreso", "Semestre de Ingreso", row => row.SemestreIngreso),
        new("UltSemCursado", "Último Semestre Cursado", row => row.UltSemCursado),
        new("SemPermNormal", "Sem. Permanencia Normales", row => row.SemPermNormal),
        new("SemPermExtra", "Sem. Permanencia Extraordinarios", row => row.SemPermExtra),
        new("CatRecon", "Cátedras Reconocidas", row => row.CatRecon),
        new("UdRecon", "Suma de UD Reconocidas", row => row.UdRecon),
        new("CatAprob1ra", "Cátedras Aprobadas 1a", row => row.CatAprob1ra),
        new("UdAprob1ra", "Suma de UD Aprobadas 1ra", row => row.UdAprob1ra),
        new("CatAprob2da", "Cátedras Aprobadas 2da", row => row.CatAprob2da),
        new("UdAprob2da", "Suma de UD Aprobadas 2da", row => row.UdAprob2da),
        new("CatAprob3ra", "Cátedras Aprobadas 3ra", row => row.CatAprob3ra),
        new("UdAprob3ra", "Suma de UD Aprobadas 3ra", row => row.UdAprob3ra),
        new("CatApro", "Cátedras Aprobadas", row => row.CatApro),
        new("UdApro", "Suma de UD Aprobadas", row => row.UdApro),
        new("CatRepro", "Cátedras Reprobadas", row => row.CatRepro),
        new("UdRepro", "Suma de UD Reprobadas", row => row.UdRepro),
        new("NotaUdRepro", "Suma de Notas por UD Reprobadas", row => row.NotaUdRepro),
        new("NotaUdRecon", "Suma de Notas por UD Reconocidas", row => row.NotaUdRecon),
        new("PromApro", "Promedio Aprobadas", row => row.PromApro),
        new("PromAproRepro", "Promedio Aprobadas y Reprobadas", row => row.PromAproRepro),
        new("PromAproRecon", "Promedio Aprobadas y Reconocidas", row => row.PromAproRecon),
        new("PromAproReproRecon", "Promedio Aprobadas, Reprobadas y Homologadas", row => row.PromAproReproRecon),
    ];
}
