import { TestBed, ComponentFixture } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { NavigationService } from '../../core/navigation/navigation-service';
import { AuthService } from '../../core/auth/auth-service';
import { NotificationService } from '../../core/services/notification-service';
import { CausalElimination } from './causal-elimination';

const BASE = '/api/reports/regulation/causal-elimination';
const FILTERS = {
  success: true,
  data: {
    periods: [
      { value: '2024B', text: '2024 Segundo Semestre' },
      { value: '2024A', text: '2024 Primer Semestre' },
    ],
  },
};
const ROW = {
  studentCode: 'A1',
  name: 'ANA PÉREZ',
  career: 'Ingeniería Comercial',
  situation: 'EN CAUSAL DE ELIMINACION',
  confirmed: false,
  responsible: '',
  confirmedAt: '',
  aproboMenosUdPrimerSem: true,
  aproboMenosUdSemNormal: false,
  aproboMenosUdNuevasSemestre: false,
  aproboMenosUdSemVerano: false,
  reprobo2Vez: false,
  reprobo3Vez: false,
  reprobo4Vez: false,
  reproboMas100Ud: false,
  ausencia: false,
  masDe8Anios: false,
};
const CONFIRMED_ROW = {
  ...ROW,
  confirmed: true,
  responsible: 'jdoe',
  confirmedAt: '2024-03-05 10:00',
  reprobo2Vez: true,
};
const REPORT = { period: '2024B', rows: [ROW] };
const MESSAGE = 'Se guardó la revisión de causales para el alumno A1.';
const HEADERS = [
  'Código', 'Nombre', 'Carrera', 'Situación',
  'Ud 1er Sem.', 'Ud Sem. Normal', 'Ud Nuevas Sem. Normal', 'Ud Sem. Verano',
  'Rep. 2a Vez', 'Rep. 3a Vez', 'Rep. 4a Vez', 'Más de 100 Ud Rep.', 'Ausencia', 'Más de 8 Años',
  'Acciones', 'Responsable', 'Fecha Confirmación',
];
const CAUSAL_KEYS = [
  'aproboMenosUdPrimerSem', 'aproboMenosUdSemNormal', 'aproboMenosUdNuevasSemestre',
  'aproboMenosUdSemVerano', 'reprobo2Vez', 'reprobo3Vez', 'reprobo4Vez', 'reproboMas100Ud',
  'ausencia', 'masDe8Anios',
];

function emptyCausals(): Record<string, boolean> {
  return Object.fromEntries(CAUSAL_KEYS.map(key => [key, false]));
}

