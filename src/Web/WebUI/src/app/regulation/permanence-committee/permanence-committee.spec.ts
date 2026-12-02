import { TestBed, ComponentFixture } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter, Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth-service';
import { NavigationService } from '../../core/navigation/navigation-service';
import { NotificationService } from '../../core/services/notification-service';
import { PermanenceCommittee } from './permanence-committee';

const BASE = '/api/reports/regulation/permanence-committee';
const FILTERS = {
  success: true,
  data: {
    periods: [
      { value: '', text: 'Todos' },
      { value: '2024B', text: '2024 Segundo Semestre' },
      { value: '2024A', text: '2024 Primer Semestre' },
    ],
    years: [
      { value: '', text: 'Todos' },
      { value: '2020', text: '2020' },
      { value: '2019', text: '2019' },
    ],
    careers: [
      { value: 'IC', text: 'Ingeniería Comercial' },
      { value: 'IICG', text: 'Ingeniería en Información y Control de Gestión' },
      { value: 'CA', text: 'Contador Auditor' },
    ],
  },
};
const ROW = {
  studentCode: 'A1',
  requestCode: 'S1',
  causalPeriod: '2024B',
  name: 'ANA PÉREZ',
  entryYear: '2020',
  studentType: 'REGULAR',
  approvedCredits: 120,
  failedCredits: 8,
  weightedAverage: 5.4,
  relativePosition: 12,
  fr: 1.2,
  mailFen: 'ana@fen.example',
  mailPersonal: 'ana@personal.example',
  resolution: '',
  authority: '',
  firstName: 'ANA',
  gender: 'F',
  committeeDate: '',
  observation: '',
  updatedAt: '',
};
const REPORT = { period: '2024B', entryYear: '2020', career: 'IC', rows: [ROW] };
const EVALUATED_ROW = {
  ...ROW,
  resolution: 'APROBADA',
  authority: 'Comité I',
  observation: 'Cumple requisitos.',
  committeeDate: '2024-06-12',
  updatedAt: '2024-06-13 10:00',
};
const ROW2 = { ...ROW, studentCode: 'A2', requestCode: 'S2', name: 'BRUNO SOTO' };
const HEADERS = [
  'Acciones',
  'Informe Académico Comité', 'Nombre', 'Créditos Aprobados', 'Créditos Reprobados',
  'Promedio Pond.', 'Posición Relativa', 'FR', 'Aprobar/Denegar', 'Resuelve',
  'Observación', 'Última modificación',
];

function today(): string {
  const now = new Date();
  const month = String(now.getMonth() + 1).padStart(2, '0');
  const day = String(now.getDate()).padStart(2, '0');
  return `${now.getFullYear()}-${month}-${day}`;
}

interface Internals {
  periods: () => { value: string; text: string }[];
  years: () => { value: string; text: string }[];
  careers: () => { value: string; text: string }[];
  columns: () => { key: string; name?: string }[];
  rows: () => { confirmed?: boolean }[];
}

function internals(fixture: ComponentFixture<PermanenceCommittee>): Internals {
  return fixture.componentInstance as unknown as Internals;
}

function committeeValue(fixture: ComponentFixture<PermanenceCommittee>): string {
  const { controls } = fixture.componentInstance.form as unknown as {
    controls: Record<string, { value: string } | undefined>;
  };
  return controls['committeeDate']?.value ?? '';
}

