import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { NgbConfig } from '@ng-bootstrap/ng-bootstrap';
import { NgSelectComponent } from '@ng-select/ng-select';
import { GraduateSurveyTeachers } from './graduate-survey-teachers';

const BASE = '/api/reports/others/graduate-survey-teachers';

describe('Estadísticas de Profesores de la Encuesta de Egresados', () => {
  beforeEach(() => TestBed.configureTestingModule({
    imports: [GraduateSurveyTeachers],
    providers: [provideHttpClient(), provideHttpClientTesting()],
  }));
  afterEach(() => TestBed.inject(HttpTestingController).verify());

  function render() {
    TestBed.inject(NgbConfig).animation = false;
    const fixture = TestBed.createComponent(GraduateSurveyTeachers);
    const root: HTMLElement = fixture.nativeElement;
    const http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({ success: true, data: {
      careers: [{ value: 'IC', text: 'Ingeniería Comercial' }, { value: 'IICG', text: 'Ingeniería en Información y Control de Gestión' }],
      periods: [{ value: '20171', text: 'Otoño 2017' }, { value: '20172', text: 'Primavera 2017' }],
    } });
    fixture.detectChanges();
    const selects = fixture.debugElement.queryAll(By.directive(NgSelectComponent))
      .map(element => element.componentInstance as NgSelectComponent);
    const submit = () => root.querySelector('form')!.dispatchEvent(new Event('submit'));
    return { fixture, root, http, submit, from: selects[1], to: selects[2] };
  }

  it('espera Mostrar y presenta los totales y las columnas de cada pestaña', () => {
    const { fixture, root, http, submit, to } = render();
    http.expectNone(req => req.url === BASE + '/report');
    to.select(to.itemsList.items[1]);
    submit();
    const report = http.expectOne(req => req.url === BASE + '/report');
    expect(report.request.params.get('career')).toBe('IC');
    expect(report.request.params.get('from')).toBe('20171');
    expect(report.request.params.get('to')).toBe('20172');

    report.flush({ success: true, data: {
      sample: { rows: [{ period: '20171', sample: 12, completed: 9 }], totals: { sample: 12, completed: 9 } },
      rankings: [
        { key: 'theory', name: 'Conocimientos Teóricos', columns: ['20171'], rows: [{ name: 'Ana Pérez', counts: [2], total: 2 }] },
        { key: 'practice', name: 'Experiencia Práctico Profesional', columns: [], rows: [] },
        { key: 'teaching', name: 'Capacidad Formativo Pedagógica', columns: [], rows: [] },
        { key: 'total', name: 'Acumulado', columns: ['Conoc. 20171', 'Exper. 20171', 'Pedag. 20171'],
          rows: [{ name: 'Ana Pérez', counts: [2, 0, 0], total: 2 }] },
      ],
    } });
    fixture.detectChanges();
    expect(root.querySelector('tfoot')?.textContent).toContain('Totales129');
    const headers = () => Array.from(root.querySelectorAll('app-table th'), th => th.textContent?.trim());
    expect(headers()).toEqual(['Nombre', '20171', 'Total']);
    const tabs = root.querySelectorAll<HTMLButtonElement>('[role="tab"]');
    expect(tabs).toHaveLength(4);
    tabs[3].click();
    fixture.detectChanges();
    expect(headers()).toEqual(['Nombre', 'Conoc. 20171', 'Exper. 20171', 'Pedag. 20171', 'Total']);
    expect(root.querySelector('app-table tbody')?.textContent).toContain('Ana Pérez');
  });

  it('cancela la consulta al cambiar el rango y no envía un rango invertido', () => {
    const { fixture, root, http, submit, from } = render();
    submit();
    const pending = http.expectOne(req => req.url === BASE + '/report');
    from.select(from.itemsList.items[1]);
    expect(pending.cancelled).toBe(true);
    submit();
    fixture.detectChanges();
    http.expectNone(req => req.url === BASE + '/report');
    expect(root.textContent).toContain('Desde debe ser anterior o igual');
  });
});
