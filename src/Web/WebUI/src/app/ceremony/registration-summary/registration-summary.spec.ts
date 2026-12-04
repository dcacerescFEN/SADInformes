import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { CeremonyRegistrationSummary } from './registration-summary';

const BASE = '/api/reports/ceremony/registration-summary';

describe('Resumen de Inscripción a la Ceremonia', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CeremonyRegistrationSummary],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
  });
  afterEach(() => { http.verify(); TestBed.resetTestingModule(); });

  it('carga el resumen del período y muestra el total', async () => {
    const fixture = TestBed.createComponent(CeremonyRegistrationSummary);
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({ success: true, data: {
      periods: [{ value: '2024', text: '2024 Primer Semestre' }], careers: [], states: [],
    } });
    await fixture.whenStable();
    http.expectOne(req => req.url === BASE + '/report')
      .flush({ success: true, data: {
        period: '2024', total: 3, rows: [
          { career: 'IC', mention: 'MA', state: 'PENDIENTE', students: 2 },
          { career: 'IC', mention: 'ME', state: 'CONFIRMADO', students: 1 },
        ],
      } });
    await fixture.whenStable();
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('IC');
    expect(fixture.nativeElement.textContent).toContain('PENDIENTE');
    expect(fixture.nativeElement.textContent).toContain('Total filas: 2');
    expect(fixture.nativeElement.textContent).toContain('Alumnos: 3');
    expect(fixture.nativeElement.querySelector('app-search input')).not.toBeNull();
  });
});
