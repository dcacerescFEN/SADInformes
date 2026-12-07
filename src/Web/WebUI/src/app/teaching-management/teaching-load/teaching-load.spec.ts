import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { FormGroupDirective } from '@angular/forms';
import { By } from '@angular/platform-browser';
import { TeachingLoad } from './teaching-load';

const BASE = '/api/reports/teaching-management/teaching-load';

describe('Profesores Cargas Docentes', () => {
  it('abre Resultados primero y conserva la búsqueda al cambiar a Resumen y volver', async () => {
    TestBed.configureTestingModule({
      imports: [TeachingLoad],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(TeachingLoad);
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({
      success: true,
      data: {
        periods: [{ value: '20241', text: 'Primer semestre 2024' }],
        departments: [{ value: 'ECONOMIA', text: 'Economía' }],
        ranks: [{ value: 'ordinary-full', text: 'Profesor Titular', category: 'ORDINARIA' }],
      },
    });
    const form = fixture.debugElement.query(By.directive(FormGroupDirective)).injector.get(FormGroupDirective).form;
    form.patchValue({ hours: 22, allRanks: false, ranks: ['ordinary-full'] });
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    root.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));
    const request = http.expectOne(item => item.url === BASE + '/report');
    expect(request.request.params.get('department')).toBe('ECONOMIA');
    expect(request.request.params.get('hours')).toBe('22');
    expect(request.request.params.get('ranks')).toBe('ordinary-full');

    request.flush({
      success: true,
      data: {
        rows: [{ teacher: 'Profesora Uno', undergraduateLoad: 2, publications: 4 }],
        schools: [
          { school: 'Pregrado', load: 2, outsideLoad: 0 },
          { school: 'Postgrado Full-Time', load: 3, outsideLoad: 1 },
          { school: 'Postgrado Executive', load: 1, outsideLoad: 2 },
        ],
        accreditationRatio: null, rankedProfessorRatio: 1,
      },
    });
    await fixture.whenStable();
    fixture.detectChanges();

    const [resultsTab, summaryTab] = root.querySelectorAll<HTMLButtonElement>('[role="tab"]');
    expect(resultsTab.textContent).toBe('Resultados');
    expect(summaryTab.textContent).toBe('Resumen');
    expect(resultsTab.getAttribute('aria-selected')).toBe('true');
    expect(summaryTab.getAttribute('aria-selected')).toBe('false');

    const activePane = () => root.querySelector('[role="tabpanel"].active');
    const groups = [...activePane()!.querySelectorAll('th[scope="colgroup"]')].map(group => group.textContent?.trim());
    expect(groups).toEqual(['Pregrado', 'Postgrado Full-Time', 'Postgrado Executive', 'Totales FEN', 'Publicaciones']);
    expect(activePane()?.querySelector('app-table tbody')?.textContent).toContain('Profesora Uno');
    const search = activePane()!.querySelector<HTMLInputElement>('app-search input')!;
    search.value = 'Profesora';
    search.dispatchEvent(new Event('input'));

    summaryTab.click();
    fixture.detectChanges();
    expect(summaryTab.getAttribute('aria-selected')).toBe('true');
    const summary = activePane()!.querySelector('table[aria-label="Resumen de cargas docentes"]')!;
    const schoolRows = [...summary.querySelectorAll('tbody tr')].map(row =>
      [...row.querySelectorAll('th, td')].map(cell => cell.textContent?.trim()));
    expect(schoolRows).toEqual([
      ['Pregrado', '2', '0'],
      ['Postgrado Full-Time', '3', '1'],
      ['Postgrado Executive', '1', '2'],
    ]);
    expect(summary.querySelector('tfoot')?.textContent).toContain('Indicadores generales');
    expect(summary.querySelector('td[headers="teaching-load-accreditation-ratio"]')?.textContent?.trim()).toBe('—');

    resultsTab.click();
    fixture.detectChanges();
    expect(resultsTab.getAttribute('aria-selected')).toBe('true');
    expect(activePane()?.querySelector<HTMLInputElement>('app-search input')?.value).toBe('Profesora');
    http.verify();
  });
});
