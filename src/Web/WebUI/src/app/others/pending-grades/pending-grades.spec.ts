import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { NgSelectComponent } from '@ng-select/ng-select';
import { PendingGrades } from './pending-grades';

const BASE = '/api/reports/others/pending-grades';
const HEADERS = ['Nombre', 'Código', 'Cátedra', 'Nombre Cátedra', 'Sección', 'Profesor(es)'];

describe('Alumnos con Notas Pendientes', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [PendingGrades],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
  });

  afterEach(() => TestBed.inject(HttpTestingController).verify());

  function render(defaultExecutive: string) {
    const fixture = TestBed.createComponent(PendingGrades);
    const root: HTMLElement = fixture.nativeElement;
    const http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({
      success: true,
      data: {
        periods: [{ value: '20262', text: "P'2026" }, { value: '20261', text: "O'2026" }],
        executives: [{ value: 'Todos', text: 'Todos' }, { value: 'exec01', text: 'exec01' }],
        defaultExecutive,
      },
    });
    fixture.detectChanges();
    return { fixture, root, http };
  }

  function detect(root: HTMLElement): void {
    root.querySelector('form')!.dispatchEvent(new Event('submit'));
  }

  it.each(['exec01', 'Todos'])('envía el período inicial y el ejecutivo %s al detectar', executive => {
    const { fixture, root, http } = render(executive);
    http.expectNone(request => request.url === BASE + '/report');
    detect(root);
    const request = http.expectOne(req => req.url === BASE + '/report');
    expect(request.request.params.get('period')).toBe('20262');
    expect(request.request.params.get('executive')).toBe(executive);
    request.flush({ success: true, data: { rows: [] } });
    fixture.detectChanges();
    expect(root.textContent).toContain('No se detectaron alumnos con notas pendientes.');
  });

  it('muestra seis columnas, pagina de a diez y busca en todo el resultado', async () => {
    const { fixture, root, http } = render('Todos');
    detect(root);
    const rows = Array.from({ length: 11 }, (_, index) => ({
      name: index === 10 ? 'Último alumno' : 'Alumno ' + index,
      studentCode: 'A' + index, courseCode: 'C01', courseName: 'Curso', section: '01', professors: 'Docente',
    }));
    http.expectOne(req => req.url === BASE + '/report').flush({ success: true, data: { rows } });
    fixture.detectChanges();
    expect(Array.from(root.querySelectorAll('thead th'), th => th.textContent?.trim())).toEqual(HEADERS);
    expect(root.querySelectorAll('tbody tr')).toHaveLength(10);
    expect(root.querySelector('tbody')?.textContent).not.toContain('Último alumno');

    const search = root.querySelector<HTMLInputElement>('app-search input')!;
    search.value = 'Último';
    search.dispatchEvent(new Event('input'));
    await vi.waitFor(() => {
      fixture.detectChanges();
      expect(root.querySelectorAll('tbody tr')).toHaveLength(1);
      expect(root.querySelector('tbody')?.textContent).toContain('Último alumno');
    });
  });

  it('descarta el resultado y cancela solicitudes pendientes al cambiar filtros', () => {
    const { fixture, root, http } = render('Todos');
    detect(root);
    http.expectOne(req => req.url === BASE + '/report').flush({ success: true, data: { rows: [] } });
    fixture.detectChanges();
    expect(root.textContent).toContain('No se detectaron alumnos');

    const period: NgSelectComponent = fixture.debugElement.query(By.directive(NgSelectComponent)).componentInstance;
    period.select(period.itemsList.items[1]);
    fixture.detectChanges();
    expect(root.textContent).not.toContain('No se detectaron alumnos');

    detect(root);
    const pending = http.expectOne(req => req.url === BASE + '/report');
    period.select(period.itemsList.items[0]);
    expect(pending.cancelled).toBe(true);

    detect(root);
    const fresh = http.expectOne(req => req.url === BASE + '/report');
    expect(fresh.request.params.get('period')).toBe('20262');
    fresh.flush({ success: true, data: { rows: [] } });
  });
});
