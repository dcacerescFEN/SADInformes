using System.Data;
using Microsoft.EntityFrameworkCore.Storage;
using Domain.Entities.Sad.Tables.dbo;
using Domain.Entities.Sad.Tables.Sad;
using Microsoft.EntityFrameworkCore;

namespace Application.Common.Interfaces;

public partial interface ISadContext : ISadContextFunctions
{
    DbSet<AudiPostgradoAlumnosGuia> AudiPostgradoAlumnosGuia { get; }
    DbSet<AudiEstadoPostgradoAlumnosGuia> AudiEstadoPostgradoAlumnosGuia { get; }
    DbSet<Alumno> Alumnos { get; }
    DbSet<Persona> Personas { get; }
    DbSet<PublicationDetail> PublicationDetails { get; }
    DbSet<EncuestaEgresado> EncuestaEgresados { get; }
    DbSet<EncuestaSalidaGraduado> EncuestaSalidaGraduados { get; }
    DbSet<Catedra> Catedras { get; }
    DbSet<Curso> Cursos { get; }
    DbSet<CursoProfesor> CursosProfesores { get; }
    DbSet<Clase> Clases { get; }
    DbSet<Docente> Docentes { get; }
    DbSet<AreaCatedra> AreasCatedras { get; }
    DbSet<CurriculumFormacionAcademica> FormacionesAcademicas { get; }
    DbSet<CurriculumFormacionAcademicaCargoTipo> TiposCargoAcademico { get; }
    DbSet<CatedraPlanEstudio> CatedrasPlanEstudio { get; }
    DbSet<PlanEstudioCatedra> PlanesEstudioCatedras { get; }
    DbSet<Area> Areas { get; }
    DbSet<PlanesFormacionCatedra> PlanesFormacionCatedras { get; }
    DbSet<VacantesCurso> VacantesCursos { get; }
    DbSet<AlumnosCatedra> AlumnosCatedras { get; }
    DbSet<ReprobadasReconocida> ReprobadasReconocidas { get; }
    DbSet<MovimientosInscripcion> MovimientosInscripcions { get; }
    DbSet<PostgradoAyudanteSigmaSinHistorial> PostgradoAyudantesSigmaSinHistorial { get; }
    DbSet<EvaluacionIssPostgradoCategoria> EvaluacionIssPostgradoCategorias { get; }
    DbSet<PagoDerechoBasicoAnualMonto> PagosDerechoBasicoAnualMontos { get; }
    DbSet<NotificacionCausalEliminacionPostgrado> NotificacionesCausalEliminacionPostgrado { get; }
    DbSet<CausalEliminacionPostgrado> CausalesEliminacionPostgrado { get; }
    DbSet<TipoCausalEliminacionPostgrado> TiposCausalEliminacionPostgrado { get; }
    DbSet<Solicitud89> Solicitudes89 { get; }
    DbSet<PeriodoAcademico> PeriodosAcademicos { get; }
    DbSet<DisciplinaDeportiva> DisciplinasDeportivas { get; }
    DbSet<CausalEliminacionRevision> CausalEliminacionRevisiones { get; }
    DbSet<ComitePermanenciaObservacion> ComitePermanenciaObservaciones { get; }
    DbSet<ComitePermanenciaResolucion> ComitePermanenciaResoluciones { get; }
    DbSet<CeremoniaTitulacionAlumno> CeremoniasTitulacionAlumnos { get; }
    DbSet<Actividade> Actividades { get; }
    DbSet<Sala> Salas { get; }
    DbSet<Sector> Sectores { get; }
    DbSet<UnidadesResponsablesCurso> UnidadesResponsablesCursos { get; }
    DbSet<AsistenciaClase> AsistenciaClases { get; }
    DbSet<AsistenciaClasesAuditorium> AsistenciaClasesAuditoria { get; }


    Task<IDbContextTransaction> BeginTransactionAsync(IsolationLevel isolationLevel, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
