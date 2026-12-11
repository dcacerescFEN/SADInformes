import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { routes } from '../../app.routes';
import { migrateFavoriteSlugs } from '../../core/layout/reports-sidebar';
import { SEE_PART_TIME_PROFESSORS_REPORT } from '../see-catalogue';
import { SeePartTimeProfessors } from './part-time-professors';

const BASE = '/api/reports/see/part-time-professors';

describe('Profesores Part Time de SEE', () => {
  it('tiene ruta y favorito propios dentro de SEE', () => {
    expect(SEE_PART_TIME_PROFESSORS_REPORT).toMatchObject({
      routePath: '/see/part-time-professors',
      permission: 'REPORT_VIEW_SEE',
      additionalPermissions: ['REPORT_ACCESS_REPORT_MODULE'],
    });
    expect(routes.some(route => route.path === 'see/part-time-professors')).toBe(true);
    expect(migrateFavoriteSlugs(['part-time-professors', SEE_PART_TIME_PROFESSORS_REPORT.slug]))
      .toEqual(['part-time-professors', 'see-part-time-professors']);
  });

  it('consulta el semestre vigente, recarga al cambiarlo y exporta el último resultado', () => {
    TestBed.configureTestingModule({
      imports: [SeePartTimeProfessors],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const fixture = TestBed.createComponent(SeePartTimeProfessors);
    const root: HTMLElement = fixture.nativeElement;
    const http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();

    http.expectOne(BASE + '/filters').flush({
      success: true,
      data: {
        periods: [{ value: '20262', text: 'Primavera 2026' }, { value: '20261', text: 'Otoño 2026' }],
        defaultPeriod: '20262',
      },
    });
    const initial = http.expectOne(BASE + '/report?period=20262');
    fixture.componentInstance['period'].setValue('20261');
    expect(initial.cancelled).toBe(true);
    http.expectOne(BASE + '/report?period=20261').flush({
      success: true,
      data: {
        period: '20261',
        rows: Array.from({ length: 11 }, (_, index) => ({ personCode: '00' + index, firstName: 'Docente' })),
      },
    });
    fixture.detectChanges();
    expect(root.querySelectorAll('app-table tbody tr')).toHaveLength(10);
    const button = root.querySelector<HTMLButtonElement>('.page-header button')!;
    button.click();
    const exportRequest = http.expectOne(BASE + '/export?period=20261');
    expect(exportRequest.request.responseType).toBe('blob');
    fixture.componentInstance['period'].setValue(null);
    fixture.detectChanges();
    expect(exportRequest.cancelled).toBe(true);
    expect(button.disabled).toBe(true);
    http.verify();
  });
});
