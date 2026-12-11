using System.Data;
using Microsoft.EntityFrameworkCore.Storage;
using Domain.Entities.Sad.Tables.dbo;
using Domain.Entities.Sad.Tables.Sad;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

/// <summary>
/// Definition of SAD tables and generic transaction support.
/// Module queries and commands belong to Application;
/// stored-procedure execution belongs to SadContextProcedures.
/// </summary>
public partial class SadContext(DbContextOptions<SadContext> options)
    : DbContext(options), Application.Common.Interfaces.ISadContext
{
    public DbSet<AudiPostgradoAlumnosGuia> AudiPostgradoAlumnosGuia => Set<AudiPostgradoAlumnosGuia>();
    public DbSet<AudiEstadoPostgradoAlumnosGuia> AudiEstadoPostgradoAlumnosGuia => Set<AudiEstadoPostgradoAlumnosGuia>();
    public DbSet<Alumno> Alumnos => Set<Alumno>();
    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<PublicationDetail> PublicationDetails => Set<PublicationDetail>();
    public DbSet<EncuestaEgresado> EncuestaEgresados => Set<EncuestaEgresado>();
    public DbSet<EncuestaSalidaGraduado> EncuestaSalidaGraduados => Set<EncuestaSalidaGraduado>();
    public DbSet<Catedra> Catedras => Set<Catedra>();
    public DbSet<Curso> Cursos => Set<Curso>();
    public DbSet<CursoProfesor> CursosProfesores => Set<CursoProfesor>();
    public DbSet<Clase> Clases => Set<Clase>();
    public DbSet<Docente> Docentes => Set<Docente>();
    public DbSet<AreaCatedra> AreasCatedras => Set<AreaCatedra>();
    public DbSet<CurriculumFormacionAcademica> FormacionesAcademicas => Set<CurriculumFormacionAcademica>();
    public DbSet<CurriculumFormacionAcademicaCargoTipo> TiposCargoAcademico => Set<CurriculumFormacionAcademicaCargoTipo>();
    public DbSet<CatedraPlanEstudio> CatedrasPlanEstudio => Set<CatedraPlanEstudio>();
    public DbSet<PlanEstudioCatedra> PlanesEstudioCatedras => Set<PlanEstudioCatedra>();
    public DbSet<Area> Areas => Set<Area>();
    public DbSet<PlanesFormacionCatedra> PlanesFormacionCatedras => Set<PlanesFormacionCatedra>();
    public DbSet<VacantesCurso> VacantesCursos => Set<VacantesCurso>();
    public DbSet<AlumnosCatedra> AlumnosCatedras => Set<AlumnosCatedra>();
    public DbSet<ReprobadasReconocida> ReprobadasReconocidas => Set<ReprobadasReconocida>();
    public DbSet<MovimientosInscripcion> MovimientosInscripcions => Set<MovimientosInscripcion>();
    public DbSet<PostgradoAyudanteSigmaSinHistorial> PostgradoAyudantesSigmaSinHistorial => Set<PostgradoAyudanteSigmaSinHistorial>();
    public DbSet<EvaluacionIssPostgradoCategoria> EvaluacionIssPostgradoCategorias => Set<EvaluacionIssPostgradoCategoria>();
    public DbSet<PagoDerechoBasicoAnualMonto> PagosDerechoBasicoAnualMontos => Set<PagoDerechoBasicoAnualMonto>();
    public DbSet<NotificacionCausalEliminacionPostgrado> NotificacionesCausalEliminacionPostgrado => Set<NotificacionCausalEliminacionPostgrado>();
    public DbSet<CausalEliminacionPostgrado> CausalesEliminacionPostgrado => Set<CausalEliminacionPostgrado>();
    public DbSet<TipoCausalEliminacionPostgrado> TiposCausalEliminacionPostgrado => Set<TipoCausalEliminacionPostgrado>();
    public DbSet<Solicitud89> Solicitudes89 => Set<Solicitud89>();
    public DbSet<PeriodoAcademico> PeriodosAcademicos => Set<PeriodoAcademico>();
    public DbSet<DisciplinaDeportiva> DisciplinasDeportivas => Set<DisciplinaDeportiva>();
    public DbSet<CausalEliminacionRevision> CausalEliminacionRevisiones => Set<CausalEliminacionRevision>();
    public DbSet<ComitePermanenciaObservacion> ComitePermanenciaObservaciones => Set<ComitePermanenciaObservacion>();
    public DbSet<ComitePermanenciaResolucion> ComitePermanenciaResoluciones => Set<ComitePermanenciaResolucion>();
    public DbSet<CeremoniaTitulacionAlumno> CeremoniasTitulacionAlumnos => Set<CeremoniaTitulacionAlumno>();
    public DbSet<Actividade> Actividades => Set<Actividade>();
    public DbSet<Sala> Salas => Set<Sala>();
    public DbSet<Sector> Sectores => Set<Sector>();
    public DbSet<UnidadesResponsablesCurso> UnidadesResponsablesCursos => Set<UnidadesResponsablesCurso>();
    public DbSet<AsistenciaClase> AsistenciaClases => Set<AsistenciaClase>();
    public DbSet<AsistenciaClasesAuditorium> AsistenciaClasesAuditoria => Set<AsistenciaClasesAuditorium>();

    private static void ConfigureClassAttendanceMappings(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Curso>().Property(row => row.Coordinacion).HasMaxLength(10).IsUnicode(false);
        modelBuilder.Entity<Curso>().Property(row => row.Termino).HasColumnType("datetime");
        modelBuilder.Entity<Actividade>(entity =>
        {
            entity.ToTable("Actividades", "dbo");
            entity.HasKey(row => row.Id);
            entity.Property(row => row.Tipo).HasMaxLength(30).IsUnicode(false);
            entity.Property(row => row.Desde).HasColumnType("datetime");
            entity.Property(row => row.Hasta).HasColumnType("datetime");
            entity.Property(row => row.Periodo).HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.CodCatedra).HasColumnName("Cod_Catedra").HasMaxLength(30).IsUnicode(false);
            entity.Property(row => row.CodSeccion).HasColumnName("Cod_Seccion").HasMaxLength(2).IsUnicode(false);
        });
        modelBuilder.Entity<Sala>(entity =>
        {
            entity.ToTable("Salas", "dbo");
            entity.HasKey(row => row.CodSala);
            entity.Property(row => row.CodSala).HasColumnName("Cod_Sala").HasMaxLength(15).IsUnicode(false);
            entity.Property(row => row.Sector).HasMaxLength(50).IsUnicode(false);
        });
        modelBuilder.Entity<Sector>(entity =>
        {
            entity.ToTable("Sector", "dbo");
            entity.HasKey(row => row.IdSector);
            entity.Property(row => row.CodSector).HasMaxLength(50).IsUnicode(false);
            entity.Property(row => row.NombreSector).HasMaxLength(300).IsUnicode(false);
        });
        modelBuilder.Entity<UnidadesResponsablesCurso>(entity =>
        {
            entity.ToTable("UnidadesResponsablesCursos", "dbo");
            entity.HasKey(row => row.Coordinacion);
            entity.Property(row => row.Coordinacion).HasMaxLength(10).IsUnicode(false);
            entity.Property(row => row.Escuela).HasMaxLength(100).IsUnicode(false);
        });
        modelBuilder.Entity<AsistenciaClase>(entity =>
        {
            entity.ToTable("AsistenciaClases", "dbo");
            entity.HasKey(row => row.IdActividad);
            entity.Property(row => row.IdActividad).HasColumnName("Id_Actividad").ValueGeneratedNever();
            entity.Property(row => row.Observaciones).HasMaxLength(500).IsUnicode(false);
            entity.Property(row => row.Usuario).HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.Fecha).HasColumnType("datetime");
        });
        modelBuilder.Entity<AsistenciaClasesAuditorium>(entity =>
        {
            entity.ToTable("AsistenciaClases_Auditoria", "dbo", table => table.ExcludeFromMigrations());
            // Tracking identity for inserts in this batch. The legacy table has no primary key.
            entity.HasKey(row => new { row.IdActividad, row.Fecha });
            entity.Property(row => row.IdActividad).HasColumnName("Id_Actividad").ValueGeneratedNever();
            entity.Property(row => row.Fecha).HasColumnType("datetime").ValueGeneratedNever();
            entity.Property(row => row.Observaciones).HasMaxLength(500).IsUnicode(false);
            entity.Property(row => row.Usuario).HasMaxLength(20).IsUnicode(false);
        });
    }

    /// <summary>Starts a transaction on the connection also used by typed procedures.</summary>
    public virtual async Task<IDbContextTransaction> BeginTransactionAsync(
        IsolationLevel isolationLevel, CancellationToken cancellationToken = default)
    {
        var transaction = await Database.BeginTransactionAsync(isolationLevel, cancellationToken);
        try
        {
            if (Database.IsRelational())
                await Database.ExecuteSqlRawAsync("SET XACT_ABORT ON;", cancellationToken);
            return transaction;
        }
        catch
        {
            await transaction.DisposeAsync();
            throw;
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<DisciplinaDeportiva>(entity =>
        {
            entity.ToTable("DisciplinasDeportivas", "dbo");
            entity.HasKey(row => row.DisciplinaId);
            entity.Property(row => row.Nombre).HasMaxLength(100).IsUnicode(false);
        });
        ConfigureFunctions(modelBuilder);
        ConfigureClassAttendanceMappings(modelBuilder);
        modelBuilder.Entity<PostgradoAyudanteSigmaSinHistorial>(entity =>
        {
            entity.ToView("POSTGRADO_Ayudantes_Sigma_SinHistorial", "dbo");
            entity.HasKey(row => new { row.CodCatedra, row.CodSeccion, row.Periodo, row.CodPersona, row.Ccosto });
            entity.Property(row => row.CodPersona).HasColumnName("Cod_Persona");
            entity.Property(row => row.CodCatedra).HasColumnName("Cod_Catedra");
            entity.Property(row => row.NomCatedra).HasColumnName("Nom_Catedra");
            entity.Property(row => row.CodSeccion).HasColumnName("Cod_Seccion");
            entity.Property(row => row.AñoCatedra).HasColumnName("Año_Catedra");
            entity.Property(row => row.TipoAlumnoPostgrado).HasColumnName("Tipo_AlumnoPostgrado");
            entity.Property(row => row.ModalidadPostgrado).HasColumnName("ModalidadPostgrado");
            entity.Property(row => row.TipoPago).HasColumnName("tipoPago");
            entity.Property(row => row.Inicio).HasColumnType("date");
            entity.Property(row => row.Termino).HasColumnType("date");
        });
        modelBuilder.Entity<EncuestaSalidaGraduado>(entity =>
        {
            entity.ToTable("Encuesta_Salida_Graduados", "dbo");
            entity.HasKey(row => new { row.Folio, row.CodAlumno });
            entity.Property(row => row.Folio).HasColumnName("Folio").ValueGeneratedOnAdd();
            entity.Property(row => row.CodAlumno).HasColumnName("Cod_Alumno").HasMaxLength(20).IsUnicode(false)
                .UseCollation("Modern_Spanish_CI_AS");
        });
        modelBuilder.Entity<AudiPostgradoAlumnosGuia>(entity =>
        {
            entity.ToTable("Audi_PostgradoAlumnosGuia", "dbo");
            entity.HasKey(row => row.Id);
            entity.Property(row => row.Estado).HasMaxLength(5).IsUnicode(false);
            entity.Property(row => row.CodPersona).HasColumnName("Cod_Persona").HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.CodAlumnoAntiguo).HasColumnName("Cod_Alumno_Antiguo").HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.CodAlumnoNuevo).HasColumnName("Cod_Alumno_Nuevo").HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.CodSitAcademica).HasColumnName("Cod_SitAcademica").HasMaxLength(25).IsUnicode(false);
            entity.Property(row => row.Matricula).HasMaxLength(10).IsUnicode(false);
            entity.Property(row => row.FechaRegistro).HasColumnName("Fecha_Registro").HasColumnType("datetime");
            entity.Property(row => row.MensajeError).HasColumnName("Mensaje_Error").HasMaxLength(500).IsUnicode(false);
        });
        modelBuilder.Entity<AudiEstadoPostgradoAlumnosGuia>(entity =>
        {
            entity.ToTable("Audi_EstadoPostgradoAlumnosGuia", "dbo");
            entity.HasKey(row => row.Id);
            entity.HasIndex(row => row.Estado).IsUnique();
            entity.Property(row => row.Estado).HasMaxLength(5).IsUnicode(false);
            entity.Property(row => row.Descripcion).HasMaxLength(100).IsUnicode(false);
        });
        modelBuilder.Entity<Alumno>(entity =>
        {
            entity.ToTable("Alumnos", "dbo");
            entity.HasKey(row => new { row.Matricula, row.SemIngresoDecreto });
            entity.HasIndex(row => row.CodAlumno).IsUnique();
            entity.Property(row => row.Matricula).HasMaxLength(10).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.SemIngresoDecreto).HasColumnName("Sem_IngresoDecreto").HasMaxLength(5).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodAlumno).HasColumnName("Cod_Alumno").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodPersona).HasColumnName("Cod_Persona").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.TipoAlumno).HasColumnName("Tipo_Alumno").HasMaxLength(30).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Modalidad).HasMaxLength(30).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodSitAcademica).HasColumnName("Cod_SitAcademica").HasMaxLength(25).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Motivo).HasMaxLength(50).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
        });
        modelBuilder.Entity<CausalEliminacionRevision>(entity =>
        {
            entity.ToTable("CausalEliminacionRevision", "dbo");
            entity.HasKey(row => row.IdCausalEliminacionRevision);
            entity.Property(row => row.IdCausalEliminacionRevision).HasColumnName("IdCausalEliminacionRevision");
            entity.Property(row => row.CodAlumno).HasColumnName("Cod_Alumno").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Periodo).HasMaxLength(10).IsUnicode(false);
            entity.Property(row => row.UsuarioConfirma).HasMaxLength(50).IsUnicode(false);
            entity.Property(row => row.FechaConfirma).HasColumnType("datetime");
        });
        modelBuilder.Entity<ComitePermanenciaObservacion>(entity =>
        {
            // Tabla de solo lectura: el historial se graba con
            // spIns_ObservacionComitePermanenciaResolucion.
            entity.ToTable("ComitePermanenciaObservacion", "dbo");
            entity.HasKey(row => row.IdObservacion);
            entity.Property(row => row.IdObservacion).HasColumnName("IdObservacion");
            entity.Property(row => row.CodSolicitud).HasColumnName("Cod_Solicitud")
                .HasMaxLength(30).IsUnicode(false);
            entity.Property(row => row.CodAlumno).HasColumnName("Cod_Alumno")
                .HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.PeriodoCausal).HasColumnName("PeriodoCausal")
                .HasMaxLength(10).IsUnicode(false);
            entity.Property(row => row.Observacion).HasColumnName("Observacion")
                .HasMaxLength(1000).IsUnicode(false);
            entity.Property(row => row.UsuarioGraba).HasColumnName("UsuarioGraba")
                .HasMaxLength(50).IsUnicode(false);
            entity.Property(row => row.FechaGraba).HasColumnName("FechaGraba")
                .HasColumnType("datetime");
        });
        modelBuilder.Entity<ComitePermanenciaResolucion>(entity =>
        {
            // Tabla de solo lectura: la resolución se graba con
            // spIns_ComitePermanenciaResolucion.
            entity.ToTable("ComitePermanenciaResolucion", "dbo");
            entity.HasKey(row => row.IdResolucion);
            entity.Property(row => row.IdResolucion).HasColumnName("IdResolucion");
            entity.Property(row => row.CodSolicitud).HasColumnName("Cod_Solicitud")
                .HasMaxLength(30).IsUnicode(false);
            entity.Property(row => row.CodAlumno).HasColumnName("Cod_Alumno")
                .HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.PeriodoCausal).HasColumnName("PeriodoCausal")
                .HasMaxLength(10).IsUnicode(false);
            entity.Property(row => row.FechaComite).HasColumnName("FechaComite")
                .HasColumnType("datetime");
            entity.Property(row => row.Resolucion).HasColumnName("Resolucion")
                .HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.Autoridad).HasColumnName("Autoridad")
                .HasMaxLength(50).IsUnicode(false);
            entity.Property(row => row.UsuarioGraba).HasColumnName("UsuarioGraba")
                .HasMaxLength(50).IsUnicode(false);
            entity.Property(row => row.FechaGraba).HasColumnName("FechaGraba")
                .HasColumnType("datetime");
        });
        modelBuilder.Entity<EncuestaEgresado>(entity =>
        {
            entity.ToTable("Encuesta_Egresados", "dbo");
            entity.HasKey(row => new { row.CodAlumno, row.Periodo });
            entity.Property(row => row.CodAlumno).HasColumnName("Cod_Alumno").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Periodo).HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.P5A1).HasColumnName("P5_A1").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.P5B1).HasColumnName("P5_B1").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.P5C1).HasColumnName("P5_C1").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.P5A2).HasColumnName("P5_A2").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.P5B2).HasColumnName("P5_B2").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.P5C2).HasColumnName("P5_C2").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.P5A3).HasColumnName("P5_A3").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.P5B3).HasColumnName("P5_B3").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.P5C3).HasColumnName("P5_C3").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
        });
        modelBuilder.Entity<PublicationDetail>(entity =>
        {
            entity.ToTable("Publicacion_Detalle", "dbo");
            entity.HasKey(row => row.Id);
            entity.Property(row => row.Id).HasColumnName("Publicacion_ID").ValueGeneratedNever();
            entity.Property(row => row.SubmissionStatus).HasColumnName("Estado_Envio").HasMaxLength(20).IsUnicode(false);
        });
        modelBuilder.Entity<Persona>(entity =>
        {
            entity.ToTable("Personas", "dbo");
            entity.HasKey(row => row.CodPersona);
            entity.Property(row => row.CodPersona).HasColumnName("Cod_Persona").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Nombre1).HasMaxLength(100).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Nombre2).HasMaxLength(100).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Apellido1).HasMaxLength(100).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Apellido2).HasMaxLength(100).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Uname).HasMaxLength(50).IsUnicode(false);
            entity.Property(row => row.EMail).HasColumnName("E_Mail").HasMaxLength(255).IsUnicode(false);
            entity.Property(row => row.Sexo).HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.Genero).HasMaxLength(100).IsUnicode(false);
        });
        // Keys, column names, lengths and collations follow MappingDB/Models/SadContext.cs.
        modelBuilder.Entity<CursoProfesor>(entity =>
        {
            entity.ToTable("Cursos_Profesores", "dbo");
            entity.HasKey(row => new { row.Periodo, row.CodCatedra, row.CodSeccion, row.CodProfesor, row.Tipo });
            entity.Property(row => row.Periodo).HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodCatedra).HasColumnName("Cod_Catedra").HasMaxLength(30).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodSeccion).HasColumnName("Cod_Seccion").HasMaxLength(2).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodProfesor).HasColumnName("Cod_Profesor").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Tipo).HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
        });
        modelBuilder.Entity<Clase>(entity =>
        {
            entity.ToTable("Clases", "dbo");
            entity.HasKey(row => new { row.Periodo, row.CodCatedra, row.CodSeccion, row.CodDia, row.CodModulo });
            entity.Property(row => row.Periodo).HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodCatedra).HasColumnName("Cod_Catedra").HasMaxLength(30).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodSeccion).HasColumnName("Cod_Seccion").HasMaxLength(2).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodDia).HasColumnName("Cod_Dia").HasMaxLength(1).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodModulo).HasColumnName("Cod_Modulo").HasMaxLength(10).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Tipo).HasMaxLength(10).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
        });
        modelBuilder.Entity<Docente>(entity =>
        {
            entity.ToTable("Docentes", "dbo");
            entity.HasKey(row => row.CodPersona);
            entity.Property(row => row.CodPersona).HasColumnName("Cod_Persona").HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Jerarquia).HasMaxLength(50).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Departamento).HasMaxLength(100).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.DepartamentoVigente).HasMaxLength(100).IsUnicode(false);
        });
        modelBuilder.Entity<AreaCatedra>(entity =>
        {
            entity.ToTable("Areas_Catedras", "dbo");
            entity.HasKey(row => row.Area);
            entity.Property(row => row.Area).HasMaxLength(50).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Descripcion).HasMaxLength(255).IsUnicode(false);
        });
        modelBuilder.Entity<CurriculumFormacionAcademica>(entity =>
        {
            entity.ToTable("Curriculum_Formacion_Academica", "dbo");
            entity.HasKey(row => row.FormacionAcademicaId);
            entity.Property(row => row.FormacionAcademicaId).HasColumnName("Formacion_Academica_ID");
            entity.Property(row => row.CodPersona).HasColumnName("Cod_Persona").HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.CargoNombre).HasColumnName("Cargo_Nombre").HasMaxLength(255).IsUnicode(false);
            entity.Property(row => row.CargoTipoId).HasColumnName("Cargo_Tipo_ID");
            entity.Property(row => row.EstadoId).HasColumnName("Estado_ID");
        });
        modelBuilder.Entity<CurriculumFormacionAcademicaCargoTipo>(entity =>
        {
            entity.ToTable("Curriculum_Formacion_Academica_Cargo_Tipo", "dbo");
            entity.HasKey(row => row.CargoTipoId);
            entity.Property(row => row.CargoTipoId).HasColumnName("Cargo_Tipo_ID");
            entity.Property(row => row.Jerarquia).HasMaxLength(30).IsUnicode(false);
        });
        modelBuilder.Entity<CatedraPlanEstudio>(entity =>
        {
            entity.ToTable("Catedra", "SAD");
            entity.HasKey(row => row.IdCatedra);
            entity.Property(row => row.CodCatedra).HasColumnName("Cod_Catedra").HasMaxLength(30).IsUnicode(false);
            entity.Property(row => row.Nombre).HasColumnName("Catedra").HasMaxLength(300).IsUnicode(false);
        });
        modelBuilder.Entity<PlanEstudioCatedra>(entity =>
        {
            entity.ToTable("PlanEstudioCatedra", "SAD");
            entity.HasKey(row => row.IdPlanEstudioCatedra);
        });
        modelBuilder.Entity<Area>(entity =>
        {
            entity.ToTable("Area", "SAD");
            entity.HasKey(row => row.IdArea);
            entity.Property(row => row.Descripcion).HasMaxLength(255).IsUnicode(false);
        });
        modelBuilder.Entity<Catedra>(entity =>
        {
            entity.ToTable("Catedras", "dbo");
            entity.HasKey(row => row.CodCatedra);
            entity.Property(row => row.Area).HasMaxLength(50).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodCatedra)
                .HasColumnName("Cod_Catedra")
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.NomCatedra)
                .HasColumnName("Nom_Catedra")
                .HasMaxLength(300)
                .UseCollation("Compatibility_42_409_30003");
        });
        modelBuilder.Entity<Curso>(entity =>
        {
            entity.ToTable("Cursos", "dbo");
            entity.HasKey(row => new { row.Periodo, row.CodCatedra, row.CodSeccion });
            entity.Property(row => row.Pdcore).HasColumnName("PDCore");
            entity.Property(row => row.Periodo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodCatedra)
                .HasColumnName("Cod_Catedra")
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodSeccion)
                .HasColumnName("Cod_Seccion")
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.TipoAlumnoPostgrado)
                .HasColumnName("Tipo_AlumnoPostgrado")
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.ModalidadPostgrado)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.DecretoPostgrado)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
        });
        modelBuilder.Entity<PlanesFormacionCatedra>(entity =>
        {
            entity.ToTable("PlanesFormacion_Catedras", "dbo");
            entity.HasKey(row => new { row.Decreto, row.CodPlanFormacion, row.CodCatedra });
            entity.Property(row => row.Decreto)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodPlanFormacion)
                .HasColumnName("Cod_PlanFormacion")
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodCatedra)
                .HasColumnName("Cod_Catedra")
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.TipoCatedra)
                .HasColumnName("Tipo_Catedra")
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
        });
        modelBuilder.Entity<VacantesCurso>(entity =>
        {
            entity.ToTable("Vacantes_Cursos", "dbo");
            entity.HasKey(row => new { row.Periodo, row.CodCatedra, row.CodSeccion, row.TipoAlumno });
            entity.Property(row => row.Periodo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodCatedra)
                .HasColumnName("Cod_Catedra")
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodSeccion)
                .HasColumnName("Cod_Seccion")
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.TipoAlumno)
                .HasColumnName("Tipo_Alumno")
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.VacOfrecidas)
                .HasColumnName("Vac_Ofrecidas");
        });
        modelBuilder.Entity<AlumnosCatedra>(entity =>
        {
            entity.ToTable("Alumnos_Catedras", "dbo", table => table.HasTrigger("Audit_AlumnosCatedras"));
            entity.HasKey(row => new { row.CodAlumno, row.Periodo, row.CodCatedra, row.CodSeccion });
            entity.Property(row => row.CodAlumno)
                .HasColumnName("Cod_Alumno")
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Periodo)
                .HasMaxLength(5)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodCatedra)
                .HasColumnName("Cod_Catedra")
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodSeccion)
                .HasColumnName("Cod_Seccion")
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Categoria)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.SitCatedra).HasColumnName("Sit_Catedra")
                .HasMaxLength(15).IsUnicode(false);
            entity.Property(row => row.EstadoCatedra).HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.Ud).HasColumnName("Ud");
            entity.Property(row => row.Nota).HasColumnType("numeric(2,1)");
        });
        modelBuilder.Entity<ReprobadasReconocida>(entity =>
        {
            entity.ToTable("ReprobadasReconocidas", "dbo");
            entity.HasKey(row => row.CodAlumno);
            entity.Property(row => row.CodAlumno).HasColumnName("Cod_Alumno")
                .HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.UdReprobadas).HasColumnName("Ud_Reprobadas");
            entity.Property(row => row.CreditosReprobados).HasColumnName("Creditos_Reprobados");
        });
        modelBuilder.Entity<CeremoniaTitulacionAlumno>(entity =>
        {
            entity.ToTable("CeremoniasTitulacionAlumnos", "dbo");
            entity.HasKey(row => new { row.Periodo, row.CodAlumno });
            entity.Property(row => row.Periodo).HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.CodAlumno).HasColumnName("Cod_Alumno")
                .HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.Estado).HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.Notas).HasMaxLength(6).IsUnicode(false);
            entity.Property(row => row.UsuarioFuncionario).HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.FechaActualizacionFuncionario).HasColumnType("datetime");
        });
        modelBuilder.Entity<MovimientosInscripcion>(entity =>
        {
            entity.ToTable("Movimientos_Inscripcion", "dbo");
            entity.HasKey(row => row.Identificacion);
            entity.Property(row => row.CodAlumno)
                .HasColumnName("Cod_Alumno")
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Periodo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodCatedra)
                .HasColumnName("Cod_Catedra")
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.CodSeccion)
                .HasColumnName("Cod_Seccion")
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.TipoMovimiento)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.Estado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Compatibility_42_409_30003");
        });
        modelBuilder.Entity<PagoDerechoBasicoAnualMonto>(entity =>
        {
            entity.ToTable("PagoDerechoBasicoAnual_Montos", "dbo");
            entity.HasKey(row => row.Año);
            entity.Property(row => row.Año).HasMaxLength(20).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
        });
        modelBuilder.Entity<EvaluacionIssPostgradoCategoria>(entity =>
        {
            entity.ToTable("Evaluacion_ISS_PostgradoCategorias", "dbo");
            entity.HasKey(row => row.IdCategoria);
            entity.Property(row => row.IdCategoria).HasColumnName("Id_Categoria");
            entity.Property(row => row.Descripcion).HasMaxLength(50).IsUnicode(false)
                .UseCollation("Modern_Spanish_CI_AS");
            entity.Property(row => row.IdEvaluacion).HasColumnName("Id_Evaluacion");
        });
        modelBuilder.Entity<NotificacionCausalEliminacionPostgrado>(entity =>
        {
            entity.ToTable("NotificacionCausalEliminacionPostgrado", "SAD");
            entity.HasKey(row => row.IdNotificacionCausalEliminacionPostgrado);
            entity.HasIndex(row => row.IdPublico).IsUnique();
            entity.Property(row => row.CodigoAlumno).HasMaxLength(250).IsUnicode(false);
            entity.Property(row => row.Notificacion).HasMaxLength(5000).IsUnicode(false);
            entity.Property(row => row.CasillaCordinadora).HasMaxLength(250).IsUnicode(false);
        });
        modelBuilder.Entity<CausalEliminacionPostgrado>(entity =>
        {
            entity.ToTable("CausalEliminacionPostgrado", "SAD");
            entity.HasKey(row => row.IdCausalEliminacionPostgrado);
            entity.HasIndex(row => row.IdPublico).IsUnique();
        });
        modelBuilder.Entity<PeriodoAcademico>(entity =>
        {
            entity.ToTable("Periodos_Academicos", "dbo");
            entity.HasKey(row => row.Periodo);
            entity.Property(row => row.Periodo).HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.Tipo).HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.Escuela).HasMaxLength(100).IsUnicode(false).UseCollation("Compatibility_42_409_30003");
            entity.Property(row => row.InicioPeriodo).HasColumnType("datetime");
            entity.Property(row => row.FinPeriodo).HasColumnType("datetime");
        });
        modelBuilder.Entity<Solicitud89>(entity =>
        {
            entity.ToTable("Solicitudes89", "dbo");
            entity.HasKey(row => row.CodSolicitud);
            entity.Property(row => row.CodSolicitud).HasColumnName("Cod_Solicitud").HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.CodAlumno).HasColumnName("Cod_Alumno").HasMaxLength(20).IsUnicode(false);
            entity.Property(row => row.TipoSolicitud).HasColumnName("Tipo_Solicitud").HasMaxLength(5).IsUnicode(false);
            entity.Property(row => row.EstadoSolicitud).HasColumnName("Estado_Solicitud").HasMaxLength(10).IsUnicode(false);
            entity.Property(row => row.PeriodoSolicitud).HasColumnName("Periodo_Solicitud").HasMaxLength(5).IsUnicode(false);
            entity.Property(row => row.FechaSolicitud).HasColumnName("Fecha_Solicitud").HasColumnType("datetime");
            entity.Property(row => row.EstadoImpresion).HasColumnName("Estado_Impresion").HasMaxLength(21).IsUnicode(false);
            entity.Property(row => row.TramitacionAutomatizada).HasColumnName("Tramitacion_Automatizada").HasMaxLength(12).IsUnicode(false);
            entity.Property(row => row.TramitacionAdministrativa).HasColumnName("Tramitacion_Administrativa").HasMaxLength(12).IsUnicode(false);
            entity.Property(row => row.TipoAlumno).HasMaxLength(50).IsUnicode(false);
            entity.Property(row => row.ComentarioValidacion).IsUnicode(false);
        });
        modelBuilder.Entity<TipoCausalEliminacionPostgrado>(entity =>
        {
            entity.ToTable("TipoCausalEliminacionPostgrado", "SAD");
            entity.HasKey(row => row.IdTipoCausalEliminacionPostgrado);
            entity.HasIndex(row => row.IdPublico).IsUnique();
            entity.Property(row => row.Descripcion).HasMaxLength(250).IsUnicode(false);
        });
    }
}
