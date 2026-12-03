import { TestBed, ComponentFixture } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { provideRouter, Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth-service';
import { CeremonyRegistrationStatus } from './registration-status';

const BASE = '/api/reports/ceremony/registration-status';
const FILTERS = {
  periods: [{ value: '2024', text: '2024 Primer Semestre' }],
  careers: [
    { value: 'IC|MA', text: 'IC - MA' }, { value: 'IC|ME', text: 'IC - ME' },
    { value: 'IICG|NA', text: 'IICG' }, { value: 'CA|NA', text: 'CA' },
  ],
  states: ['TODOS', 'PENDIENTE', 'CONFIRMADO', 'SIN RESPUESTA'],
};
const STUDENT = {
  studentCode: 'A9', name: 'ALUMNO NUEVO', rut: '9-9', email: 'a9@fen.uchile.cl',
  studentType: 'IC', mention: 'MA', average: '5,5', promotion: '2024', ceremonyState: '',
};
const ROW = {
  studentCode: 'A1', name: 'ANA PEREZ', rut: '1-9', studentType: 'IC', mention: 'MA',
  state: 'SIN RESPUESTA', formDate: '01-01-2024 10:00', emailFen: 'ana@fen.uchile.cl',
  emailPersonal: '', mobile: '999', note: '5,5', updateNumber: '123', resolutionDate: '',
  promotion: '2024', updatedAt: '',
};

describe('Estado de Inscripción a la Ceremonia', () => {
  let fixture: ComponentFixture<CeremonyRegistrationStatus>;
  let http: HttpTestingController;
  let root: HTMLElement;

  async function settle(): Promise<void> {
    await fixture.whenStable();
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CeremonyRegistrationStatus],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([]),
        { provide: AuthService, useValue: { hasPermission: () => true } }],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(CeremonyRegistrationStatus);
    root = fixture.nativeElement;
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({ success: true, data: FILTERS });
    await settle();
    http.expectOne(req => req.url === BASE + '/report').flush({
      success: true,
      data: { period: '2024', state: 'TODOS', careers: ['IC|MA', 'IC|ME', 'IICG|NA', 'CA|NA'],
        rows: [ROW], counts: { 'SIN RESPUESTA': 1 } },
    });
    await settle();
  });

  afterEach(() => { http.verify(); fixture.destroy(); });

  it('muestra la tabla y los contadores del informe', () => {
    expect(root.textContent).toContain('Estado de Inscripción a la Ceremonia');
    expect(root.textContent).toContain('ANA PEREZ');
    expect(root.querySelector('app-search input')).not.toBeNull();
    expect(root.querySelector('[data-counters]')?.textContent).toContain('SIN RESPUESTA: 1');
    expect(root.textContent).toContain('Total: 1');
    expect([...root.querySelectorAll('thead th')].map(th => th.textContent?.trim()))
      .toEqual(['Acciones', 'Nombre', 'Rut', 'Tipo Alumno', 'Mención', 'Estado',
        'Fecha Llenó Formulario', 'Correo Fen', 'Correo Personal', 'Celular', 'nota',
        'Numero Actualizado', 'Fecha Resolucion', 'Promoción',
        'Fecha Actualización Funcionario']);
    expect(root.querySelector('tbody .badge')?.classList.contains('text-bg-primary')).toBe(true);
    expect(root.querySelector('tbody button[title="Editar"]')).not.toBeNull();
    const sinBadge = [...root.querySelectorAll('[data-counters] .badge')]
      .find(badge => badge.textContent?.includes('SIN RESPUESTA'));
    expect(sinBadge?.classList.contains('text-bg-primary')).toBe(true);
  });

  it('navega a la ruta de agregar alumno desde el encabezado', () => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    root.querySelector<HTMLButtonElement>('[data-action="open-add"]')!.click();
    expect(navigate).toHaveBeenCalledExactlyOnceWith(
      ['/ceremony/registration-status/add'],
      { queryParams: {
        period: '2024', periodLabel: '2024 Primer Semestre',
        careers: 'IC|MA,IC|ME,IICG|NA,CA|NA',
      } },
    );
    http.expectNone(BASE + '/students');
  });

  it('navega a la ruta de edición desde la columna Acciones', () => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    root.querySelector<HTMLButtonElement>('tbody button[title="Editar"]')!.click();
    expect(navigate).toHaveBeenCalledExactlyOnceWith(
      ['/ceremony/registration-status/edit'],
      {
        queryParams: {
          period: '2024', periodLabel: '2024 Primer Semestre',
          studentCode: 'A1', studentType: 'IC', mention: 'MA',
          name: 'ANA PEREZ', state: 'SIN RESPUESTA', updateNumber: '123',
        },
      },
    );
    http.expectNone(BASE + '/update');
  });

  it('envía período, carreras y estado al buscar y exporta el mismo filtro', async () => {
    root.querySelector<HTMLButtonElement>('[data-action="search"]')!.click();
    const report = http.expectOne(req => req.url === BASE + '/report');
    expect(report.request.params.get('period')).toBe('2024');
    expect(report.request.params.get('careers')).toBe('IC|MA,IC|ME,IICG|NA,CA|NA');
    expect(report.request.params.get('state')).toBe('TODOS');
    report.flush({ success: true, data: { period: '2024', state: 'TODOS', careers: [], rows: [], counts: {} } });
    await settle();
    root.querySelector<HTMLButtonElement>('[data-action="export"]')!.click();
    const exported = http.expectOne(req => req.url === BASE + '/export');
    expect(exported.request.responseType).toBe('blob');
    expect(exported.request.params.get('careers')).toBe('IC|MA,IC|ME,IICG|NA,CA|NA');
    exported.flush(new Blob(['x'], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' }));
  });
});
