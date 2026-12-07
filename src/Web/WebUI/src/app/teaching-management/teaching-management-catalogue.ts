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

export const TEACHING_LOAD_REPORT = {
  slug: 'teaching-load',
  title: 'Profesores Cargas Docentes',
  description: 'Carga, evaluaciones y publicaciones por profesor.',
  legacyPath: 'Informes/GestionDocente/CargasDocente.aspx',
  available: true,
  permission: 'REPORT_VIEW_TEACHING_MANAGEMENT',
} satisfies PostgraduateReport;

export const CLASS_ATTENDANCE_REPORT = {
  slug: 'class-attendance',
  title: 'Asistencia de Clases',
  description: 'Registro de asistencia y observaciones por actividad.',
  legacyPath: 'Informes/GestionDocente/AsistenciaClases.aspx',
  available: true,
  permission: 'REPORT_VIEW_TEACHING_MANAGEMENT',
} satisfies PostgraduateReport;

export const TEACHING_MANAGEMENT_REPORTS: readonly PostgraduateReport[] = [
  CLASS_ATTENDANCE_REPORT, TEACHING_LOAD_REPORT, ROOM_USAGE_REPORT, PROFESSOR_ATTENDANCE_REPORT,
];
