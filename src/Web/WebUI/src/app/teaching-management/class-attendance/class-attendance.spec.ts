import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { NotificationService } from '../../core/services/notification-service';
import { ClassAttendance } from './class-attendance';

const BASE = '/api/reports/teaching-management/class-attendance';
const row = {
  id: 123, date: '2024-05-15', time: '10:30:00', room: 'F101', professor: 'Profesora Prueba',
  attended: false, observation: 'no_marcada', user: '', type: 'CÁTEDRA',
  subject: 'Finanzas', course: 'MBA101/1', school: 'POSTGRADO', version: 'a'.repeat(64),
};

describe('Asistencia de Clases', () => {
  const notifications = {
    confirm: vi.fn().mockResolvedValue({ isConfirmed: true }),
    showError: vi.fn(),
    showSuccess: vi.fn(),
  };
  let http: HttpTestingController;

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      imports: [ClassAttendance],
      providers: [provideHttpClient(), provideHttpClientTesting(), { provide: NotificationService, useValue: notifications }],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  async function start(canEdit: boolean) {
    const fixture = TestBed.createComponent(ClassAttendance);
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({ success: true, data: { canEdit, sectors: [{ value: 'TODOS', text: 'Todos' }] } });
    const report = http.expectOne(request => request.url === BASE + '/report');
    expect(report.request.params.get('pageSize')).toBe('10');
    report.flush({ success: true, data: { rows: [row], total: 1 } });
    await fixture.whenStable();
    fixture.detectChanges();
    return fixture;
  }

  it('conserva la versión de la fila y confirma el guardado antes de enviar', async () => {
    const fixture = await start(true);
    const root: HTMLElement = fixture.nativeElement;
    const attendance = root.querySelector<HTMLInputElement>('app-table tbody input[type="checkbox"]')!;
    expect(attendance.checked).toBe(false);
    expect(root.querySelector('app-table tbody ng-select')?.textContent).toContain('No marcada por operador');

    attendance.click();
    await fixture.whenStable();
    fixture.detectChanges();
    expect(root.querySelector<HTMLInputElement>('app-table tbody input[type="checkbox"]')?.checked).toBe(true);
    expect(root.querySelector('app-table tbody')?.textContent).toContain('Sí asistió');
    const save = [...root.querySelectorAll('button')].find(button => button.textContent?.trim() === 'Guardar')!;
    expect(save.disabled).toBe(false);
    expect(save.classList.contains('btn-create')).toBe(true);
    save.click();
    await fixture.whenStable();
    expect(notifications.confirm).toHaveBeenCalledTimes(1);

    const request = http.expectOne(BASE + '/save');
    expect(request.request.body.changes).toEqual([{ id: row.id, attended: true, observation: null, version: row.version }]);
    request.flush({ success: true, data: { saved: 0, conflicts: [row.id] } }, { status: 409, statusText: 'Conflict' });
    http.expectOne(item => item.url === BASE + '/report').flush({ success: true, data: { rows: [row], total: 1 } });
    await fixture.whenStable();
    fixture.detectChanges();

    expect(notifications.showError).toHaveBeenCalledWith('Cambios concurrentes', expect.stringContaining('0 de 1'));
    expect(save.disabled).toBe(true);
  });

  it('muestra el pendiente y permite buscar con permiso de consulta', async () => {
    const fixture = await start(false);
    const root: HTMLElement = fixture.nativeElement;
    expect(root.querySelector('app-table tbody input[type="checkbox"]')).toBeNull();
    expect(root.querySelector('app-table tbody')?.textContent).toContain('No marcada por operador');
    const search = root.querySelector<HTMLInputElement>('app-search input')!;
    search.value = 'Finanzas';
    search.dispatchEvent(new Event('input'));
    const request = http.expectOne(item => item.url === BASE + '/report' && item.params.get('search') === 'Finanzas');
    expect(request.request.params.get('page')).toBe('1');
    request.flush({ success: true, data: { rows: [row], total: 1 } });
  });
});
