import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { NgSelectComponent } from '@ng-select/ng-select';
import { GraduateSurveyStatistics } from './graduate-survey-statistics';

const BASE = '/api/reports/others/graduate-survey-statistics';
const SAMPLE = {
  rows: [{ type: 'IC', sample: 10, incomplete: 2, completed: 7 }],
  totals: { type: 'Total', sample: 10, incomplete: 2, completed: 7 },
};

describe('Estadísticas Encuesta de Egresados', () => {
  beforeEach(() => TestBed.configureTestingModule({
    imports: [GraduateSurveyStatistics],
    providers: [provideHttpClient(), provideHttpClientTesting()],
  }));
  afterEach(() => TestBed.inject(HttpTestingController).verify());

  function render() {
    const fixture = TestBed.createComponent(GraduateSurveyStatistics);
    const root: HTMLElement = fixture.nativeElement;
    const http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({ success: true, data: {
      periods: [{ value: '20172', text: 'Primavera 2017' }, { value: '20171', text: 'Otoño 2017' }],
      careers: ['IC', 'IICG', 'CA'],
      sections: [{ key: 'assistants', name: 'Ayudantes', group: 'Plan de estudios' }],
    } });
    const sample = http.expectOne(req => req.url === BASE + '/sample');
    expect(sample.request.params.get('period')).toBe('20172');
    expect(sample.request.params.get('career')).toBe('IC');
    sample.flush({ success: true, data: SAMPLE });
    fixture.detectChanges();
    const periodSelect: NgSelectComponent = fixture.debugElement
      .query(By.css('ng-select[formControlName="period"]')).componentInstance;
    const sectionSelect: NgSelectComponent = fixture.debugElement
      .query(By.css('ng-select[labelForId="graduate-survey-section"]')).componentInstance;
    return { fixture, root, http, periodSelect, sectionSelect };
  }

  it('muestra la muestra inicial y consulta una sección al seleccionarla', () => {
    const { fixture, root, http, sectionSelect } = render();
    expect(root.querySelector('tfoot')?.textContent).toContain('Total1027');
    http.expectNone(req => req.url.includes('/sections/'));
    sectionSelect.select(sectionSelect.itemsList.items[1]);
    const report = http.expectOne(req => req.url === BASE + '/sections/assistants');
    expect(report.request.params.get('career')).toBe('IC');
    report.flush({ success: true, data: { tables: [
      { title: null, columns: ['Pregunta', 'Muy Bueno'], rows: [['Claridad', '75,0%']] },
      { title: 'Mención Economía', columns: ['Pregunta', 'Muy Bueno'], rows: [['Claridad', '50,0%']] },
      { title: 'Mención Administración', columns: ['Pregunta', 'Muy Bueno'], rows: [] },
    ] } });
    fixture.detectChanges();
    expect(root.textContent).toContain('75,0%');
    expect(root.textContent).toContain('Mención Economía');
    expect(root.textContent).toContain('No hay respuestas para esta sección.');
  });

  it('cancela el detalle anterior al cambiar de período y actualiza la muestra', () => {
    const { fixture, root, http, periodSelect, sectionSelect } = render();
    sectionSelect.select(sectionSelect.itemsList.items[1]);
    const pending = http.expectOne(req => req.url === BASE + '/sections/assistants');

    periodSelect.select(periodSelect.itemsList.items[1]);
    expect(pending.cancelled).toBe(true);
    const sample = http.expectOne(req => req.url === BASE + '/sample');
    expect(sample.request.params.get('period')).toBe('20171');
    sample.flush({ success: true, data: { rows: [], totals: SAMPLE.totals } });
    fixture.detectChanges();
    expect(root.textContent).toContain('No hay una muestra para el período');
    http.expectNone(req => req.url.includes('/sections/'));
  });
});
