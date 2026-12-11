import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { SummerTuitionBilling } from './summer-tuition-billing';

const BASE = '/api/reports/others/summer-tuition-billing';

describe('Facturación de Arancel Verano', () => {
  it('filtra bajo demanda y descarta los datos y la exportación al cambiar el período', () => {
    TestBed.configureTestingModule({
      imports: [SummerTuitionBilling],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const fixture = TestBed.createComponent(SummerTuitionBilling);
    const http = TestBed.inject(HttpTestingController);
    const root: HTMLElement = fixture.nativeElement;
    fixture.detectChanges();

    http.expectOne(BASE + '/periods').flush({
      success: true,
      data: {
        periods: [{ value: '20260', text: 'Verano 2026' }, { value: '20250', text: 'Verano 2025' }],
        defaultPeriod: '20260',
      },
    });
    fixture.detectChanges();
    http.expectNone(request => request.url === BASE + '/report');
    const exportButton = root.querySelector<HTMLButtonElement>('.page-header button')!;
    expect(exportButton.disabled).toBe(true);

    root.querySelector<HTMLButtonElement>('button[type="submit"]')!.click();
    http.expectOne(BASE + '/report?period=20260').flush({
      success: true,
      data: { period: '20260', rows: Array.from({ length: 11 }, () => ({ costCenter: '00123', amount: 20000 })) },
    });
    fixture.detectChanges();
    expect(root.querySelectorAll('app-table tbody tr')).toHaveLength(10);
    expect(root.querySelector('app-table tbody')?.textContent).toContain('00123');
    exportButton.click();
    const exportRequest = http.expectOne(BASE + '/export?period=20260');
    expect(exportRequest.request.responseType).toBe('blob');

    fixture.componentInstance['form'].controls.period.setValue('20250');
    fixture.detectChanges();
    expect(exportRequest.cancelled).toBe(true);
    expect(exportButton.disabled).toBe(true);
    expect(root.querySelector('app-table')).toBeNull();
    http.verify();
  });
});
