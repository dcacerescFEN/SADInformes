using Domain.Common;
using Domain.Entities.Sad.Sp;

namespace Application.Common.Interfaces;

/// <summary>Procedimientos del SAD consumidos por los informes, al estilo de SADAlumnos.</summary>
public partial interface ISadContextProcedures
{
    Task<List<SpRecProfesoresPartTimeResult>> SpRec_ProfeSores_PartTimeAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecFacturacionArancelVeranoResult>> SpRec_FacturacionArancelVeranoAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecInformeAlumnosDeportistasResult>> SpRec_InformeAlumnosDeportistasAsync(
        string? periodo, int? disciplinaId, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = null);

    Task<List<SpRecInformeAlumnosDeportistasAcademicoResult>> SpRec_InformeAlumnosDeportistasAcademicoAsync(
        string? periodo, int? disciplinaId, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = null);

    Task<List<SpRecSeeRecordRequestPeriodResult>> SpRec_SAD_Periodos_Academicos_Listado_Solicitud_ActasAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecSeePendingRecordsResult>> SpRec_Informe_SEE_ListadoBaseActasPendientesAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecSeeRecordRequestBaseResult>> SpRec_Informe_SEE_ListadoBaseActasAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecUndergraduateProfessorsResult>?> SpRec_Informe_NexoComunicacion_ProfesoresPregradoAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecOrganismosResult>> SpRec_SeleccionesDeportivasAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecOrganismoPeriodosResult>> SpRec_SeleccionesDeportivasPeriodosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecSeleccionadosDeportivosResult>> SpRec_SeleccionadosDeportivosAsync(
        string? periodo, string? seleccion,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecTipoCargaAuditoriaResult>?> SpRec_TipoCargaAuditoriaAsync(
        string? catedra, string? profesor, string? username,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecOrganismosResult>> SpRec_OrganismosAsync(
        string? tipo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecOrganismoPeriodosResult>> SpRec_OrganismoPeriodosAsync(
        string? organismo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecOrganismosParticipantesResult>> SpRec_OrganismosParticipantesAsync(
        string? periodo, string? organismo, string? tipo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAuthorPublicationsResult>?> SpRec_AcreditacionResumenPublicacionesXAutorAsync(
        string? desde, string? hasta, string? area,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecPublicationMasterResult>?> SpRec_PublicacionesAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAccreditationYearResult>?> SpRec_AcreditacionAñosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecDepartmentFacultyProductionResult>?> SpRec_AcreditacionResumenXDepartamentoAsync(
        string? desde, string? hasta, string? departamento,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecDepartmentPublicationsResult>?> SpRec_PublicacionesxDepartamentoXPicAsync(
        string? desde, string? hasta, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecGraduateSurveyPeriodResult>?> SpRec_EncuestaEgresadosProfesoresPeriodosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecGraduateSurveyTeachersSampleResult>?> SpRec_EncuestaEgresadosProfesoresMuestraAsync(
        string? tipoAlumno, string? desde, string? hasta,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecGraduateSurveyPeriodResult>?> SpRec_EncuestaEgresados_PeriodosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecGraduateSurveySampleResult>?> SpRec_EncuestaEgresados_EstadisticasAsync(
        string? periodo, string? tipoAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecGraduateSurveyRatingResult>?> ReadGraduateSurveyRatingsAsync(
        GraduateSurveyRating rating, string? periodo, string? tipoAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecGraduateSurveyRankingResult>?> ReadGraduateSurveyRankingAsync(
        GraduateSurveyRanking ranking, string? periodo, string? tipoAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecGraduateSurveyDissatisfactionResult>?> SpRec_EncuestaEgresadosEstadisticasPregunta4Async(
        string? periodo, string? tipoAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecGraduateSurveyStudyPlanResult>?> ReadGraduateSurveyStudyPlanAsync(
        bool remove, string? periodo, string? tipoAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecGraduateSurveyCommunicationResult>?> SpRec_EncuestaEgresadosEstadisticasPregunta13Async(
        string? periodo, string? tipoAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecGraduateSurveyCommentResult>?> SpRec_EncuestaEgresadosEstadisticasPregunta18Async(
        string? periodo, string? tipoAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecSituacionesAcademicasXTipoAlumnoResult>?> SpRec_SituacionesAcademicasXTipoAlumnoAsync(
        string? tipoAlumno, string? incluirTodos,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosTodoResult>?> SpRec_AlumnosTodoAsync(
        string? tipoAlumno, string? situacion, string? motivo, string? mencion,
        string? periodoIngreso, string? periodoCursado, string? periodoEgreso, string? decreto,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEjecutivosResult>?> SpRec_EjecutivosAsync(
        int? modo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosConNotasPendientesResult>?> SpRec_AlumnosConNotasPendientesAsync(
        string? periodo, string? ejecutivo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecRegistroTesisPostgradoResult>?> SpRec_RegistroTesisPostgradoAsync(
        string? tipo_Alumno, string? modalidad, string? ingreso,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosDatosPersonalesPostgradoResult>?> SpRec_AlumnosDatosPersonalesPostgradoAsync(
        string? tipo_Alumno, string? modalidad, string? ingreso,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEvaPostgradoCursosDocentesResult>?> SpRec_EvaPostgradoCursosDocentesAsync(
        string? año, string? tipo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEvaPostgradoCursosDocentesFullTimeResult>?> SpRec_EvaPostgradoCursosDocentesFullTimeAsync(
        string? año, string? tipo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEstadisticaEncuestaEntradaResult>?> SpRec_EstadisticaEncuestaEntradaAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecInformePostgradoProfesoresGCIResult>?> SpRec_InformePostgradoProfesoresGCIAsync(
        string? anioDefensa, string? tipoAlumno, string? modalidad, string? anioIngreso,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecInformePostgradoProfesoresGCI2Result>?> SpRec_InformePostgradoProfesoresGCI2Async(
        string? anioDefensa, string? tipoAlumno, string? modalidad, string? anioIngreso,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecTipoAlumnosPostgradoResult>?> SpRecTipoAlumnosPostgradoAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecModalidadesPostgradoResult>?> SpRecModalidadesPostgradoAsync(
        string? tipoAlumno, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecCatedrasAreasXPagosProfesoresResult>?> SpRec_CatedrasAreasXPagosProfesoresAsync(
        string? año, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecCatedrasAreasReportePostgradoResult>?> SpRec_CatedrasAreas_ReportePostgradoAsync(
        string? año1, string? año2,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecProfesoresVigenciasResult>?> SpRec_ProfesoresVigenciasAsync(
        string? año, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosMatriculadosPostgradoResult>?> SpRec_AlumnosMatriculadosPostgradoAsync(
        string? modalidad, string? anio,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosCuadroDeHonorPosgradoResult>?> SpRec_AlumnosCuadroDeHonorPosgradoAsync(
        string? tipo_Alumno, string? modalidad, string? añoIngreso, string? año,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosCuadroDeHonorResult>?> SpRec_AlumnosCuadroDeHonorAsync(
        string? carrera, string? añoIngreso, string? año,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEncuestaGraduadosTiposAlumnoResult>?> spRec_EncuestaGraduados_TiposAlumnoAsync(
        string? incluirTodos, string? usuario, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEncuestaGraduadosAlumnosResult>?> spRec_EncuestaGraduados_AlumnosAsync(
        string? tipo_Alumno, string? modalidad, string? año, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<int> spCre_EncuestaGraduados_Ins_AlumnoAsync(
        string? cod_Alumno, string? periodo, string? fecha_Egreso, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ17Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEncuestaGraduadosProfesoresResult>?> spRec_EncuestaGraduadosEstadisticasProfesoresIAsync(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEncuestaGraduadosProfesoresResult>?> spRec_EncuestaGraduadosEstadisticasProfesoresIIAsync(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEncuestaGraduadosProfesoresResult>?> spRec_EncuestaGraduadosEstadisticasProfesoresIIIAsync(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEncuestaGraduadosInsatisfaccionResult>?> spRec_EncuestaGraduadosEstadisticasInsatisfaccionAsync(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEncuestaGraduadosDetalleProfResult>?> spRec_EncuestaGraduadosEstadisticasDetalleProfAsync(string? periodo, string? tipo_Alumno, string? modalidad, string? profesor, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEncuestaGraduadosQ8Result>?> spRec_EncuestaGraduadosEstadisticasQ8Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEncuestaGraduadosQ11Result>?> spRec_EncuestaGraduadosEstadisticasQ11Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ1Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ2Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ3Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ4Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ5Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ6Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ7Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEncuestaGraduadosPeriodosResult>?> spRec_EncuestaGraduados_PeriodosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEncuestaGraduadosEstadisticasResult>?> spRec_EncuestaGraduados_EstadisticasAsync(
        string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEncuestaGraduadosModalidadesResult>?> spRec_EncuestaGraduados_ModalidadesAsync(
        string? tipo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosXPeriodoXTipoAlumnoXModalidadResult>?> SpRec_AlumnosXPeriodoXTipo_AlumnoXModalidadAsync(
        string? periodo, string? tipo_Alumno, string? modalidad,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEncuestaDocenteXCursoResult>?> SpRec_Encuesta_DocenteXCursoAsync(
        string? periodo, string? tipo_Alumno, string? modalidad,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecPeriodosAcademicosProgramacionResult>?> SpRec_PeriodosAcademicosProgramacionAsync(
        string? limite, int? modo, string? conTodos, string? tipo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAreasCatedrasResult>?> SpRec_AreasCatedrasAsync(
        int? conTodo, int? enIngles,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecProgramacionDocenteResumidaResult>?> SpRec_ProgramacionDocenteResumidaAsync(
        string? periodo, string? coordinacion, string? area,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecProgramacionDocenteXDecretoResult>?> SpRec_ProgramacionDocenteXDecretoAsync(
        string? periodo, string? decreto, string? tipoPeriodo, string? escuela,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecCruceCursosResult>?> SpRec_CruceCursosAsync(
        string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecCursosSistemaAsignacionSalasResult>?> SpRec_CursosSistemaAsignacionSalasAsync(
        string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecPersonasSinFotosResult>?> SpRec_SAD_SAD_PersonasSinFotosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecReduccionCargasResult>?> SpRec_ReduccionCargasAsync(
        string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosConSolicitudesPermanenciaNoResueltasResult>?> SpRec_AlumnosConSolicitudesPermanenciaNoResueltasAsync(
        string? tipoAlumno, string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnoSolicitudesResult>?> SpRec_AlumnoSolicitudesAsync(
        string? codAlumno, string? filtro,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnoReprobadasCoreResult>?> SpRec_AlumnoReprobadasCoreAsync(
        string? codAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosEgresadosMasTresAnosResult>?> SpRec_AlumnosEgresadosMasTresAnosAsync(
        string? periodoActual,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecExpedientesNoAbiertosResult>?> SpRec_ExpedientesNoAbiertosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecExpedientesAbiertosXPeriodoResult>?> SpRec_ExpedientesAbiertosXPeriodoAsync(
        string? desde, string? hasta,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecRankingEgresoXGrupoResult>?> SpRec_RankingEgresoXGrupoAsync(
        string? grupo, string? periodo, string? rankingPorPeriodo, string? ordenarPor, string? orden,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecPeriodosCausalesComiteResult>?> SpRec_PeriodosCausalesComiteAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnoIndicadoresTabularResult>?> SpRec_AlumnoIndicadoresTabularAsync(
        string? codAlumno, OutputParameter<int>? returnValue = null,
        CancellationToken? cancellationToken = default);

    Task<int> SpMod_CeremoniaTitulacionAlumnoAsync(string? cod_Alumno, string? periodo, string? estado, string? profesor1, string? txtOtroProfesor, string? txtNombreInvitado1, string? txtApellidoInvitado1, string? txtCorreoInvitado1, string? txtVinculoInvitado1, string? txtNombreInvitado2, string? txtApellidoInvitado2, string? txtCorreoInvitado2, string? txtVinculoInvitado2, string? txtNombreInvitado3, string? txtApellidoInvitado3, string? txtCorreoInvitado3, string? txtVinculoInvitado3, string? txtDireccion, string? txtComuna, string? txtCodPostal, string? periodoFuturo, string? pC, string? navegador, string? usuario, string? cod_Profesor1, string? cod_Profesor2, string? profesor2, int? txtNroTelefono, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecCeremoniaTitulacionAlumnosDisponiblesResult>?> SpRec_CeremoniaTitulacionAlumnosDisponiblesAsync(string? periodoPromocion, string? periodoCeremonia, string? tipo_Alumno, string? mencion, string? textoBusqueda, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecCeremoniaTitulacionEstadisticasResult>?> SpRec_CeremoniaTitulacionEstadisticasAsync(string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEstadosTituloResult>?> SpRec_EstadosTituloAsync(string? tipoCarrera, int? expediente, string? mencion, string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEstadosLicenciaturaResult>?> SpRec_EstadosLicenciaturaAsync(string? tipoCarrera, int? expediente, string? mencion, string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecDocentesPartTimeResult>?> SpRec_Docentes_PartTimeAsync(OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecCeremoniaTitulacionEstadoAlumnosResult>?> SpRec_CeremoniaTitulacionEstadoAlumnosAsync(
        string? periodo, string? tipo_Alumno, string? mencion,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
    Task<List<SpRecEvaluacionComitePermanenciaResult>?> SpRec_EvaluacionComitePermanenciaAsync(
        string? periodo, string? anioIngreso, string? carrera,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAnnosIngresoCausalEliminacionComiteResult>?> SpRec_AnnosIngresoCausalEliminacionComiteAsync(
        string? periodo, string? carrera,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<int> SpIns_ComitePermanenciaResolucionAsync(
        string? codSolicitud, string? codAlumno, string? periodoCausal, DateTime fechaComite,
        string? resolucion, string? autoridad, string? usuario,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<int> SpIns_ObservacionComitePermanenciaResolucionAsync(
        string? codSolicitud, string? codAlumno, string? periodoCausal, string? observacion,
        string? usuario,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAuditoriaCausalEliminacionResult>?> SpRec_AuditoriaCausalEliminacionAsync(
        string? periodo, string? carrera, string? estadoAuditoria,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosCausalEliminacionResult>?> SpRec_AlumnosCausalEliminacionAsync(
        string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<int> SpPro_ConfirmarCausalEliminacionAsync(
        string? codAlumno, string? periodo,
        bool primerSemestre, bool semestreNormal, bool nuevasSemestre, bool semestreVerano,
        bool reprobo2, bool reprobo3, bool reprobo4, bool mas100, bool ausencia, bool mas8,
        string? usuario, string? pc, string? proceso, string? sitAcademica,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<int> SpMod_Solicitud_ImpresaAsync(
        string? codSolicitud,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecSolicitudesXEstadoResult>?> SpRec_SolicitudesXEstadoAsync(
        string? carrera, string? estado, string? tipoSolicitud,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecSolicitudesXEstadoTipoResult>?> SpRec_SolicitudesXEstado_TipoAsync(
        string? carrera, string? estado, string? tipoSolicitud,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecSolicitudesProcesadasAutomaticamenteSadResult>?> SpRec_SolicitudesProcesadasAutomaticamenteSadAsync(
        string? carrera, string? periodo, string? tipoSol, string? tramitacionAutomatizada,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecPeriodosAcademicosResult>?> SpRec_PeriodosAcademicosAsync(
        string? limite, int? modo, string? conTodos, string? tipo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecPeriodoDisponibilidadResult>?> SpRec_PeriodoDisponibilidadAsync(
        string? uname,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecFEProgramacionDocenteResult>?> SpRec_FE_ProgramacionDocenteAsync(
        string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecFEDisponibilidadObservacionesResult>?> SpRec_FE_DisponibilidadObservacionesAsync(
        string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecPeriodoDisponibilidadDatosXPeriodoResult>?> SpRec_PeriodoDisponibilidad_DatosXPeriodoAsync(
        string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<int> SpMOD_FE_TipoModuloCatedrasAsync(
        string? codCatedra, string? codSeccion, int? tipoModulo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<int> SpMOD_FE_ModulosCascadaFinalAsync(
        int? id, string? moduloCascada,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<int> SpINS_FE_ModulosCascadaFinalAsync(
        string? periodo, string? codPersona, int? idModulo, string? moduloCascada,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<int> SpELI_DisponibilidadesAsync(
        string? codPersona, string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<int> SpMod_PeriodoDisponibilidad_DatosXPeriodoAsync(
        string? periodo, string? fechaInicio, string? fechaTermino, string? horaIncio,
        string? horaTermino, string? textoFechaCorreoDisponibilidad, bool? periodoProceso,
        string? textoFechaRezadadoCorreoDisponibilidad,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<int> SpMOD_FE_BienvenidaAsync(
        string? periodo, string? codProfesor,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecTiposAlumnoResult>?> SpRec_TiposAlumnoAsync(
        string? incluirTodos, string? usuario,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecTiposAlumnosModalidadesResult>?> SpRec_TiposAlumnosModalidadesAsync(
        string? tipo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEnrollmentCandidatesResult>?> SpRec_Alumnos_insc_masiva_catedra_dispAsync(string? tipo_Alumno, string? modalidad, string? añoIngreso, string? cod_Catedra, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEnrollmentYearsResult>?> SpRec_AnosAsync(string? incluirTodos, string? tipoAlumno, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEnrollmentCoursesResult>?> SpRec_CursosxPeriodoAsync(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEnrollmentPeriodsResult>?> SpRec_PeriodosAcademicosFiltradosAsync(string? propiedad, string? filtro, string? orden, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<int> SpCre_MovInscAdministrativo_PostgradoAsync(string? cod_Alumno, string? periodo, string? cod_Catedra, string? cod_Seccion, string? accion, string? pc, string? extracurricular, string? mencionCurso, string? tipo_Catedra, int? eliminaAcademico, int? autorizadoPorAlumno, string? nota, string? situacion, string? observacionesNota, int? registroEspecial, string? usuario, string? calificadorElectivo, string? tipoCatedraSeleccionable, string? sistemaProcesa, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosSinEvaluacionDocenteResult>?> SpRec_Alumnos_Sin_Evaluacion_DocenteAsync(
        string? periodo, string? tipo_Alumno, string? modalidad,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecPeriodosAcademicosXTipoResult>?> SpRec_PeriodosAcademicosXTipoAsync(string? tipo, string? escuela, string? limite, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecProgramacionDocenteXProgramaModalidadResult>?> SpRec_ProgramacionDocenteXProgramaModalidadAsync(string? periodo, string? tipoPeriodo, string? tipo_Alumno, string? modalidad, string? promocion, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecPromocionesPostgradoTodosResult>?> SpRec_PromocionesPostgradoTodosAsync(OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecTiposAlumnoXEscuelaResult>?> SpRec_TiposAlumnoXEscuelaAsync(string? escuela, string? incluirTodos, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecDocentesDepartamentosResult>?> SpRec_DocentesDepartamentosAsync(string? incluirTodos, string? usuario, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEvaPostgradoCursosDocentes2Result>?> SpRec_EvaPostgradoCursosDocentes2Async(string? año, string? departamento, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEncuestaIssCatedraSeccionResult>?> SpRec_EncuestaISSCatedraSeccionAsync(string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEncuestaIssEstadisticasMuestraResult>?> SpRec_EncuestaISSEstadisticasMuestraAsync(string? periodo, string? catedraSeccion, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEncuestaIssCategoriasResult>?> SpRec_EncuestaISSCategoriasAsync(string? periodo, string? catedraSeccion, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEvaluacionIssEstadisticasResult>?> SpRec_EvaluacionISSEstadisticasAsync(string? periodo, string? catedra, string? seccion, int? categoria, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEvaluacionIssObservacionesResult>?> SpRec_EvaluacionISSObservacionesAsync(string? periodo, string? catedra, string? seccion, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecEstadisticaEncuestaAlumniResult>?> SpRec_EstadisticaEncuestaAlumniAsync(OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAfePorPeriodoTipoAlumnoResult>?> SpRec_AfePorPeriodoTipoAlumnoAsync(string? periodo, string? tipo, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecObtenerTareasAfeReporteResult>?> SpRec_ObtenerTareasAFEReporteAsync(string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpListAlumnosCumpleLicenciaturaResult>?> SpList_AlumnosCumpleLicenciaturaAsync(OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosXPagoDerechoBasicoResult>?> SpRec_AlumnosXPago_Derecho_BasicoAsync(string? tipo_Alumno, string? modalidad, string? añoIngreso, string? año, string? pago, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<int> SpCre_AlumnosXPago_Derecho_BasicoAsync(string? cod_Alumno, string? año, bool? pago, string? usuario, CancellationToken? cancellationToken = default);

    Task<List<SpRecReporteActividadesCursosPostgradoResult>?> SpRec_ReporteActividadesCursosPostgradoAsync(int? anno, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecElectivosDeMencionSinPlanComunResult>?> SpRec_ElectivosDeMencionSinPlanComunAsync(OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosSinPrioridadResult>?> SpRec_AlumnosSinPrioridadAsync(OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecPeriodosActivosTomaRamosResult>?> SpRec_PeriodosActivosTomaRamosAsync(OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecProcesosPeriodosResult>?> SpRec_ProcesosPeriodosAsync(string? tipoProceso, string? periodo, int? idProcesoPeriodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecResPostulaAgregaXCursoResult>?> SpRec_ResPostulaAgregaXCursoAsync(string? periodo, string? origen, DateTime? desde, DateTime? hasta, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecResPermutaXAlumnoResult>?> SpRec_ResPermutaXAlumnoAsync(string? periodo, DateTime? desde, DateTime? hasta, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecResPermutaXCursoVacantesResult>?> SpRec_ResPermutaXCursoVacantesAsync(string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosCompletaronLibresResult>?> SpRec_AlumnosCompletaronLibresAsync(string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosCompletaronElectivosResult>?> SpRec_AlumnosCompletaronElectivosAsync(string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAlumnosCambioMencionAutomaticoResult>?> SpRec_AlumnosCambioMencionAutomaticoAsync(string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecInscritasYaAprobadasResult>?> SpRec_InscritasYaAprobadasAsync(string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecInscritasSinRequisitosResult>?> SpRec_InscritasSinRequisitosAsync(string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecObligatoriasReprobadasNoInscritasSinSolicitudResult>?> SpRec_ObligatoriasReprobadasNoInscritasSinSolicitudAsync(string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecSalasResult>?> SpRec_SalasAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecUsoDeSalasResult>?> SpRec_UsodeSalasAsync(
        string? desde, string? hasta, string? sala, string? escuela,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecAsistenciaProfesorResult>?> SpRec_AsistenciaProfesorAsync(
        string? desde, string? hasta, string? profesor, string? escuela,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecDocentesResult>?> SpRec_DocentesAsync(
        bool? conSeleccionar, string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecPeriodosAcademicosIntegralResult>?> SpRec_PeriodosAcademicosIntegralAsync(
        string? limite, string? tipo, string? periodoExtraordinario, int? incluirTodosLosPeriodos, string? conTodos,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecDocentesCargasResult>?> SpRec_Docentes_CargasAsync(
        string? desde, string? hasta, string? departamento, int? horas,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);

    Task<List<SpRecDocentesDepartamentosSinDecanatoResult>?> SpRec_DocentesDepartamentosSinDecanatoAsync(
        string? incluirTodos, string? usuario,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default);
}
