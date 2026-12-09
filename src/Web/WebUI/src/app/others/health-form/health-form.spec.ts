import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { HealthForm } from './health-form';

const BASE = '/api/reports/others/health-form';

describe('Reporte Formulario Salud', () => {
  it('cancela consultas y exportaciones anteriores al cambiar de condición', () => {
    TestBed.configureTestingModule({
      imports: [HealthForm],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const fixture = TestBed.createComponent(HealthForm);
    const http = TestBed.inject(HttpTestingController);
    const root: HTMLElement = fixture.nativeElement;
    const form = fixture.componentInstance['form'];
    fixture.detectChanges();
    http.expectOne(BASE + '/periods').flush({ success: true, data: { periods: ['20261'] } });
    const initial = http.expectOne(BASE + '/report?filter=0&entryPeriod=');

    form.controls.filter.setValue(17);
    expect(initial.cancelled).toBe(true);
    http.expectNone(request => request.url === BASE + '/report');
    fixture.detectChanges();
    expect(root.textContent).toContain('Seleccione un período de ingreso para filtrar por condición.');
    form.controls.entryPeriod.setValue('20261');
    http.expectOne(BASE + '/report?filter=17&entryPeriod=20261').flush({
      success: true,
      data: {
        rows: [{ name: 'Alumno de prueba', photoUrl: 'https://fotos.test/P1.jpg', symptoms: 'Taquicardia' }],
        defaultPhotoUrl: 'https://fotos.test/perfilNN.jpg',
      },
    });
    fixture.detectChanges();
    expect(root.querySelector('app-table tbody')?.textContent).toContain('Taquicardia');
    const exportButton = root.querySelector<HTMLButtonElement>('.page-header .btn-create')!;
    exportButton.click();
    const exportRequest = http.expectOne(BASE + '/export?filter=17&entryPeriod=20261');
    form.controls.filter.setValue(18);
    expect(exportRequest.cancelled).toBe(true);
    http.expectOne(BASE + '/report?filter=18&entryPeriod=20261').flush({ success: true, data: { rows: [] } });
    fixture.detectChanges();
    expect(exportButton.disabled).toBe(true);
    expect(root.querySelector('app-table tbody')?.textContent).not.toContain('Alumno de prueba');
    http.verify();
  });
});
