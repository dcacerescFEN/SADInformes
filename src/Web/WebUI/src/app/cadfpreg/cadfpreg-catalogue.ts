import { PostgraduateReport } from '../postgraduate/postgraduate-catalogue';

export const TEACHER_PAYROLL_REPORT = {
  slug: 'teacher-payroll',
  title: 'Nómina Pago Docentes',
  description: 'Cátedras y clasificación de pago por docente y período.',
  legacyPath: 'Informes/CadFpreg/ReporteNominaPagoDocentes.aspx',
  available: true,
  permission: 'REPORT_VIEW_CADFPREG',
} satisfies PostgraduateReport;