describe('Causal de eliminación', () => {
  let http: HttpTestingController;
  let studentDetailUrl: ReturnType<typeof vi.fn>;
  let hasPermission: ReturnType<typeof vi.fn>;
  let showSuccess: ReturnType<typeof vi.fn>;
  let confirmDialog: ReturnType<typeof vi.fn>;

  beforeEach(() => {
    studentDetailUrl = vi.fn((code: string, section: string) =>
      `https://sad.example.test/alumnos/students/detail/${code}/${section}`);
    hasPermission = vi.fn(() => false);
    showSuccess = vi.fn();
    confirmDialog = vi.fn(() => Promise.resolve({ isConfirmed: true }));
    TestBed.configureTestingModule({
      imports: [CausalElimination],
      providers: [
        provideHttpClient(), provideHttpClientTesting(),
        { provide: NavigationService, useValue: { studentDetailUrl } },
        { provide: AuthService, useValue: { hasPermission } },
        { provide: NotificationService, useValue: { showSuccess, confirm: confirmDialog } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
  });
  afterEach(() => { http.verify(); TestBed.resetTestingModule(); });

  function render(): ComponentFixture<CausalElimination> {
    const fixture = TestBed.createComponent(CausalElimination);
    fixture.detectChanges();
    return fixture;
  }

  async function ready(
    report: object = REPORT, permission = false,
  ): Promise<ComponentFixture<CausalElimination>> {
    hasPermission.mockReturnValue(permission);
    const fixture = render();
    http.expectOne(BASE + '/filters').flush(FILTERS);
    http.expectOne(req => req.url === BASE + '/report')
      .flush({ success: true, message: null, data: report });
    await fixture.whenStable();
    fixture.detectChanges();
    return fixture;
  }

  function button(fixture: ComponentFixture<CausalElimination>, label: string): HTMLButtonElement {
    const buttons = [...fixture.nativeElement.querySelectorAll('app-table tbody button')]
      .map(element => element as HTMLButtonElement);
    const found = buttons.find(candidate => candidate.textContent?.trim() === label
      || candidate.getAttribute('aria-label') === label);
    expect(found).toBeDefined();
    return found!;
  }

  function modal(fixture: ComponentFixture<CausalElimination>): HTMLElement | null {
    return fixture.nativeElement.querySelector('[role="dialog"]') as HTMLElement | null;
  }

  function click(fixture: ComponentFixture<CausalElimination>, element: HTMLElement | null): void {
    expect(element).not.toBeNull();
    element!.click();
    fixture.detectChanges();
  }

  function checkbox(container: HTMLElement, key: string): HTMLInputElement {
    return container.querySelector(`#causal-${key}`) as HTMLInputElement;
  }

  function toggle(container: HTMLElement, key: string, checked: boolean): void {
    const input = checkbox(container, key);
    input.checked = checked;
    input.dispatchEvent(new Event('change'));
  }

  it('carga los períodos una sola vez y consulta el informe del primer período al entrar', async () => {
    const fixture = render();
    const filters = http.expectOne(BASE + '/filters');
    expect(filters.request.method).toBe('GET');
    filters.flush(FILTERS);
    const report = http.expectOne(req => req.url === BASE + '/report');
    expect(report.request.method).toBe('GET');
    expect(report.request.params.keys()).toEqual(['period']);
    expect(report.request.params.get('period')).toBe('2024B');
    report.flush({ success: true, message: null, data: REPORT });
    await fixture.whenStable();
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelector('h1')?.textContent?.trim()).toContain('Causal de eliminación');
    expect(root.querySelectorAll('ng-select[data-filter="period"]')).toHaveLength(1);
    expect(fixture.componentInstance.form.getRawValue()).toEqual({ period: '2024B' });
    expect(root.textContent).toContain('2024 Segundo Semestre');
    http.expectNone(BASE + '/filters');
    http.expectNone(BASE + '/report');
  });

  it('muestra las diecisiete columnas legacy con los datos del informe', async () => {
    const fixture = await ready();
    const root: HTMLElement = fixture.nativeElement;
    expect([...root.querySelectorAll('app-table thead th')]
      .map(header => header.textContent?.trim())).toEqual(HEADERS);
    expect(root.querySelectorAll('app-table tbody tr')).toHaveLength(1);
    expect(root.querySelector('app-table table')?.getAttribute('aria-busy')).toBe('false');
    expect(root.textContent).toContain('ANA PÉREZ');
    expect(root.textContent).toContain('Ingeniería Comercial');
    expect(root.textContent).toContain('EN CAUSAL DE ELIMINACION');
    expect(root.textContent).toContain('Total: 1');
    expect(root.querySelector('app-search')).not.toBeNull();
    expect(root.querySelector('[data-abbreviations]')?.textContent)
      .toContain('Ud 1er Sem.');
    expect(root.querySelector('[data-abbreviations]')?.textContent)
      .toContain('Más de 8 Años');
    expect(root.querySelectorAll('app-table tbody .table-icon-success')).toHaveLength(1);
    expect(root.querySelectorAll('app-table tbody button[aria-label="Confirmar"]')).toHaveLength(1);
    expect(root.querySelectorAll('app-table tbody button[aria-label="No Confirmar"]')).toHaveLength(1);
    http.expectNone(BASE + '/confirm');
  });

  it('muestra las causales confirmadas con su ícono y el estado en acciones', async () => {
    const fixture = await ready({ ...REPORT, rows: [CONFIRMED_ROW] });
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelectorAll('app-table tbody .table-icon-success')).toHaveLength(2);
    expect(root.textContent).toContain('CONFIRMADO');
    expect(root.textContent).toContain('jdoe');
    expect(root.textContent).toContain('2024-03-05 10:00');
    expect(root.querySelectorAll('app-table tbody button[aria-label="Confirmar"]')).toHaveLength(0);
    expect(root.querySelectorAll('app-table tbody button[aria-label="No Confirmar"]')).toHaveLength(0);
  });

  it('enlaza el código con el informe académico de la comisión de la ficha nueva', async () => {
    const fixture = await ready();
    const link = fixture.nativeElement.querySelector('app-table tbody td a') as HTMLAnchorElement;
    expect(studentDetailUrl).toHaveBeenCalledTimes(1);
    expect(studentDetailUrl).toHaveBeenCalledWith('A1', 'grade-reports/commission-academic-report');
    expect(link.textContent?.trim()).toBe('A1');
    expect(link.getAttribute('href')).toBe(
      'https://sad.example.test/alumnos/students/detail/A1/grade-reports/commission-academic-report');
  });

  it('vuelve a consultar el informe del período elegido al buscar', async () => {
    const fixture = await ready();
    fixture.componentInstance.form.controls.period.setValue('2024A');
    fixture.nativeElement.querySelector('form[data-filter-form]')!
      .dispatchEvent(new Event('submit'));
    const request = http.expectOne(req => req.url === BASE + '/report');
    expect(request.request.params.get('period')).toBe('2024A');
    request.flush({ success: true, message: null, data: { ...REPORT, period: '2024A', rows: [] } });
    await fixture.whenStable();
    fixture.detectChanges();
    http.expectNone(BASE + '/filters');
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

  it('abre el modal de confirmación precargado con las causales detectadas', async () => {
    const fixture = await ready();
    click(fixture, button(fixture, 'Confirmar'));
    const dialog = modal(fixture);
    expect(dialog).not.toBeNull();
    expect(dialog!.getAttribute('aria-modal')).toBe('true');
    expect(dialog!.textContent).toContain('ANA PÉREZ (A1)');
    expect(dialog!.textContent).toContain('2024B');
    expect(dialog!.querySelectorAll('input[type="checkbox"]')).toHaveLength(10);
    expect(checkbox(dialog!, 'aproboMenosUdPrimerSem').checked).toBe(true);
    expect(checkbox(dialog!, 'ausencia').checked).toBe(false);
    http.expectNone(BASE + '/confirm');
  });

  it('confirma la revisión desde el modal, actualiza la fila y muestra el mensaje del servidor', async () => {
    const fixture = await ready();
    click(fixture, button(fixture, 'Confirmar'));
    const dialog = modal(fixture)!;
    toggle(dialog, 'ausencia', true);
    click(fixture, dialog.querySelector('[data-action="save"]') as HTMLElement);
    const request = http.expectOne(BASE + '/confirm');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      studentCode: 'A1', period: '2024B', mode: 'confirm',
      ...emptyCausals(), aproboMenosUdPrimerSem: true, ausencia: true,
    });
    request.flush({ success: true, message: null, data: { emailSent: true, message: MESSAGE } });
    await fixture.whenStable();
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    expect(showSuccess).toHaveBeenCalledExactlyOnceWith('Causal de eliminación', MESSAGE);
    expect(modal(fixture)).toBeNull();
    expect(root.textContent).toContain('CONFIRMADO');
    expect(root.querySelectorAll('app-table tbody button[aria-label="Confirmar"]')).toHaveLength(0);
    expect(root.querySelectorAll('app-table tbody .table-icon-success')).toHaveLength(2);
  });

  it('informa el estado del correo cuando el servidor no pudo enviar la notificación', async () => {
    const fixture = await ready();
    click(fixture, button(fixture, 'Confirmar'));
    click(fixture, modal(fixture)!.querySelector('[data-action="save"]') as HTMLElement);
    http.expectOne(BASE + '/confirm').flush({
      success: true, message: null,
      data: {
        emailSent: false,
        message: 'La revisión de causales fue guardada, pero no fue posible enviar la notificación: SMTP',
      },
    });
    await fixture.whenStable();
    expect(showSuccess).toHaveBeenCalledExactlyOnceWith('Causal de eliminación',
      'La revisión de causales fue guardada, pero no fue posible enviar la notificación: SMTP');
  });

  it('no confirma sin causal tras aceptar el diálogo de confirmación', async () => {
    const fixture = await ready();
    click(fixture, button(fixture, 'No Confirmar'));
    expect(confirmDialog).toHaveBeenCalledTimes(1);
    await fixture.whenStable();
    const request = http.expectOne(BASE + '/confirm');
    expect(request.request.body).toEqual({
      studentCode: 'A1', period: '2024B', mode: 'no-confirm', ...emptyCausals(),
    });
    request.flush({ success: true, message: null, data: { emailSent: false, message: MESSAGE } });
    await fixture.whenStable();
    fixture.detectChanges();
    expect(showSuccess).toHaveBeenCalledExactlyOnceWith('Causal de eliminación', MESSAGE);
    expect(fixture.nativeElement.textContent).toContain('CONFIRMADO SIN CAUSAL');
  });

  it('no envía nada si el usuario cancela el diálogo de no confirmar', async () => {
    confirmDialog.mockReturnValue(Promise.resolve({ isConfirmed: false }));
    const fixture = await ready();
    click(fixture, button(fixture, 'No Confirmar'));
    await fixture.whenStable();
    fixture.detectChanges();
    http.expectNone(BASE + '/confirm');
    expect(showSuccess).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).not.toContain('CONFIRMADO');
  });

  it('edita una confirmación existente con el permiso de edición', async () => {
    const fixture = await ready({ ...REPORT, rows: [CONFIRMED_ROW] }, true);
    click(fixture, button(fixture, 'Editar confirmación causal'));
    const dialog = modal(fixture)!;
    expect(dialog.textContent).toContain('Editar confirmación de causal');
    expect(checkbox(dialog, 'aproboMenosUdPrimerSem').checked).toBe(true);
    expect(checkbox(dialog, 'reprobo2Vez').checked).toBe(true);
    toggle(dialog, 'reprobo2Vez', false);
    toggle(dialog, 'masDe8Anios', true);
    click(fixture, dialog.querySelector('[data-action="save"]') as HTMLElement);
    const request = http.expectOne(BASE + '/confirm');
    expect(request.request.body).toEqual({
      studentCode: 'A1', period: '2024B', mode: 'edit',
      ...emptyCausals(), aproboMenosUdPrimerSem: true, masDe8Anios: true,
    });
    request.flush({
      success: true, message: null,
      data: {
        emailSent: false,
        message: 'Se actualizó la confirmación de causales para el alumno ANA PÉREZ (A1).',
      },
    });
    await fixture.whenStable();
    fixture.detectChanges();
    expect(showSuccess).toHaveBeenCalledExactlyOnceWith('Causal de eliminación',
      'Se actualizó la confirmación de causales para el alumno ANA PÉREZ (A1).');
    expect(modal(fixture)).toBeNull();
    expect(fixture.nativeElement.textContent).toContain('CONFIRMADO');
  });

  it('no permite guardar una edición sin causales', async () => {
    const fixture = await ready({ ...REPORT, rows: [CONFIRMED_ROW] }, true);
    click(fixture, button(fixture, 'Editar confirmación causal'));
    const dialog = modal(fixture)!;
    for (const key of CAUSAL_KEYS) toggle(dialog, key, false);
    click(fixture, dialog.querySelector('[data-action="save"]') as HTMLElement);
    http.expectNone(BASE + '/confirm');
    expect(modal(fixture)!.querySelector('[role="alert"]')?.textContent)
      .toContain('Debe seleccionar al menos una causal o utilizar No Confirmar.');
    expect(showSuccess).not.toHaveBeenCalled();
  });

  it('oculta la edición y muestra el estado cuando falta el permiso de edición', async () => {
    const fixture = await ready({ ...REPORT, rows: [CONFIRMED_ROW] }, false);
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelectorAll('app-table tbody button[aria-label="Editar confirmación causal"]'))
      .toHaveLength(0);
    expect(root.textContent).toContain('CONFIRMADO');
    expect(hasPermission).toHaveBeenCalledWith('REPORT_EDIT_CAUSAL_CONFIRMATION');
  });

  it('cierra el modal sin guardar al cancelar', async () => {
    const fixture = await ready();
    click(fixture, button(fixture, 'Confirmar'));
    click(fixture, modal(fixture)!.querySelector('[data-action="cancel"]') as HTMLElement);
    expect(modal(fixture)).toBeNull();
    http.expectNone(BASE + '/confirm');
  });

  it('usa el mensaje legacy cuando no hay registros', async () => {
    const fixture = await ready({ ...REPORT, rows: [] });
    const root: HTMLElement = fixture.nativeElement;
    expect(root.textContent).toContain('No existen registros para los períodos seleccionados.');
    expect(root.textContent).toContain('Total: 0');
    expect(studentDetailUrl).not.toHaveBeenCalled();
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
    expect(studentDetailUrl).not.toHaveBeenCalled();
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

  it('avisa cuando el servidor rechaza la confirmación', async () => {
    const fixture = await ready();
    click(fixture, button(fixture, 'Confirmar'));
    click(fixture, modal(fixture)!.querySelector('[data-action="save"]') as HTMLElement);
    http.expectOne(BASE + '/confirm').flush({ success: false, message: null, data: null });
    await fixture.whenStable();
    fixture.detectChanges();
    expect(modal(fixture)!.querySelector('[role="alert"]')?.textContent)
      .toContain('No fue posible guardar la revisión de causales.');
    expect(showSuccess).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).not.toContain('CONFIRMADO');
  });
});
