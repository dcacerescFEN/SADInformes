import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { NavigationService } from '../../core/navigation/navigation-service';
import { LicenseFiles } from './license-files';

const BASE = '/api/reports/ceremony/license-files';
const ROW = {
  studentCode: 'A1', rut: '1-9', name: 'ANA PEREZ', studentType: 'IC', decree: 'D1',
  mention: 'MA', mailFen: 'ana@fen.uchile.cl', mailPersonal: '', phone: '',
  detectionDate: '01-02-2024', promotion: '2024', note: '5.5',
  openingRequestDate: '', openingDate: '01-03-2024', resolutionDate: '',
};

describe('Flujo Expedientes de Licenciatura', () => {
  let http: HttpTestingController;
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LicenseFiles],
      providers: [provideHttpClient(), provideHttpClientTesting(),
        { provide: NavigationService, useValue: { studentFileOpeningUrl: (code: string) => `/students/${code}` } }],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
  });
  afterEach(() => { http.verify(); TestBed.resetTestingModule(); });

  it('carga filtros, consulta el flujo y muestra las columnas de la opción', async () => {
    const fixture = TestBed.createComponent(LicenseFiles);
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({ success: true, data: {
      careers: [{ value: 'TODAS', text: 'TODAS' }, { value: 'IC', text: 'IC' }],
      mentions: [{ value: 'TODAS', text: 'Todas' }, { value: 'MA', text: 'MA' }, { value: 'NA', text: 'NA' }],
      periods: [{ value: '99999', text: 'Todos' }, { value: '2024', text: '2024' }],
      options: [{ value: '1', text: 'Pueden Abrir Expediente' }],
    } });
    await fixture.whenStable();
    http.expectOne(req => req.url === BASE + '/report').flush({ success: true, data: {
      option: 2, career: 'TODAS', mention: 'TODAS', period: '99999', rows: [ROW],
    } });
    await fixture.whenStable();
    fixture.detectChanges();
    const headers = [...fixture.nativeElement.querySelectorAll('thead th')]
      .map((th: HTMLElement) => th.textContent?.trim());
    expect(headers).toContain('Detección Licenciatura');
    expect(headers).toContain('Apertura Expediente');
    expect(headers).not.toContain('Resolución');
    expect(fixture.nativeElement.textContent).toContain('ANA PEREZ');
    const component = fixture.componentInstance as unknown as {
      form: { controls: { career: { setValue(value: string): void } } };
      mentions: () => { value: string }[];
    };
    component.form.controls.career.setValue('IC');
    fixture.detectChanges();
    expect(component.mentions().map(item => item.value)).toEqual(['TODAS', 'MA']);
    component.form.controls.career.setValue('CA');
    fixture.detectChanges();
    expect(component.mentions().map(item => item.value)).toEqual(['NA']);
  });
});
