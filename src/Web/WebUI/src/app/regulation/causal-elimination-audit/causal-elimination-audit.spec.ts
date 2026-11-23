import { TestBed, ComponentFixture } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { NavigationService } from '../../core/navigation/navigation-service';
import { CausalEliminationAudit } from './causal-elimination-audit';

const BASE = '/api/reports/regulation/causal-elimination-audit';
const FILTERS = {
  success: true,
  data: {
    periods: [
      { value: '2024A', text: '2024 Primer Semestre' },
      { value: '2023B', text: '2023 Segundo Semestre' },
    ],
    careers: [
      { value: 'IC', text: 'Ingeniería Comercial' },
      { value: 'IICG', text: 'Ingeniería en Información y Control de Gestión' },
      { value: 'CA', text: 'Contador Auditor' },
    ],
    states: [
      { value: 'COINCIDE', text: 'Coincide' },
      { value: 'SOLO_SITUACION', text: 'Solo situación académica' },
      { value: 'SOLO_CAUSAL', text: 'Solo causal confirmada' },
    ],
  },
};
const ROW = {
  studentCode: 'A1', name: 'ANA PÉREZ', career: 'Ingeniería Comercial',
  academicSituation: 'EGRESADO', causalPeriod: '2023B', auditStatus: 'COINCIDE',
  confirmedBy: 'jdoe', confirmedAt: '2024-03-05 10:00',
};
const REPORT = { period: '', career: '', state: '', rows: [ROW] };
const HEADERS = [
  'Alumno', 'Carrera', 'Situación Académica', 'Período Causal', 'Estado Auditoría',
  'Usuario Confirma', 'Fecha Confirma',
];

