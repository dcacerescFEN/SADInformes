import { PostgraduateReport } from '../postgraduate/postgraduate-catalogue';

export const CEREMONY_REPORTS: readonly PostgraduateReport[] = [
  {
    slug: 'registration-status',
    title: 'Estado de Inscripción a la Ceremonia',
    description: 'Consulta de alumnos inscritos en la ceremonia de titulación por período, estado y carrera.',
    legacyPath: 'Informes/Ceremonia/InscripcionCeremoniaTitulo.aspx',
    available: true,
    permission: 'REPORT_VIEW_CEREMONY',
  },
  {
    slug: 'registration-summary',
    title: 'Resumen de Inscripción a la Ceremonia',
    description: 'Cantidad de alumnos por carrera, mención y estado en la ceremonia.',
    legacyPath: 'Informes/Ceremonia/InscripcionCeremoniaEstadisticas.aspx',
    available: true,
    permission: 'REPORT_VIEW_CEREMONY',
  },
  {
    slug: 'part-time-professors',
    title: 'Profesores Part-Time',
    description: 'Listado de profesores part-time registrados en el SAD.',
    legacyPath: 'Informes/Ceremonia/ProfesoresPartTime.aspx',
    available: true,
    permission: 'REPORT_VIEW_CEREMONY',
  },
  {
    slug: 'license-files',
    title: 'Flujo Expedientes de Licenciatura',
    description: 'Alumnos detectados, con expediente en proceso o con licenciatura resuelta.',
    legacyPath: 'Informes/Ceremonia/FlujosLicenciatura.aspx',
    available: true,
    permission: 'REPORT_VIEW_CEREMONY',
  },
  {
    slug: 'title-files',
    title: 'Flujo Expedientes de Título',
    description: 'Alumnos detectados, con expediente en proceso o titulados.',
    legacyPath: 'Informes/Ceremonia/FlujosTitulo.aspx',
    available: true,
    permission: 'REPORT_VIEW_CEREMONY',
  },
];
