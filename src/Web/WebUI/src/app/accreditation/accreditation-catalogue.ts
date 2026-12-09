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
  {
    slug: 'department-faculty-production',
    title: 'Table 2.3: FEN Full-time Faculty PRJ production',
    description: 'Producción académica por año y departamento, con totales PRJS, PIC y STICS.',
    legacyPath: 'Informes/Acreditacion/AcreditacionResumenDepartamento.aspx',
    available: true,
    permission: 'REPORT_VIEW_ACCREDITATION',
    additionalPermissions: ['REPORT_ACCESS_REPORT_MODULE'],
  },
  {
    slug: 'author-publications',
    title: 'Resumen de Publicaciones por Autor',
    description: 'Recuento de publicaciones por autor y categoría.',
    legacyPath: 'Informes/Acreditacion/PublicacionesAutor.aspx',
    available: true,
    permission: 'REPORT_VIEW_ACCREDITATION',
    additionalPermissions: ['REPORT_ACCESS_REPORT_MODULE'],
  },
  {
    slug: 'publication-master',
    title: 'Maestro de Publicaciones',
    description: 'Catálogo de publicaciones y sus archivos PDF.',
    legacyPath: 'Informes/Acreditacion/MaestroPublicaciones.aspx',
    available: true,
    permission: 'REPORT_VIEW_ACCREDITATION',
    additionalPermissions: ['REPORT_ACCESS_REPORT_MODULE'],
  },
];