describe('Auditoría causal de eliminación', () => {
  let http: HttpTestingController;
  let studentRequestsUrl: ReturnType<typeof vi.fn>;
  let downloads: HTMLAnchorElement[];
  const createUrl = vi.fn(() => 'blob:audit');
  const revokeUrl = vi.fn();

  beforeEach(() => {
    studentRequestsUrl = vi.fn((code: string) =>
      `https://sad.example.test/alumnos/students/detail/${code}/registration/requests`);
    TestBed.configureTestingModule({
      imports: [CausalEliminationAudit],
      providers: [
        provideHttpClient(), provideHttpClientTesting(),
        { provide: NavigationService, useValue: { studentRequestsUrl } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    downloads = [];
    createUrl.mockClear(); revokeUrl.mockClear();
    const NativeURL = URL;
    vi.stubGlobal('URL', class extends NativeURL {
      static override createObjectURL = createUrl;
      static override revokeObjectURL = revokeUrl;
    });
    vi.spyOn(HTMLAnchorElement.prototype, 'click').mockImplementation(function (this: HTMLAnchorElement) {
      downloads.push(this);
    });
  });
  afterEach(() => {
    http.verify();
    vi.useRealTimers();
    vi.restoreAllMocks();
    vi.unstubAllGlobals();
    TestBed.resetTestingModule();
  });

  function render(): ComponentFixture<CausalEliminationAudit> {
    const fixture = TestBed.createComponent(CausalEliminationAudit);
    fixture.detectChanges();
    return fixture;
  }

  async function ready(report: object = REPORT): Promise<ComponentFixture<CausalEliminationAudit>> {
    const fixture = render();
    http.expectOne(BASE + '/filters').flush(FILTERS);
    http.expectOne(req => req.url === BASE + '/report')
      .flush({ success: true, message: null, data: report });
    await fixture.whenStable();
    fixture.detectChanges();
    return fixture;
  }

  function submit(fixture: ComponentFixture<CausalEliminationAudit>): void {
    fixture.nativeElement.querySelector('form')!.dispatchEvent(new Event('submit'));
    fixture.detectChanges();
  }

  it('carga los filtros una sola vez y consulta la auditoría con los valores por defecto', async () => {
    const fixture = render();
    const filters = http.expectOne(BASE + '/filters');
    expect(filters.request.method).toBe('GET');
    filters.flush(FILTERS);
    const report = http.expectOne(req => req.url === BASE + '/report');
    expect(report.request.method).toBe('GET');
    expect(report.request.params.keys().sort()).toEqual(['career', 'period', 'state']);
    expect(report.request.params.get('period')).toBe('');
    expect(report.request.params.get('career')).toBe('');
    expect(report.request.params.get('state')).toBe('');
    report.flush({ success: true, message: null, data: REPORT });
    await fixture.whenStable();
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelector('h1')?.textContent?.trim())
      .toContain('Auditoría interna causal de eliminación');
    expect(root.querySelectorAll('ng-select[data-filter]')).toHaveLength(3);
    expect(fixture.componentInstance.form.getRawValue())
      .toEqual({ period: '', career: '', state: '' });
    expect(root.textContent).toContain('Todas');
    expect(root.textContent).toContain('Todos');
    http.expectNone(BASE + '/filters');
  });

  it('mantiene las opciones de período, carrera y estado entregadas por el backend', async () => {
    const fixture = await ready();
    const root: HTMLElement = fixture.nativeElement;
    const { controls } = fixture.componentInstance.form;
    controls.period.setValue('2023B');
    fixture.detectChanges();
    expect(root.textContent).toContain('2023 Segundo Semestre');
    controls.career.setValue('CA');
    fixture.detectChanges();
    expect(root.textContent).toContain('Contador Auditor');
    controls.state.setValue('SOLO_CAUSAL');
    fixture.detectChanges();
    expect(root.textContent).toContain('Solo causal confirmada');
    http.expectNone(BASE + '/filters');
    http.expectNone(BASE + '/report');
  });

  it('envía los filtros elegidos al buscar', async () => {
    const fixture = await ready();
    fixture.componentInstance.form.setValue({
      period: '2023B', career: 'CA', state: 'SOLO_CAUSAL',
    });
    submit(fixture);
    const request = http.expectOne(req => req.url === BASE + '/report');
    expect(request.request.params.get('period')).toBe('2023B');
    expect(request.request.params.get('career')).toBe('CA');
    expect(request.request.params.get('state')).toBe('SOLO_CAUSAL');
    request.flush({ success: true, message: null, data: { ...REPORT, rows: [] } });
    await fixture.whenStable();
    fixture.detectChanges();
    http.expectNone(BASE + '/filters');
  });

  it('muestra las siete columnas legacy con los datos del informe', async () => {
    const fixture = await ready();
    const root: HTMLElement = fixture.nativeElement;
    expect([...root.querySelectorAll('app-table thead th')]
      .map(header => header.textContent?.trim())).toEqual(HEADERS);
    expect(root.querySelectorAll('app-table tbody tr')).toHaveLength(1);
    expect(root.querySelector('app-table table')?.getAttribute('aria-busy')).toBe('false');
    expect(root.textContent).toContain('A1');
    expect(root.textContent).toContain('ANA PÉREZ');
    expect(root.textContent).toContain('Carrera');
    expect(root.textContent).toContain('Ingeniería Comercial');
    expect(root.textContent).toContain('EGRESADO');
    expect(root.textContent).toContain('2023B');
    expect(root.textContent).toContain('COINCIDE');
    expect(root.textContent).toContain('jdoe');
    expect(root.textContent).toContain('2024-03-05 10:00');
    expect(root.textContent).toContain('Total: 1');
    expect(root.querySelector('app-search')).not.toBeNull();
  });

  it('enlaza al alumno con las solicitudes de la ficha nueva de SADAlumnos', async () => {
    const fixture = await ready();
    const link = fixture.nativeElement.querySelector('app-table tbody td a') as HTMLAnchorElement;
    expect(studentRequestsUrl).toHaveBeenCalledTimes(1);
    expect(studentRequestsUrl).toHaveBeenCalledWith('A1');
    expect(link.textContent?.trim()).toBe('A1');
    expect(link.textContent).not.toContain('ANA PÉREZ');
    expect((fixture.nativeElement as HTMLElement).querySelector('.table-subtext')?.textContent)
      .toContain('ANA PÉREZ');
    expect(link.getAttribute('href')).toBe(
      'https://sad.example.test/alumnos/students/detail/A1/registration/requests');
  });

  it('exporta el Excel con los filtros vigentes y el nombre indicado por el servidor', async () => {
    const fixture = await ready();
    fixture.componentInstance.form.setValue({
      period: '2023B', career: 'CA', state: 'SOLO_CAUSAL',
    });
    const button = fixture.nativeElement.querySelector('[data-action=export]') as HTMLButtonElement;
    expect(button.classList.contains('btn-create')).toBe(true);
    button.click();
    fixture.detectChanges();
    expect(button.disabled).toBe(true);
    const request = http.expectOne(req => req.url === BASE + '/export');
    expect(request.request.method).toBe('GET');
    expect(request.request.responseType).toBe('blob');
    expect(request.request.params.get('period')).toBe('2023B');
    expect(request.request.params.get('career')).toBe('CA');
    expect(request.request.params.get('state')).toBe('SOLO_CAUSAL');
    request.flush(new Blob(['xlsx']), {
      headers: { 'Content-Disposition': 'attachment; filename="AuditoriaCausal.xlsx"' },
    });
    await fixture.whenStable();
    fixture.detectChanges();
    expect(downloads[0].download).toBe('AuditoriaCausal.xlsx');
    expect(createUrl).toHaveBeenCalledTimes(1);
    expect(revokeUrl).toHaveBeenCalledWith('blob:audit');
    expect(button.disabled).toBe(false);
  });

  it('usa el nombre legacy con el período cuando el servidor no indica nombre', async () => {
    const fixture = await ready();
    fixture.componentInstance.form.controls.period.setValue('2023B');
    fixture.nativeElement.querySelector('[data-action=export]').click();
    http.expectOne(req => req.url === BASE + '/export').flush(new Blob(['xlsx']));
    await fixture.whenStable();
    expect(downloads[0].download).toBe('auditoria_causal_eliminacion_2023B.xlsx');
  });

  it('usa la fecha actual en el nombre cuando no hay período seleccionado', async () => {
    vi.useFakeTimers();
    vi.setSystemTime(new Date(2024, 4, 9, 12, 0, 0));
    const fixture = render();
    http.expectOne(BASE + '/filters').flush(FILTERS);
    http.expectOne(req => req.url === BASE + '/report')
      .flush({ success: true, message: null, data: REPORT });
    fixture.detectChanges();
    fixture.nativeElement.querySelector('[data-action=export]').click();
    http.expectOne(req => req.url === BASE + '/export').flush(new Blob(['xlsx']));
    expect(downloads[0].download).toBe('auditoria_causal_eliminacion_20240509.xlsx');
  });

  it('usa el mensaje legacy cuando no hay registros', async () => {
    const fixture = await ready({ ...REPORT, rows: [] });
    const root: HTMLElement = fixture.nativeElement;
    expect(root.textContent).toContain('No existen registros para los filtros seleccionados.');
    expect(root.textContent).toContain('Total: 0');
    expect(studentRequestsUrl).not.toHaveBeenCalled();
  });

  it('sanitiza un informe fallido sin tabla ni enlaces', async () => {
    const fixture = render();
    http.expectOne(BASE + '/filters').flush(FILTERS);
    http.expectOne(req => req.url === BASE + '/report')
      .flush('private', { status: 503, statusText: 'private' });
    await fixture.whenStable();
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    expect(root.textContent).toContain('No se pudo cargar el informe.');
    expect(root.textContent).not.toContain('private');
    expect(root.querySelector('app-table')).toBeNull();
    expect(root.textContent).not.toContain('Total:');
    expect(studentRequestsUrl).not.toHaveBeenCalled();
  });

  it('avisa cuando no se pudieron cargar los filtros y no consulta el informe', async () => {
    const fixture = render();
    http.expectOne(BASE + '/filters')
      .flush('private', { status: 503, statusText: 'private' });
    await fixture.whenStable();
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    expect(root.textContent).toContain('No se pudieron cargar los filtros.');
    expect(root.textContent).not.toContain('private');
    expect(root.querySelector('app-table')).toBeNull();
    http.expectNone(BASE + '/report');
  });

  it('filtra en el buscador sin volver a consultar el endpoint', async () => {
    const fixture = await ready();
    const input = fixture.nativeElement.querySelector('app-search input') as HTMLInputElement;
    input.value = 'ZZZ';
    input.dispatchEvent(new Event('input'));
    await fixture.whenStable();
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('No se encontraron registros');
    http.expectNone(BASE + '/report');
  });
});
