import { TestBed, ComponentFixture } from '@angular/core/testing';
import { FormControl, FormGroup } from '@angular/forms';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ActivatedRoute, provideRouter, Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth-service';
import { NavigationService } from '../../core/navigation/navigation-service';
import { NotificationService } from '../../core/services/notification-service';
import { PermanenceCommitteeEdit } from './permanence-committee-edit';

const BASE = '/api/reports/regulation/permanence-committee';
const LIST_ROUTE = '/regulation/permanence-committee';
const SAVE_MESSAGE = 'Se guardó la evaluación del comité de permanencia.';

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
  resolution: 'APROBADA',
  authority: 'Comité I',
  firstName: 'ANA',
  gender: 'F',
  committeeDate: '2024-06-12',
  observation: 'Cumple requisitos.',
  observationAudit: '',
  updatedAt: '2024-06-13 10:00',
};
const ENTRY = { ...ROW, confirmed: true };

function today(): string {
  const now = new Date();
  const month = String(now.getMonth() + 1).padStart(2, '0');
  const day = String(now.getDate()).padStart(2, '0');
  return `${now.getFullYear()}-${month}-${day}`;
}

interface EditView {
  form: FormGroup<{
    resolution: FormControl<string>;
    authority: FormControl<string>;
    committeeDate: FormControl<string>;
  }>;
  authorities: () => readonly string[];
}

function view(fixture: ComponentFixture<PermanenceCommitteeEdit>): EditView {
  return fixture.componentInstance as unknown as EditView;
}

