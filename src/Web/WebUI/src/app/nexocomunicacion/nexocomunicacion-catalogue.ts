import { PostgraduateReport } from '../postgraduate/postgraduate-catalogue';

export const UNDERGRADUATE_PROFESSORS_REPORT: PostgraduateReport = {
  slug: 'undergraduate-professors',
  title: 'Profesores de Pregrado',
  description: 'Profesores, datos de contacto y cátedras por período de pregrado.',
  legacyPath: 'Informes/NexoComunicacion/ProfesoresPregrado.aspx',
  available: true,
  permission: 'REPORT_VIEW_NEXOCOMUNICACION',
  additionalPermissions: ['REPORT_ACCESS_REPORT_MODULE'],
};

export const SEE_UNDERGRADUATE_PROFESSORS_REPORT: PostgraduateReport = {
  ...UNDERGRADUATE_PROFESSORS_REPORT,
  permission: 'REPORT_VIEW_SEE',
};
