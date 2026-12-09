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

export const SEE_REPORTS: readonly PostgraduateReport[] = [RECORD_REQUEST_BASE_REPORT, SEE_UNDERGRADUATE_PROFESSORS_REPORT];
