import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute } from '@angular/router';
import { StudentAthletes } from './student-athletes';

const BASE = '/api/reports/others/student-athletes';
const CATALOG = {
  periods: [{ id: '20262', name: 'Primavera 2026' }],
  disciplines: [{ id: 1, name: 'Atletismo' }],
};

describe('Informe de alumnos deportistas', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [StudentAthletes],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
  });

  it('carga el período vigente y actualiza resultados y exportación con la disciplina elegida', () => {
    const fixture = TestBed.createComponent(StudentAthletes);
    const http = TestBed.inject(HttpTestingController);
    const root: HTMLElement = fixture.nativeElement;
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({
      success: true,
      data: { ...CATALOG, defaultPeriod: '20262' },
    });

    const first = http.expectOne(BASE + '/report?period=20262');
    fixture.componentInstance['form'].controls.disciplineId.setValue(1);
    expect(first.cancelled).toBe(true);
    http.expectOne(BASE + '/report?period=20262&disciplineId=1').flush({
      success: true,
      data: {
        rows: Array.from({ length: 11 }, (_, index) => ({ studentCode: 'A' + index, name: 'Alumno' })),
        uniqueStudents: 10,
      },
    });
    fixture.detectChanges();
    expect(root.querySelectorAll('app-table tbody tr')).toHaveLength(10);
    expect(root.textContent).toContain('11 registros · 10 estudiantes');

    root.querySelector<HTMLButtonElement>('.page-header button')!.click();
    const exportRequest = http.expectOne(BASE + '/export?period=20262&disciplineId=1');
    expect(exportRequest.request.responseType).toBe('blob');

    fixture.componentInstance['form'].controls.disciplineId.setValue(0);
    expect(exportRequest.cancelled).toBe(true);
    http.expectOne(BASE + '/report?period=20262').flush({ success: true, data: { rows: [], uniqueStudents: 0 } });
    fixture.detectChanges();
    expect(root.querySelector<HTMLButtonElement>('.page-header button')!.disabled).toBe(true);
    http.verify();
  });

  it('espera la selección de período cuando el semestre configurado no está disponible', () => {
    const fixture = TestBed.createComponent(StudentAthletes);
    const http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({
      success: true,
      data: { ...CATALOG, defaultPeriod: null },
    });
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Seleccione un período académico.');
    http.expectNone(request => request.url === BASE + '/report');
    http.verify();
  });

  it('muestra los indicadores y exporta desde la ruta académica', () => {
    TestBed.overrideProvider(ActivatedRoute, { useValue: { snapshot: { data: { academic: true } } } });
    const fixture = TestBed.createComponent(StudentAthletes);
    const http = TestBed.inject(HttpTestingController);
    const root: HTMLElement = fixture.nativeElement;
    fixture.detectChanges();
    const academic = BASE + '-academic';
    http.expectOne(academic + '/filters').flush({
      success: true,
      data: { ...CATALOG, defaultPeriod: '20262' },
    });
    http.expectOne(academic + '/report?period=20262').flush({
      success: true,
      data: {
        rows: [{
          athlete: { studentCode: '001', name: 'Alumno' }, loadedCredits: 20,
          passedCredits: 15, failedCredits: 5, repeatedCourses: 1, permanenceRequests: 2,
        }],
        uniqueStudents: 1,
      },
    });
    fixture.detectChanges();
    expect(root.querySelector('h1')?.textContent).toContain('con indicadores académicos');
    expect(root.querySelector('app-table thead')?.textContent).toContain('Créditos en Carga');
    expect(root.querySelector('app-table tbody')?.textContent).toContain('20');
    root.querySelector<HTMLButtonElement>('.page-header button')!.click();
    expect(http.expectOne(academic + '/export?period=20262').request.responseType).toBe('blob');
    http.verify();
  });
});