describe('Evaluación Comité de Permanencia', () => {
  let http: HttpTestingController;
  let router: Router;
  let hasPermission: ReturnType<typeof vi.fn>;
  let studentDetailUrl: ReturnType<typeof vi.fn>;
  let downloads: HTMLAnchorElement[];
  let showSuccess: ReturnType<typeof vi.fn>;
  const createUrl = vi.fn(() => 'blob:permanence');
  const revokeUrl = vi.fn();

  beforeEach(() => {
    hasPermission = vi.fn(() => false);
    showSuccess = vi.fn();
    studentDetailUrl = vi.fn((code: string, section: string) => code
      ? `https://alumnos.example/students/detail/${code}/${section}` : null);
    TestBed.configureTestingModule({
      imports: [PermanenceCommittee],
      providers: [
        provideHttpClient(), provideHttpClientTesting(), provideRouter([]),
        { provide: AuthService, useValue: { hasPermission } },
        { provide: NotificationService, useValue: { showSuccess, showError: vi.fn(), confirm: vi.fn() } },
        { provide: NavigationService, useValue: { studentDetailUrl } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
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
    vi.restoreAllMocks();
    vi.unstubAllGlobals();
    TestBed.resetTestingModule();
  });

  function render(): ComponentFixture<PermanenceCommittee> {
    const fixture = TestBed.createComponent(PermanenceCommittee);
    fixture.detectChanges();
    return fixture;
  }

  async function ready(
    report: object = REPORT, permission = false,
  ): Promise<ComponentFixture<PermanenceCommittee>> {
    hasPermission.mockReturnValue(permission);
    const fixture = render();
    http.expectOne(BASE + '/filters').flush(FILTERS);
    http.expectOne(req => req.url === BASE + '/report')
      .flush({ success: true, message: null, data: report });
    await fixture.whenStable();
    fixture.detectChanges();
    return fixture;
  }

  function click(fixture: ComponentFixture<PermanenceCommittee>, element: HTMLElement | null): void {
    expect(element).not.toBeNull();
    element!.click();
    fixture.detectChanges();
  }

  /** Buttons rendered by the first table column (`Acciones`). */
  function firstColumnButtons(
    fixture: ComponentFixture<PermanenceCommittee>,
  ): HTMLButtonElement[] {
    return [...fixture.nativeElement.querySelectorAll('app-table tbody td:first-child button')]
      .slice() as HTMLButtonElement[];
  }

  function actionButton(
    fixture: ComponentFixture<PermanenceCommittee>, label: string,
  ): HTMLButtonElement | null {
    return fixture.nativeElement.querySelector(
      `app-table tbody td:first-child button[aria-label="${label}"]`) as HTMLButtonElement | null;
  }

  it('carga los filtros una sola vez y consulta el informe con los valores por defecto', async () => {
    const fixture = render();
    const filters = http.expectOne(BASE + '/filters');
    expect(filters.request.method).toBe('GET');
    filters.flush(FILTERS);
    const report = http.expectOne(req => req.url === BASE + '/report');
    expect(report.request.method).toBe('GET');
    expect(report.request.params.keys().sort()).toEqual(['career', 'entryYear', 'period']);
    expect(report.request.params.get('period')).toBe('2024B');
    expect(report.request.params.get('entryYear')).toBe('');
    expect(report.request.params.get('career')).toBe('');
    report.flush({ success: true, message: null, data: REPORT });
    await fixture.whenStable();
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelector('h1')?.textContent?.trim())
      .toContain('Evaluación Comité de Permanencia');
    expect(root.querySelectorAll('ng-select[data-filter]')).toHaveLength(3);
    expect(root.querySelectorAll('ng-select[data-filter="period"]')).toHaveLength(1);
    expect(root.querySelectorAll('ng-select[data-filter="entryYear"]')).toHaveLength(1);
    expect(root.querySelectorAll('ng-select[data-filter="career"]')).toHaveLength(1);
    expect(fixture.componentInstance.form.getRawValue()).toEqual({
      period: '2024B', entryYear: '', career: '', committeeDate: today(),
    });
    expect(root.textContent).toContain('Todas');
    http.expectNone(BASE + '/filters');
    http.expectNone(BASE + '/report');
  });

  it('elige el primer período causal real sin ofrecer Todos', async () => {
    const fixture = await ready();
    const view = internals(fixture);
    expect(view.periods().map(option => option.value)).toEqual(['2024B', '2024A']);
    expect(fixture.componentInstance.form.controls.period.value).toBe('2024B');
    const periods = view.periods();
    expect(periods.some(option => option.value === '')).toBe(false);
    expect(periods.some(option => option.text === 'Todos')).toBe(false);
    expect(view.years().map(option => option.value)).toEqual(['', '2020', '2019']);
    expect(view.careers().map(option => option.value)).toEqual(['', 'IC', 'IICG', 'CA']);
  });

  it('no consulta el informe cuando se quita el período causal', async () => {
    const fixture = await ready();
    fixture.componentInstance.form.patchValue({ period: '' });
    fixture.nativeElement.querySelector('form[data-filter-form]')!
      .dispatchEvent(new Event('submit'));
    fixture.detectChanges();
    http.expectNone(BASE + '/report');
    expect(fixture.nativeElement.querySelector('[role="alert"]')?.textContent)
      .toContain('Debe seleccionar el período causal.');
  });

  it('registra la fecha de comité con la fecha de hoy y no la envía al informe', async () => {
    const fixture = await ready();
    const root: HTMLElement = fixture.nativeElement;
    const input = root.querySelector('input[data-filter="committeeDate"]') as HTMLInputElement;
    expect(input).not.toBeNull();
    expect(input.type).toBe('date');
    expect(input.value).toBe(today());
    const wrapper = input.closest('.form-floating');
    expect(wrapper).not.toBeNull();
    const label = wrapper?.querySelector('label');
    expect(label?.textContent?.trim()).toBe('Fecha Registro de Comité');
    expect(label?.getAttribute('for')).toBe('permanence-committee-date');
    expect(input.getAttribute('placeholder')).toBe('Fecha Registro de Comité');
    expect(committeeValue(fixture)).toBe(today());
    input.value = '2024-07-01';
    input.dispatchEvent(new Event('input'));
    fixture.detectChanges();
    expect(committeeValue(fixture)).toBe('2024-07-01');
  });

  it('enlaza el código del alumno con su detalle en SADAlumnos', async () => {
    const fixture = await ready();
    const root: HTMLElement = fixture.nativeElement;
    const link = root.querySelector('app-table tbody a[href]') as HTMLAnchorElement | null;
    expect(link).not.toBeNull();
    expect(link!.textContent?.trim()).toBe('S1');
    expect(link!.getAttribute('href')).toBe(
      'https://alumnos.example/students/detail/A1/grade-reports/commission-academic-report');
    expect(link!.getAttribute('target')).toBe('_blank');
    expect(link!.getAttribute('rel')).toBe('noopener noreferrer');
    expect(studentDetailUrl).toHaveBeenCalledWith(
      'A1', 'grade-reports/commission-academic-report');
  });

  it('envía los filtros elegidos al buscar', async () => {
    const fixture = await ready();
    fixture.componentInstance.form.patchValue({
      period: '2024A', entryYear: '2019', career: 'CA',
    });
    fixture.nativeElement.querySelector('form[data-filter-form]')!
      .dispatchEvent(new Event('submit'));
    const request = http.expectOne(req => req.url === BASE + '/report');
    expect(request.request.params.get('period')).toBe('2024A');
    expect(request.request.params.get('entryYear')).toBe('2019');
    expect(request.request.params.get('career')).toBe('CA');
    request.flush({ success: true, message: null, data: { ...REPORT, rows: [] } });
    await fixture.whenStable();
    fixture.detectChanges();
    http.expectNone(BASE + '/filters');
  });

  it('muestra la observación inline, sus acciones y la auditoría', async () => {
    const fixture = await ready(REPORT, true);
    const root: HTMLElement = fixture.nativeElement;
    expect([...root.querySelectorAll('app-table thead th')]
      .map(header => header.textContent?.trim())).toEqual(HEADERS);
    const keys = internals(fixture).columns().map(column => column.key);
    expect(keys).toContain('observation');
    expect(root.querySelector('tbody textarea')).not.toBeNull();
    expect(root.querySelectorAll('tbody button[aria-label="Agregar observación"]').length).toBeGreaterThan(0);
    expect(root.querySelectorAll('tbody button[aria-label="Auditoría de observaciones"]').length).toBeGreaterThan(0);
    expect(root.querySelectorAll('app-table tbody tr')).toHaveLength(1);
    expect(root.querySelector('app-table table')?.getAttribute('aria-busy')).toBe('false');
    expect(root.textContent).toContain('S1');
    expect(root.textContent).toContain('ANA PÉREZ');
    expect(root.textContent).toContain('120');
    expect(root.textContent).toContain('5.4');
    expect(root.textContent).toContain('12');
    expect(root.textContent).toContain('Total: 1');
    expect(root.querySelector('app-search')).not.toBeNull();
  });

  it('actualiza solo la fila al guardar la observación', async () => {
    const fixture = await ready({ ...REPORT, rows: [EVALUATED_ROW] }, true);
    const root: HTMLElement = fixture.nativeElement;
    const textarea = root.querySelector('tbody textarea') as HTMLTextAreaElement;
    textarea.value = 'Observación nueva';
    textarea.dispatchEvent(new Event('input'));
    (root.querySelector('tbody button[aria-label="Agregar observación"]') as HTMLButtonElement).click();
    const request = http.expectOne(BASE + '/observation');
    expect(request.request.body).toEqual({
      codSolicitud: 'S1',
      codAlumno: 'A1',
      periodoCausal: '2024B',
      observacion: 'Observación nueva',
    });
    request.flush({ success: true, data: { result: 1, message: 'Se guardó la observación.' } });
    await fixture.whenStable();
    fixture.detectChanges();
    http.expectNone(req => req.url === BASE + '/report');
    expect((root.querySelector('tbody textarea') as HTMLTextAreaElement).value)
      .toBe('Observación nueva');
  });

  it('muestra la evaluación guardada y usa la etiqueta de carrera del filtro', async () => {
    const fixture = await ready({ ...REPORT, rows: [EVALUATED_ROW] });
    const root: HTMLElement = fixture.nativeElement;
    expect(root.textContent).toContain('APROBADA');
    expect(root.textContent).toContain('Comité I');
    expect(root.textContent).toContain('Cumple requisitos.');
    expect(root.textContent).toContain('2024-06-13 10:00');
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

  it('usa el mensaje legacy cuando no hay alumnos para los filtros', async () => {
    const fixture = await ready({ ...REPORT, rows: [] });
    const root: HTMLElement = fixture.nativeElement;
    expect(root.textContent).toContain('No existen alumnos para los filtros seleccionados.');
    expect(root.textContent).toContain('Total: 0');
  });

  it('oculta las acciones de fila cuando falta el permiso de edición', async () => {
    const fixture = await ready({ ...REPORT, rows: [ROW, EVALUATED_ROW] }, false);
    expect(actionButton(fixture, 'Agregar')).toBeNull();
    expect(actionButton(fixture, 'Editar')).toBeNull();
    expect(firstColumnButtons(fixture)).toHaveLength(0);
    expect(hasPermission).toHaveBeenCalledWith('REPORT_EDIT_PERMANENCE_COMMITTEE');
  });

  it('muestra Agregar como primera columna en las filas sin confirmar y navega en modo add', async () => {
    const fixture = await ready({ ...REPORT, rows: [ROW] }, true);
    const root: HTMLElement = fixture.nativeElement;
    expect([...root.querySelectorAll('app-table thead th')]
      .map(header => header.textContent?.trim())).toEqual(HEADERS);
    const button = actionButton(fixture, 'Agregar');
    expect(button).not.toBeNull();
    expect(button!.textContent?.trim()).toBe('');
    expect(button!.querySelector('i')?.classList.contains('bi-plus-circle')).toBe(true);
    expect(button!.getAttribute('title')).toBe('Agregar');
    expect(actionButton(fixture, 'Editar')).toBeNull();
    expect(firstColumnButtons(fixture)).toHaveLength(1);
    fixture.componentInstance.form.patchValue({ committeeDate: '2024-07-01' });
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    click(fixture, button!);
    expect(navigate).toHaveBeenCalledExactlyOnceWith(
      ['/regulation/permanence-committee/edit'],
      {
        queryParams: {
          period: '2024B',
          entryYear: '',
          career: '',
          requestCode: 'S1',
          studentCode: 'A1',
          name: 'ANA PÉREZ',
          causalPeriod: '2024B',
          mode: 'add',
          committeeDate: '2024-07-01',
        },
      },
    );
    http.expectNone(BASE + '/save');
  });

  it('muestra Editar en las filas confirmadas y navega con el modo edit y la fecha del filtro', async () => {
    const fixture = await ready({ ...REPORT, rows: [EVALUATED_ROW] }, true);
    const button = actionButton(fixture, 'Editar');
    expect(button).not.toBeNull();
    expect(button!.textContent?.trim()).toBe('');
    expect(button!.querySelector('i')?.classList.contains('bi-pencil-square')).toBe(true);
    expect(button!.getAttribute('title')).toBe('Editar');
    expect(actionButton(fixture, 'Agregar')).toBeNull();
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    click(fixture, button!);
    expect(navigate).toHaveBeenCalledExactlyOnceWith(
      ['/regulation/permanence-committee/edit'],
      {
        queryParams: {
          period: '2024B',
          entryYear: '',
          career: '',
          requestCode: 'S1',
          studentCode: 'A1',
          name: 'ANA PÉREZ',
          causalPeriod: '2024B',
          mode: 'edit',
          committeeDate: today(),
        },
      },
    );
    http.expectNone(BASE + '/save');
  });

  it('exporta el Excel con los filtros vigentes y el nombre indicado por el servidor', async () => {
    const fixture = await ready();
    fixture.componentInstance.form.patchValue({
      period: '2024A', entryYear: '2019', career: 'CA',
    });
    const button = fixture.nativeElement
      .querySelector('[data-action="export"]') as HTMLButtonElement;
    expect(button.classList.contains('btn-create')).toBe(true);
    click(fixture, button);
    expect(button.disabled).toBe(true);
    const request = http.expectOne(req => req.url === BASE + '/export');
    expect(request.request.method).toBe('GET');
    expect(request.request.responseType).toBe('blob');
    expect(request.request.params.get('period')).toBe('2024A');
    expect(request.request.params.get('entryYear')).toBe('2019');
    expect(request.request.params.get('career')).toBe('CA');
    request.flush(new Blob(['xlsx']), {
      headers: { 'Content-Disposition': 'attachment; filename="ComitePermanencia.xlsx"' },
    });
    await fixture.whenStable();
    fixture.detectChanges();
    expect(downloads[0].download).toBe('ComitePermanencia.xlsx');
    expect(createUrl).toHaveBeenCalledTimes(1);
    expect(revokeUrl).toHaveBeenCalledWith('blob:permanence');
    expect(button.disabled).toBe(false);
  });

  it('usa el nombre legacy con el período cuando el servidor no indica nombre', async () => {
    const fixture = await ready();
    click(fixture, fixture.nativeElement.querySelector('[data-action="export"]') as HTMLElement);
    http.expectOne(req => req.url === BASE + '/export').flush(new Blob(['xlsx']));
    await fixture.whenStable();
    expect(downloads[0].download).toBe('evaluacion_comite_permanencia_2024B.xlsx');
  });

  it('avisa cuando no se pudo exportar el informe', async () => {
    const fixture = await ready();
    click(fixture, fixture.nativeElement.querySelector('[data-action="export"]') as HTMLElement);
    http.expectOne(req => req.url === BASE + '/export')
      .flush(new Blob(['private']), { status: 503, statusText: 'private' });
    await fixture.whenStable();
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    expect(root.textContent).toContain('No se pudo exportar el informe.');
    expect(root.textContent).not.toContain('private');
    expect(downloads).toHaveLength(0);
  });

  it('sanitiza un informe fallido sin tabla ni acciones', async () => {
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
  });

  it('avisa cuando no se pudieron cargar los filtros y no consulta el informe', async () => {
    const fixture = render();
    http.expectOne(BASE + '/filters').flush('private', { status: 503, statusText: 'private' });
    await fixture.whenStable();
    fixture.detectChanges();
    http.expectNone(BASE + '/report');
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelector('[role="alert"]')?.textContent)
      .toContain('No se pudieron cargar los filtros.');
    expect(root.textContent).not.toContain('private');
    expect(root.querySelector('app-table')).toBeNull();
  });

  it('muestra la resolución y la autoridad como texto sin selects ni decoradores inline', async () => {
    const fixture = await ready({ ...REPORT, rows: [ROW, EVALUATED_ROW] }, true);
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelectorAll('app-table tbody select')).toHaveLength(0);
    expect(root.querySelectorAll('app-table tbody input')).toHaveLength(0);
    expect(root.querySelector('app-table tbody select[data-select="resolution"]')).toBeNull();
    expect(root.textContent).toContain('APROBADA');
    expect(root.textContent).toContain('Comité I');
    const keys = internals(fixture).columns().map(column => column.key);
    expect(keys).toEqual([
      'rowAction', 'reportLink', 'name', 'approvedCredits', 'failedCredits', 'weightedAverage',
      'relativePosition', 'fr', 'resolution', 'authority', 'observation', 'updatedAt',
    ]);
    expect(root.textContent).toContain('Total: 2');
  });

  it('ya no muestra el checkbox de selección ni el botón Grabar', async () => {
    const fixture = await ready({ ...REPORT, rows: [ROW, ROW2] }, true);
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelectorAll('app-table input[type="checkbox"]')).toHaveLength(0);
    expect([...root.querySelectorAll('app-table thead th')]
      .map(header => header.textContent?.trim())).not.toContain('Seleccionar');
    expect([...root.querySelectorAll('app-table thead th')]
      .map(header => header.textContent?.trim())).not.toContain('Acción');
    expect(root.querySelector('[data-action="save"]')).toBeNull();
    expect(root.querySelector('[data-save-message]')).toBeNull();
    expect(root.textContent).not.toContain('Grabar');
    expect(internals(fixture).rows().map(row => row.confirmed)).toEqual([false, false]);
    http.expectNone(BASE + '/save');
  });

  it('conserva la evaluación como texto y sin acciones sin permiso de edición', async () => {
    const fixture = await ready({ ...REPORT, rows: [EVALUATED_ROW] }, false);
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelectorAll('app-table tbody select')).toHaveLength(0);
    expect(root.querySelectorAll('app-table input[type="checkbox"]')).toHaveLength(0);
    expect(firstColumnButtons(fixture)).toHaveLength(0);
    expect(root.querySelector('[data-action="save"]')).toBeNull();
    expect(root.querySelector('app-table thead th')?.textContent?.trim()).toBe('Acciones');
    expect(root.textContent).toContain('APROBADA');
    expect(root.textContent).toContain('Comité I');
    expect(root.textContent).not.toContain('DENEGADA');
  });
});
