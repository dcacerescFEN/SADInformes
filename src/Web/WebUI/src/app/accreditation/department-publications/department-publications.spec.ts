import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { NgSelectComponent } from '@ng-select/ng-select';
import { DepartmentPublications } from './department-publications';

const BASE = '/api/reports/accreditation/department-publications';
const data = {
  departments: ['Administración', 'DCS', 'Economía', 'FEN'],
  metrics: ['PRJ ISI', 'PRJ Nacional', 'PRJ Internacional', 'Total PRJS', 'OIC'],
  rows: [{ year: '2024', values: Array.from({ length: 20 }, (_, index) => index + 1) }],
  totals: Array.from({ length: 20 }, (_, index) => index + 1),
};

describe('Resumen de Publicaciones por departamento', () => {
  beforeEach(() => TestBed.configureTestingModule({
    imports: [DepartmentPublications],
    providers: [provideHttpClient(), provideHttpClientTesting()],
  }));
  afterEach(() => TestBed.inject(HttpTestingController).verify());

  function render() {
    const fixture = TestBed.createComponent(DepartmentPublications);
    const root: HTMLElement = fixture.nativeElement;
    const http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({ success: true, data: { years: ['2024', '2022'] } });
    fixture.detectChanges();
    return { fixture, root, http, report: http.expectOne(request => request.url === BASE + '/report') };
  }

  it('muestra los cuatro grupos de cinco indicadores y los totales para el año inicial', () => {
    const { fixture, root, report } = render();
    expect(report.request.params.get('from')).toBe('2024');
    expect(report.request.params.get('to')).toBe('2024');
    report.flush({ success: true, data });
    fixture.detectChanges();
    const groups = [...root.querySelectorAll('app-table th[scope="colgroup"]')];
    expect(groups.map(group => group.textContent?.trim())).toEqual(data.departments);
    expect(groups.map(group => group.getAttribute('colspan'))).toEqual(['5', '5', '5', '5']);
    expect([...root.querySelectorAll('app-table tfoot td')].map(cell => Number(cell.textContent))).toEqual(data.totals);
    const header = root.querySelector('.page-header');
    expect(header?.classList.contains('justify-content-between')).toBe(true);
    const download = header?.querySelector<HTMLButtonElement>('button.btn.btn-create');
    expect(download?.textContent?.trim()).toBe('Exportar Excel');
    expect(download?.querySelector('.bi-file-earmark-excel')).toBeTruthy();
    expect(download?.disabled).toBe(false);
  });

  it('usa búsqueda y paginación compartidas sin cambiar los totales del rango', () => {
    const { fixture, root, report } = render();
    const rows = Array.from({ length: 11 }, (_, index) => ({ ...data.rows[0], year: String(2014 + index) }));
    report.flush({ success: true, data: { ...data, rows } });
    fixture.detectChanges();

    expect(root.querySelectorAll('app-table tbody tr')).toHaveLength(10);
    const search = root.querySelector<HTMLInputElement>('app-search input')!;
    search.value = '2024';
    search.dispatchEvent(new Event('input'));
    fixture.detectChanges();
    expect(root.querySelectorAll('app-table tbody tr')).toHaveLength(1);
    expect(root.querySelector('app-table tbody')?.textContent).toContain('2024');
    expect([...root.querySelectorAll('app-table tfoot td')].map(cell => Number(cell.textContent))).toEqual(data.totals);
  });

  it('cancela una consulta pendiente al cambiar filtros y bloquea un rango invertido', () => {
    const { fixture, root, http, report } = render();
    const selectors = fixture.debugElement.queryAll(By.directive(NgSelectComponent));
    const to: NgSelectComponent = selectors[1].componentInstance;
    to.select(to.itemsList.items[1]);
    expect(report.cancelled).toBe(true);
    root.querySelector('form')!.dispatchEvent(new Event('submit'));
    fixture.detectChanges();
    http.expectNone(request => request.url === BASE + '/report');
    expect(root.textContent).toContain('Desde debe ser anterior o igual');
    expect(root.querySelector<HTMLButtonElement>('.page-header button')?.disabled).toBe(true);
  });
});
