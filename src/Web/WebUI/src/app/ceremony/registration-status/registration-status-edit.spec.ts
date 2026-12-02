import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { ActivatedRoute, provideRouter, Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth-service';
import { CeremonyRegistrationStatusEdit } from './registration-status-edit';

const BASE = '/api/reports/ceremony/registration-status';
const LIST = '/ceremony/registration-status';

describe('Editar Ceremonia', () => {
  let http: HttpTestingController;
  let params: Record<string, string>;
  let hasPermission: ReturnType<typeof vi.fn>;

  beforeEach(() => {
    hasPermission = vi.fn(() => true);
    params = {
      period: '2024', periodLabel: '2024 Primer Semestre',
      studentCode: 'A1', studentType: 'IC', mention: 'MA',
      name: 'ANA PEREZ', state: 'CONFIRMADO', updateNumber: '123',
    };
    TestBed.configureTestingModule({
      imports: [CeremonyRegistrationStatusEdit],
      providers: [
        provideHttpClient(), provideHttpClientTesting(), provideRouter([]),
        { provide: AuthService, useValue: { hasPermission } },
        { provide: ActivatedRoute,
          useValue: { get snapshot() { return { queryParamMap: { get: (key: string) => params[key] ?? null } }; } } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
  });
  afterEach(() => { http.verify(); TestBed.resetTestingModule(); });

  it('carga estado y número desde la ruta y guarda en el endpoint', async () => {
    const fixture = TestBed.createComponent(CeremonyRegistrationStatusEdit);
    fixture.detectChanges();
    await fixture.whenStable();
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    expect(fixture.nativeElement.textContent).toContain('2024 Primer Semestre');
    expect(fixture.componentInstance.form.getRawValue()).toEqual({
      state: 'CONFIRMADO', updateNumber: '123',
    });
    fixture.nativeElement.querySelector('[data-action="save"]').click();
    const request = http.expectOne(BASE + '/update');
    expect(request.request.body).toEqual({
      period: '2024', studentCode: 'A1', studentType: 'IC', mention: 'MA',
      state: 'CONFIRMADO', updateNumber: '123',
    });
    request.flush({ success: true });
    await fixture.whenStable();
    expect(navigate).toHaveBeenCalledWith([LIST]);
    expect(hasPermission).toHaveBeenCalledWith('REPORT_EDIT_CEREMONY');
  });

  it('oculta el formulario sin permiso', async () => {
    hasPermission.mockReturnValue(false);
    const fixture = TestBed.createComponent(CeremonyRegistrationStatusEdit);
    fixture.detectChanges();
    await fixture.whenStable();
    expect(fixture.nativeElement.querySelector('form[data-edit-form]')).toBeNull();
    expect(fixture.nativeElement.querySelector('[role="alert"]')?.textContent)
      .toContain('No tiene permiso para editar la ceremonia.');
  });
});
