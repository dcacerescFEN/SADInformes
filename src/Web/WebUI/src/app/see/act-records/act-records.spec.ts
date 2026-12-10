import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute } from '@angular/router';
import { routes } from '../../app.routes';
import { ActRecords } from './act-records';

describe('Reportes SEE de actas', () => {
  it.each([
    { slug: 'record-request-base', count: 12, title: 'Listado Base de Solicitud de Actas', column: 'Fecha de examen' },
    { slug: 'pending-records', count: 6, title: 'Detalle Cantidad de Actas Pendientes', column: 'Cantidad no pendiente' },
  ])('$title muestra 10 filas y cancela la exportación si cambia el período', ({ slug, count, title, column }) => {
    const route = routes.find(item => item.path === 'see/' + slug)!;
    const base = '/api/reports/see/' + slug;
    TestBed.configureTestingModule({
      imports: [ActRecords],
      providers: [
        provideHttpClient(), provideHttpClientTesting(),
        { provide: ActivatedRoute, useValue: { snapshot: { data: route.data } } },
      ],
    });
    const fixture = TestBed.createComponent(ActRecords);
    const http = TestBed.inject(HttpTestingController);
    const root: HTMLElement = fixture.nativeElement;
    fixture.detectChanges();
    http.expectOne(base + '/filters').flush({
      success: true, data: { periods: ['20262', '20261'], defaultPeriod: '20262' },
    });
    http.expectOne(base + '/report?period=20262').flush({
      success: true,
      data: { rows: Array.from({ length: 11 }, (_, index) => ({
        courseCode: 'DOC' + index, examDate: 'SIN EXAMEN', pendingCount: 4, nonPendingCount: 8,
      })) },
    });
    fixture.detectChanges();
    expect(root.querySelector('h1')?.textContent).toContain(title);
    expect(root.querySelectorAll('app-table thead th')).toHaveLength(count);
    expect(root.querySelector('app-table thead')?.textContent).toContain(column);
    expect(root.querySelectorAll('app-table tbody tr')).toHaveLength(10);
    expect(root.querySelector('app-table tbody')?.textContent).toContain(slug === 'pending-records' ? '8' : 'SIN EXAMEN');
    expect(root.querySelector('app-page-size-picker')?.textContent).toContain('Filas por página');

    const button = root.querySelector<HTMLButtonElement>('.page-header .btn-create')!;
    button.click();
    const exportRequest = http.expectOne(base + '/export?period=20262');
    expect(exportRequest.request.responseType).toBe('blob');
    fixture.componentInstance['period'].setValue('20261');
    expect(exportRequest.cancelled).toBe(true);
    http.expectOne(base + '/report?period=20261').flush({ success: true, data: { rows: [] } });
    fixture.detectChanges();
    expect(button.disabled).toBe(true);
    http.verify();
  });
});
