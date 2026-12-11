import { REPORT_SECTIONS } from '../core/layout/report-sections';
import { migrateFavoriteSlugs } from '../core/layout/reports-sidebar';
import { routes } from '../app.routes';
import { OTHER_REPORTS } from './others-catalogue';

describe('Catálogo de Otros', () => {
  it('registra Cuadro de Honor en Otros, no en Aplicación de reglamento', () => {
    expect(OTHER_REPORTS.find(report => report.slug === 'honor-roll')).toMatchObject({
      slug: 'honor-roll',
      title: 'Cuadro de Honor',
      legacyPath: 'Informes/AplicacionReglamento/CuadroHonor.aspx',
      available: true,
      permission: 'REPORT_VIEW_HONOR_ROLL',
    });
  });

  it('publica el informe en la sección Otros con ruta propia', () => {
    const section = REPORT_SECTIONS.find(item => item.id === 'otros');
    expect(section?.title).toBe('Otros');
    expect(section?.routePrefix).toBe('/others');
    expect(section?.reports).toBe(OTHER_REPORTS);
  });

  it('incluye el informe en las opciones que el sidebar conoce', () => {
    expect(migrateFavoriteSlugs(OTHER_REPORTS.map(report => report.slug)))
      .toEqual(['pending-grades', 'selective-student-lists', 'extracurricular-organizations',
        'health-form', 'academic-load-audit', 'graduate-survey-statistics', 'graduate-survey-teachers',
        'sports-team-students', 'student-athletes', 'student-athletes-academic', 'summer-tuition-billing', 'honor-roll']);
  });

  it('publica el informe académico de deportistas con su propio permiso', () => {
    expect(OTHER_REPORTS.find(report => report.slug === 'student-athletes-academic')).toMatchObject({
      legacyPath: 'Informes/DeportistasAcademico.aspx',
      permission: 'REPORT_VIEW_STUDENT_ATHLETES_ACADEMIC',
      additionalPermissions: ['REPORT_ACCESS_REPORT_MODULE'],
    });
    expect(routes.find(route => route.path === 'others/student-athletes-academic')?.data?.['academic']).toBe(true);
  });

  it('habilita el informe de deportistas con el permiso específico y el acceso al módulo', async () => {
    expect(OTHER_REPORTS.find(report => report.slug === 'student-athletes')).toMatchObject({
      permission: 'REPORT_VIEW_STUDENT_ATHLETES',
      additionalPermissions: ['REPORT_ACCESS_REPORT_MODULE'],
    });
    const route = routes.find(item => item.path === 'others/student-athletes');
    const { StudentAthletes } = await import('./student-athletes/student-athletes');
    expect(await route?.loadComponent?.()).toBe(StudentAthletes);
  });

  it('publica Alumnos con Notas Pendientes con los permisos del informe, la sección y el módulo', async () => {
    expect(OTHER_REPORTS[0]).toMatchObject({
      slug: 'pending-grades',
      available: true,
      permission: 'REPORT_VIEW_PENDING_GRADES',
      additionalPermissions: ['REPORT_ACCESS_REPORT_MODULE', 'REPORT_VIEW_OTHER'],
    });
    const route = routes.find(item => item.path === 'others/pending-grades');
    const { PendingGrades } = await import('./pending-grades/pending-grades');
    expect(await route?.loadComponent?.()).toBe(PendingGrades);
  });

  it('declara la ruta perezosa de Cuadro de Honor bajo Otros', async () => {
    const route = routes.find(item => item.path === 'others/honor-roll');
    expect(route).toBeDefined();
    expect(route?.canActivate).toHaveLength(1);
    expect(typeof route?.loadComponent).toBe('function');
    const module = await import('./honor-roll/honor-roll');
    expect(typeof module.HonorRoll).toBe('function');
  });
});
