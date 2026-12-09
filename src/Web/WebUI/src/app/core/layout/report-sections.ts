import { POSTGRADUATE_REPORTS, PostgraduateReport } from '../../postgraduate/postgraduate-catalogue';
import { ACADEMIC_ENROLLMENT_REPORTS } from '../../academic-enrollment/academic-enrollment-catalogue';
import { REQUESTS_REPORTS } from '../../requests/requests-catalogue';
import { REGULATION_REPORTS } from '../../regulation/regulation-catalogue';
import { OTHER_REPORTS } from '../../others/others-catalogue';
import { ACCREDITATION_REPORTS } from '../../accreditation/accreditation-catalogue';
import { CEREMONY_REPORTS } from '../../ceremony/ceremony-catalogue';
import { TEACHING_MANAGEMENT_REPORTS } from '../../teaching-management/teaching-management-catalogue';
import { TEACHER_PAYROLL_REPORT } from '../../cadfpreg/cadfpreg-catalogue';
import {
  SEE_UNDERGRADUATE_PROFESSORS_REPORT, UNDERGRADUATE_PROFESSORS_REPORT,
} from '../../nexocomunicacion/nexocomunicacion-catalogue';

export interface ReportSection {
  readonly id: string;
  readonly title: string;
  readonly icon: string;
  readonly routePrefix?: string;
  readonly reports: readonly PostgraduateReport[];
}

// Section names and order follow SAD/Informes/default.aspx; Postgrado and Inscripción académica have local routes.
export const REPORT_SECTIONS: readonly ReportSection[] = [
  { id: 'academic-enrollment', title: 'Inscripción académica', icon: 'bi-journal-check', routePrefix: '/academic-enrollment', reports: ACADEMIC_ENROLLMENT_REPORTS },
  { id: 'solicitudes', title: 'Solicitudes', icon: 'bi-inbox', routePrefix: '/requests', reports: REQUESTS_REPORTS },
  { id: 'aplicacion-reglamento', title: 'Aplicación de reglamento', icon: 'bi-journal-text', routePrefix: '/regulation', reports: REGULATION_REPORTS },
  { id: 'ceremonia', title: 'Ceremonia', icon: 'bi-award', routePrefix: '/ceremony', reports: CEREMONY_REPORTS },
  { id: 'acreditacion', title: 'Acreditación', icon: 'bi-patch-check', routePrefix: '/accreditation', reports: ACCREDITATION_REPORTS },
  { id: 'postgrado', title: 'Postgrado', icon: 'bi-mortarboard', routePrefix: '/postgraduate', reports: POSTGRADUATE_REPORTS },
  { id: 'gestion-docente', title: 'Gestión docente', icon: 'bi-person-workspace', routePrefix: '/teaching-management', reports: TEACHING_MANAGEMENT_REPORTS },
  { id: 'cadfpreg', title: 'Cadfpreg', icon: 'bi-clipboard-data', routePrefix: '/cadfpreg', reports: [TEACHER_PAYROLL_REPORT] },
  { id: 'otros', title: 'Otros', icon: 'bi-three-dots', routePrefix: '/others', reports: OTHER_REPORTS },
  { id: 'nexocomunicacion', title: 'NexoComunicacion', icon: 'bi-chat-dots', routePrefix: '/nexocomunicacion', reports: [UNDERGRADUATE_PROFESSORS_REPORT] },
  { id: 'see', title: 'SEE', icon: 'bi-calendar-week', routePrefix: '/see', reports: [SEE_UNDERGRADUATE_PROFESSORS_REPORT] },
];
