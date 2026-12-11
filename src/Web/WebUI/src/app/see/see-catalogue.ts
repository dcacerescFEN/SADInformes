import { SEE_UNDERGRADUATE_PROFESSORS_REPORT } from '../nexocomunicacion/nexocomunicacion-catalogue';
import { PostgraduateReport } from '../postgraduate/postgraduate-catalogue';

export const RECORD_REQUEST_BASE_REPORT: PostgraduateReport = {
  slug: 'record-request-base',
  title: 'Listado Base de Solicitud de Actas',
  description: 'Cátedras, fechas de examen y calificaciones pendientes por período de pregrado.',
  legacyPath: 'Informes/SEE/BaseActas.aspx',
  available: true,
  permission: 'REPORT_VIEW_SEE',
  additionalPermissions: ['REPORT_ACCESS_REPORT_MODULE'],
};

export const PENDING_RECORDS_REPORT: PostgraduateReport = {
  slug: 'pending-records',
  title: 'Detalle Cantidad de Actas Pendientes',
  description: 'Cantidad de calificaciones pendientes y no pendientes por cátedra y sección.',
  legacyPath: 'Informes/SEE/ActasPendientes.aspx',
  available: true,
  permission: 'REPORT_VIEW_SEE',
  additionalPermissions: ['REPORT_ACCESS_REPORT_MODULE'],
};

export const SEE_PART_TIME_PROFESSORS_REPORT: PostgraduateReport = {
  slug: 'see-part-time-professors',
  routePath: '/see/part-time-professors',
  title: 'Profesores Part Time',
  description: 'Profesores Part Time y datos de contacto por período de pregrado.',
  legacyPath: 'Informes/SEE/ProfesoresPartTime.aspx',
  available: true,
  permission: 'REPORT_VIEW_SEE',
  additionalPermissions: ['REPORT_ACCESS_REPORT_MODULE'],
};

export const SEE_REPORTS: readonly PostgraduateReport[] = [
  RECORD_REQUEST_BASE_REPORT, PENDING_RECORDS_REPORT, SEE_PART_TIME_PROFESSORS_REPORT, SEE_UNDERGRADUATE_PROFESSORS_REPORT,
];
