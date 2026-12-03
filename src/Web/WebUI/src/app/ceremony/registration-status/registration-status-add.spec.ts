import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { ActivatedRoute, provideRouter, Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth-service';
import { CeremonyRegistrationStatusAdd } from './registration-status-add';

const BASE = '/api/reports/ceremony/registration-status';
const LIST = '/ceremony/registration-status';
const STUDENT = {
  studentCode: 'A9', name: 'ALUMNO NUEVO', rut: '9-9', email: 'a9@fen.uchile.cl',
  studentType: 'IC', mention: 'MA', average: '5,5', promotion: '2024', ceremonyState: '',
};

describe('Agregar alumno a la ceremonia', () => {
  let http: HttpTestingController;
  let params: Record<string, string>;
  let hasPermission: ReturnType<typeof vi.fn>;

  beforeEach(() => {
    hasPermission = vi.fn(() => true);
    params = { period: '2024', periodLabel: '2024 Primer Semestre', careers: 'IC|MA' };
    TestBed.configureTestingModule({
      imports: [CeremonyRegistrationStatusAdd],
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

  it('carga filtros, busca alumnos y agrega el seleccionado', async () => {
    const fixture = TestBed.createComponent(CeremonyRegistrationStatusAdd);
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({ success: true, data: {
      periods: [{ value: '2024', text: '2024 Primer Semestre' }],
      careers: [{ value: 'IC|MA', text: 'IC - MA' }], states: [],
    } });
    await fixture.whenStable();
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    fixture.nativeElement.querySelector('[data-action="search-student"]').click();
    const search = http.expectOne(req => req.url === BASE + '/students' && req.method === 'GET');
    expect(search.request.params.get('period')).toBe('2024');
    expect(search.request.params.get('promotion')).toBe('2024');
    expect(search.request.params.get('career')).toBe('Todos|NA');
    search.flush({ success: true, data: [STUDENT] });
    await fixture.whenStable();
    fixture.detectChanges();
    fixture.nativeElement.querySelector('tbody button[title="Agregar alumno"]').click();
    const add = http.expectOne(req => req.url === BASE + '/students' && req.method === 'POST');
    expect(add.request.body).toEqual({
      period: '2024', promotion: '2024', career: 'Todos|NA', studentCode: 'A9', text: '',
    });
    add.flush({ success: true, data: { added: true } });
    await fixture.whenStable();
    expect(navigate).toHaveBeenCalledWith([LIST]);
  });
});
