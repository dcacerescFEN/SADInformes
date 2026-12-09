import { PostgraduateReport } from '../postgraduate/postgraduate-catalogue';

export const ACCREDITATION_REPORTS: readonly PostgraduateReport[] = [
  {
    slug: 'department-publications',
    title: 'Resumen de Publicaciones por departamento',
    description: 'Publicaciones por año, departamento y categoría PIC.',
    legacyPath: 'Informes/Acreditacion/Publicacion_Departamento_Pic.aspx',
    available: true,
    permission: 'REPORT_VIEW_DEPARTMENT_PUBLICATIONS',
    additionalPermissions: ['REPORT_ACCESS_REPORT_MODULE', 'REPORT_VIEW_ACCREDITATION'],
  },
];
