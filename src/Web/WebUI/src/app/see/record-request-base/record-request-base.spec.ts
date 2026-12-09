import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { RecordRequestBase } from './record-request-base';

const BASE = '/api/reports/see/record-request-base';

describe('Listado Base de Solicitud de Actas', () => {
  it('muestra 10 de las 11 filas y cancela la exportación si cambia el período', () => {
    TestBed.configureTestingModule({
      imports: [RecordRequestBase],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const fixture = TestBed.createComponent(RecordRequestBase);
    const http = TestBed.inject(HttpTestingController);
    const root: HTMLElement = fixture.nativeElement;
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({
      success: true, data: { periods: ['20262', '20261'], defaultPeriod: '20262' },
    });
    http.expectOne(BASE + '/report?period=20262').flush({
      success: true,
      data: { rows: Array.from({ length: 11 }, (_, index) => ({
        courseCode: 'DOC' + index, examDate: 'SIN EXAMEN', manualExamDate: '', deadline: '', pendingCount: 4,
      })) },
    });
    fixture.detectChanges();
    expect(root.querySelectorAll('app-table thead th')).toHaveLength(12);
    expect(root.querySelectorAll('app-table tbody tr')).toHaveLength(10);
    expect(root.querySelector('app-table tbody')?.textContent).toContain('SIN EXAMEN');
    expect(root.querySelector('app-page-size-picker')?.textContent).toContain('Filas por página');

    const button = root.querySelector<HTMLButtonElement>('.page-header .btn-create')!;
    button.click();
    const exportRequest = http.expectOne(BASE + '/export?period=20262');
    expect(exportRequest.request.responseType).toBe('blob');
    fixture.componentInstance['period'].setValue('20261');
    expect(exportRequest.cancelled).toBe(true);
    http.expectOne(BASE + '/report?period=20261').flush({ success: true, data: { rows: [] } });
    fixture.detectChanges();
    expect(button.disabled).toBe(true);
    http.verify();
  });
});