describe('Evaluar Comité de Permanencia (edición)', () => {
  let http: HttpTestingController;
  let router: Router;
  let hasPermission: ReturnType<typeof vi.fn>;
  let showSuccess: ReturnType<typeof vi.fn>;
  let showError: ReturnType<typeof vi.fn>;
  let confirm: ReturnType<typeof vi.fn>;
  let studentDetailUrl: ReturnType<typeof vi.fn>;
  let params: Record<string, string>;

  const defaults = (): Record<string, string> => ({
    period: '2024B',
    entryYear: '',
    career: '',
    requestCode: 'S1',
    studentCode: 'A1',
    causalPeriod: '2024B',
    mode: 'edit',
    committeeDate: '2024-07-01',
  });

  beforeEach(() => {
    hasPermission = vi.fn(() => true);
    showSuccess = vi.fn();
    showError = vi.fn();
    confirm = vi.fn().mockResolvedValue({ isConfirmed: true });
    studentDetailUrl = vi.fn((code: string, section: string) => code
      ? `https://alumnos.example/students/detail/${code}/${section}` : null);
    params = defaults();
    TestBed.configureTestingModule({
      imports: [PermanenceCommitteeEdit],
      providers: [
        provideHttpClient(), provideHttpClientTesting(), provideRouter([]),
        { provide: AuthService, useValue: { hasPermission } },
        { provide: NotificationService, useValue: { showSuccess, showError, confirm } },
        { provide: NavigationService, useValue: { studentDetailUrl } },
        {
          provide: ActivatedRoute,
          useValue: { get snapshot() { return { queryParamMap: { get: (key: string) => params[key] ?? null } }; } },
        },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
  });
  afterEach(() => {
    http.verify();
    vi.restoreAllMocks();
    TestBed.resetTestingModule();
  });

  async function load(
    entry: object = ENTRY, permission = true,
  ): Promise<ComponentFixture<PermanenceCommitteeEdit>> {
    hasPermission.mockReturnValue(permission);
    const fixture = TestBed.createComponent(PermanenceCommitteeEdit);
    fixture.detectChanges();
    if (params['mode'] === 'add') {
      http.expectNone(req => req.url === BASE + '/entry' || req.url === BASE + '/report');
      await fixture.whenStable();
      fixture.detectChanges();
      return fixture;
    }
    const request = http.expectOne(req => req.url === BASE + '/entry');
    expect(request.request.method).toBe('GET');
    expect(request.request.params.get('studentCode')).toBe(params['studentCode'] ?? 'A1');
    expect(request.request.params.get('requestCode')).toBe(params['requestCode'] ?? 'S1');
    expect(request.request.params.get('causalPeriod')).toBe(params['causalPeriod'] ?? '2024B');
    request.flush({ success: true, message: null, data: entry });
    await fixture.whenStable();
    fixture.detectChanges();
    return fixture;
  }

  function field(
    fixture: ComponentFixture<PermanenceCommitteeEdit>, selector: string,
  ): HTMLInputElement | HTMLTextAreaElement {
    const element = fixture.nativeElement.querySelector(selector);
    expect(element).not.toBeNull();
    return element as HTMLInputElement | HTMLTextAreaElement;
  }

  function click(fixture: ComponentFixture<PermanenceCommitteeEdit>, selector: string): void {
    const element = fixture.nativeElement.querySelector(selector) as HTMLElement | null;
    expect(element).not.toBeNull();
    element!.click();
    fixture.detectChanges();
  }

  it('carga el informe con los filtros recibidos y precarga la evaluación', async () => {
    const fixture = await load();
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelector('h1')?.textContent?.trim()).toContain('Editar');
    expect(root.textContent).toContain('ANA PÉREZ');
    expect(root.textContent).toContain('A1');
    expect(view(fixture).form.getRawValue()).toEqual({
      resolution: 'APROBADA',
      authority: 'Comité I',
      committeeDate: '2024-06-12',
    });
    http.expectNone(BASE + '/filters');
  });

  it('titula Agregar en modo agregar y usa la fecha de registro de los filtros', async () => {
    params['mode'] = 'add';
    const fixture = await load();
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelector('h1')?.textContent?.trim()).toContain('Agregar');
    expect(root.querySelector('[data-edit-form]')).not.toBeNull();
    expect(view(fixture).form.controls.committeeDate.value).toBe('2024-07-01');
    expect(view(fixture).form.controls.resolution.value).toBe('APROBADA');
    expect(view(fixture).form.controls.authority.value).toBe('Comité Inglés');
    const date = field(fixture, 'input[data-field="committeeDate"]') as HTMLInputElement;
    expect(date.value).toBe('2024-07-01');
    expect(date.readOnly).toBe(true);
    expect(date.getAttribute('aria-readonly')).toBe('true');
    expect(root.querySelector('ng-select[data-field="resolution"]')).not.toBeNull();
    expect(root.querySelector('ng-select[data-field="authority"]')).not.toBeNull();
  });

  it('usa la fecha de hoy en modo agregar cuando los filtros no traen fecha', async () => {
    params['mode'] = 'add';
    delete params['committeeDate'];
    const fixture = await load();
    expect(view(fixture).form.controls.committeeDate.value).toBe(today());
  });

  it('titula Editar en modo edición', async () => {
    params['mode'] = 'edit';
    const fixture = await load();
    expect(fixture.nativeElement.querySelector('h1')?.textContent?.trim()).toContain('Editar');
  });

  it('usa la fecha registrada en la fila, no la de los filtros, en modo edición', async () => {
    const fixture = await load();
    expect(view(fixture).form.controls.committeeDate.value).toBe('2024-06-12');
    expect(field(fixture, 'input[data-field="committeeDate"]').getAttribute('type')).toBe('date');
  });

  it('muestra la fecha del comité como solo lectura en un campo flotante', async () => {
    const fixture = await load();
    const date = field(fixture, 'input[data-field="committeeDate"]') as HTMLInputElement;
    expect(date.type).toBe('date');
    expect(date.readOnly).toBe(true);
    expect(date.getAttribute('aria-readonly')).toBe('true');
    expect(date.value).toBe('2024-06-12');
    const wrapper = date.closest('.form-floating');
    expect(wrapper).not.toBeNull();
    const label = wrapper?.querySelector('label');
    expect(label?.textContent?.trim()).toBe('Fecha Comité');
    expect(label?.getAttribute('for')).toBe('permanence-date');
  });

  it('enlaza al alumno con su detalle en SADAlumnos', async () => {
    const fixture = await load();
    const link = fixture.nativeElement.querySelector('a[data-student-link]') as HTMLAnchorElement;
    expect(link).not.toBeNull();
    expect(link.getAttribute('href')).toBe(
      'https://alumnos.example/students/detail/A1/grade-reports/commission-academic-report');
    expect(link.getAttribute('target')).toBe('_blank');
    expect(link.getAttribute('rel')).toBe('noopener noreferrer');
    expect(link.textContent?.trim()).toBe('Ver informe académico');
    expect(studentDetailUrl).toHaveBeenCalledWith(
      'A1', 'grade-reports/commission-academic-report');
  });

  it('usa los botones del sitio alineados a la derecha en la evaluación', async () => {
    const fixture = await load();
    const form = fixture.nativeElement.querySelector('form[data-edit-form]') as HTMLElement;
    const cancel = form.querySelector('[data-action="cancel"]') as HTMLButtonElement;
    const save = form.querySelector('[data-action="save"]') as HTMLButtonElement;
    expect(cancel).not.toBeNull();
    expect(save).not.toBeNull();
    expect(cancel.classList.contains('btn-clear')).toBe(true);
    expect(save.classList.contains('btn-create')).toBe(true);
    const actions = cancel.parentElement as HTMLElement;
    expect(actions).toBe(save.parentElement);
    expect(actions.classList.contains('justify-content-end')).toBe(true);
    expect([...actions.querySelectorAll('button')].map(button => button.dataset['action']))
      .toEqual(['cancel', 'save']);
  });

  it('usa la fecha guardada de la fila cuando los filtros no traen fecha', async () => {
    delete params['committeeDate'];
    const fixture = await load();
    expect(view(fixture).form.controls.committeeDate.value).toBe('2024-06-12');
  });

  it('usa la fecha de hoy cuando la fila no tiene fecha de comité', async () => {
    delete params['committeeDate'];
    const fixture = await load({ ...ENTRY, committeeDate: '' });
    expect(view(fixture).form.controls.committeeDate.value).toBe(today());
  });

  it('carga la evaluación por el triplete alumno/período/solicitud', async () => {
    params['requestCode'] = 'S9';
    const fixture = await load();
    expect(fixture.nativeElement.querySelector('[role="alert"]')).toBeNull();
  });

  it('avisa cuando la carga mínima de la evaluación falla', async () => {
    hasPermission.mockReturnValue(true);
    const fixture = TestBed.createComponent(PermanenceCommitteeEdit);
    fixture.detectChanges();
    http.expectOne(req => req.url === BASE + '/entry')
      .flush({ success: false, data: null });
    await fixture.whenStable();
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelector('[role="alert"]')?.textContent).toContain('No se pudo cargar el informe.');
    expect(root.querySelector('form[data-edit-form]')).toBeNull();
    http.expectNone(BASE + '/save');
  });

  it('avisa cuando no se pudo cargar el informe', async () => {
    hasPermission.mockReturnValue(true);
    const fixture = TestBed.createComponent(PermanenceCommitteeEdit);
    fixture.detectChanges();
    http.expectOne(req => req.url === BASE + '/entry')
      .flush('private', { status: 503, statusText: 'private' });
    await fixture.whenStable();
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelector('[role="alert"]')?.textContent).toContain('No se pudo cargar el informe.');
    expect(root.textContent).not.toContain('private');
  });

  it('oculta la evaluación cuando falta el permiso de edición', async () => {
    hasPermission.mockReturnValue(false);
    const fixture = TestBed.createComponent(PermanenceCommitteeEdit);
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
    http.expectNone(BASE + '/entry');
    expect(hasPermission).toHaveBeenCalledWith('REPORT_EDIT_PERMANENCE_COMMITTEE');
    expect(fixture.nativeElement.querySelector('[role="alert"]')?.textContent)
      .toContain('No tiene permiso para evaluar el comité de permanencia.');
  });

  it('guarda una sola evaluación con la fecha original en formato legacy y vuelve al listado', async () => {
    const fixture = await load();
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    click(fixture, '[data-action="save"]');
    const request = http.expectOne(BASE + '/save');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      items: [{
        codSolicitud: 'S1',
        codAlumno: 'A1',
        periodoCausal: '2024B',
        fechaComite: '20240612',
        resolucion: 'APROBADA',
        autoridad: 'Comité I',
        observacion: 'Cumple requisitos.',
      }],
    });
    http.expectNone(BASE + '/observation');
    request.flush({
      success: true,
      data: { saved: 1, observations: 1, duplicates: 0, emptyObservations: 0 },
    });
    await fixture.whenStable();
    fixture.detectChanges();
    expect(showSuccess).toHaveBeenCalledExactlyOnceWith(
      'Evaluación Comité de Permanencia', SAVE_MESSAGE);
    expect(navigate).toHaveBeenCalledExactlyOnceWith([LIST_ROUTE]);
  });

  it('usa el período causal de los filtros cuando la fila no lo trae', async () => {
    const fixture = await load({ ...ENTRY, causalPeriod: '' });
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    click(fixture, '[data-action="save"]');
    const request = http.expectOne(BASE + '/save');
    expect((request.request.body as { items: { periodoCausal: string }[] })
      .items[0].periodoCausal).toBe('2024B');
    request.flush({ success: true, data: { saved: 1 } });
    await fixture.whenStable();
  });

  it('ofrece las autoridades del legacy según la resolución elegida', async () => {
    const fixture = await load();
    expect(view(fixture).authorities())
      .toEqual(['Comité Inglés', 'Comité I', 'Comité II', 'Comité III']);
    view(fixture).form.controls.resolution.setValue('DENEGADA');
    fixture.detectChanges();
    expect(view(fixture).authorities()).toEqual(['Comité III']);
    expect(view(fixture).form.controls.authority.value).toBe('Comité III');
    view(fixture).form.controls.authority.setValue('Comité II');
    view(fixture).form.controls.resolution.setValue('DENEGADA');
    fixture.detectChanges();
    expect(view(fixture).form.controls.authority.value).toBe('Comité III');
  });

  it('guarda la resolución denegada con la autoridad del comité', async () => {
    const fixture = await load();
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    view(fixture).form.controls.resolution.setValue('DENEGADA');
    fixture.detectChanges();
    click(fixture, '[data-action="save"]');
    const request = http.expectOne(BASE + '/save');
    expect((request.request.body as { items: object[] }).items).toEqual([{
      codSolicitud: 'S1',
      codAlumno: 'A1',
      periodoCausal: '2024B',
      fechaComite: '20240612',
      resolucion: 'DENEGADA',
      autoridad: 'Comité III',
      observacion: 'Cumple requisitos.',
    }]);
    request.flush({ success: true, data: { saved: 1 } });
    await fixture.whenStable();
  });

  it('no guarda sin fecha de comité', async () => {
    const fixture = await load();
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    view(fixture).form.controls.committeeDate.setValue('');
    fixture.detectChanges();
    click(fixture, '[data-action="save"]');
    http.expectNone(BASE + '/save');
    expect(fixture.nativeElement.querySelector('[role="alert"]')?.textContent)
      .toContain('Debe seleccionar la resolución, la autoridad y la fecha del comité.');
    expect(showSuccess).not.toHaveBeenCalled();
    expect(navigate).not.toHaveBeenCalled();
  });

  it('avisa cuando el servidor rechaza la evaluación sin volver al listado', async () => {
    const fixture = await load();
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    click(fixture, '[data-action="save"]');
    http.expectOne(BASE + '/save').flush('private', { status: 503, statusText: 'private' });
    await fixture.whenStable();
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelector('[role="alert"]')?.textContent)
      .toContain('No fue posible guardar la evaluación del comité.');
    expect(root.textContent).not.toContain('private');
    expect(showSuccess).not.toHaveBeenCalled();
    expect(navigate).not.toHaveBeenCalled();
  });

  it('vuelve al listado sin guardar', async () => {
    const fixture = await load();
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    click(fixture, '[data-action="back"]');
    expect(navigate).toHaveBeenCalledExactlyOnceWith([LIST_ROUTE]);
    http.expectNone(BASE + '/save');
  });

  it('declara la ruta perezosa de edición del comité de permanencia', async () => {
    const { routes } = await import('../../app.routes');
    const route = routes.find(item => item.path === 'regulation/permanence-committee/edit');
    expect(route).toBeDefined();
    expect(route?.canActivate).toHaveLength(1);
    expect(typeof route?.loadComponent).toBe('function');
    const module = await import('./permanence-committee-edit');
    expect(typeof module.PermanenceCommitteeEdit).toBe('function');
  });
});
