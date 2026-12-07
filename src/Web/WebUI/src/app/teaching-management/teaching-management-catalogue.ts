import { PostgraduateReport } from '../postgraduate/postgraduate-catalogue';

export const ROOM_USAGE_REPORT = {
  slug: 'room-usage',
  title: 'Uso de Salas',
  description: 'Clases programadas y asistencia por sala y escuela.',
  legacyPath: 'Informes/GestionDocente/UsodeSalas.aspx',
  available: true,
  permission: 'REPORT_VIEW_TEACHING_MANAGEMENT',
} satisfies PostgraduateReport;

export const PROFESSOR_ATTENDANCE_REPORT = {
  slug: 'professor-attendance',
  title: 'Asistencia Profesor',
  description: 'Clases programadas y asistencia por profesor y cátedra.',
  legacyPath: 'Informes/GestionDocente/AsistenciaProfesor.aspx',
  available: true,
  permission: 'REPORT_VIEW_TEACHING_MANAGEMENT',
} satisfies PostgraduateReport;

export const TEACHING_MANAGEMENT_REPORTS: readonly PostgraduateReport[] = [
  ROOM_USAGE_REPORT, PROFESSOR_ATTENDANCE_REPORT,
];
