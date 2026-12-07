import { PostgraduateReport } from '../postgraduate/postgraduate-catalogue';

export const OTHER_REPORTS: readonly PostgraduateReport[] = [
  {
    slug: 'pending-grades',
    title: 'Alumnos con Notas Pendientes',
    description: 'Alumnos con notas pendientes por período y ejecutivo.',
    legacyPath: 'Informes/AlumnosConNotasPendientes.aspx',
    available: true,
    permission: 'REPORT_VIEW_PENDING_GRADES',
    additionalPermissions: ['REPORT_ACCESS_REPORT_MODULE', 'REPORT_VIEW_OTHER'],
  },
  {
    slug: 'selective-student-lists',
    title: 'Listas de Alumnos Selectivas',
    description: 'Listas de alumnos por tipo, situación académica y período, con columnas configurables.',
    legacyPath: 'Informes/ListasSelectivasAlumnos.aspx',
    available: true,
    permission: 'REPORT_VIEW_SELECTIVE_STUDENT_LISTS',
    additionalPermissions: ['REPORT_ACCESS_REPORT_MODULE', 'REPORT_VIEW_OTHER'],
  },
  {
    slug: 'honor-roll',
    title: 'Cuadro de Honor',
    description: 'Alumnos destacados por carrera y año de ingreso, con su promedio y percentil hasta el período consultado.',
    legacyPath: 'Informes/AplicacionReglamento/CuadroHonor.aspx',
    available: true,
    permission: 'REPORT_VIEW_HONOR_ROLL',
  },
];
