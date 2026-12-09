import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { AcademicLoadAudit } from './academic-load-audit';

const REPORT = '/api/reports/others/academic-load-audit/report';

describe('Reporte Carga Académica Auditoría', () => {
  it('descarta consultas anteriores y muestra las columnas del legado con 10 filas por página', () => {
    TestBed.configureTestingModule({
      imports: [AcademicLoadAudit],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const fixture = TestBed.createComponent(AcademicLoadAudit);
    const http = TestBed.inject(HttpTestingController);
    const root: HTMLElement = fixture.nativeElement;
    fixture.detectChanges();
    const initial = http.expectOne(REPORT + '?course=&professor=&username=');

    const course = root.querySelector<HTMLInputElement>('#academic-load-course')!;
    course.value = 'Economía';
    course.dispatchEvent(new Event('input'));
    expect(initial.cancelled).toBe(true);
    fixture.detectChanges();
    root.querySelector<HTMLButtonElement>('button[type="submit"]')!.click();
    const filtered = http.expectOne(request => request.url === REPORT && request.params.get('course') === 'Economía');
    filtered.flush({
      success: true,
      data: { rows: Array.from({ length: 11 }, (_, index) => ({
        period: '20261', courseCode: 'ECO' + index, courseNameEnglish: 'Economics',
        previousLoad: 'NULO', currentLoad: 'SI', updatedAt: '2026-01-02T12:30:00',
      })) },
    });
    fixture.detectChanges();
    expect(root.querySelectorAll('app-table thead th')).toHaveLength(11);
    expect(root.querySelectorAll('app-table tbody tr')).toHaveLength(10);
    expect(root.querySelector('app-table tbody')?.textContent).toContain('02/01/2026 12:30:00');
    expect(root.querySelector('app-page-size-picker')?.textContent).toContain('Filas por página');
    http.verify();
  });
});
