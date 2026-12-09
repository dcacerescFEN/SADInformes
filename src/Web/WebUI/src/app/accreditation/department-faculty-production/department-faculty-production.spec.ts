import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { NgSelectComponent } from '@ng-select/ng-select';
import { DepartmentFacultyProduction } from './department-faculty-production';

const BASE = '/api/reports/accreditation/department-faculty-production';

describe('Table 2.3: FEN Full-time Faculty PRJ production', () => {
  beforeEach(() => TestBed.configureTestingModule({
    imports: [DepartmentFacultyProduction],
    providers: [provideHttpClient(), provideHttpClientTesting()],
  }));
  afterEach(() => TestBed.inject(HttpTestingController).verify());

  it('consulta Todos, cancela el resultado obsoleto y muestra el resumen de la nueva selección', () => {
    const fixture = TestBed.createComponent(DepartmentFacultyProduction);
    const root: HTMLElement = fixture.nativeElement;
    const http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({ success: true, data: {
      years: ['2024', '2022'],
      departments: [{ value: 'DEPARTAMENTO', text: 'Todos' }, { value: 'SINDEPARTAMENTO', text: 'Otros sin departamento' }],
    } });
    fixture.detectChanges();
    const initial = http.expectOne(request => request.url === BASE + '/report');
    expect(initial.request.params.get('department')).toBe('DEPARTAMENTO');
    expect(initial.request.params.get('from')).toBe('2024');

    const select: NgSelectComponent = fixture.debugElement.queryAll(By.directive(NgSelectComponent))[2].componentInstance;
    select.select(select.itemsList.items[1]);
    expect(initial.cancelled).toBe(true);
    root.querySelector('form')!.dispatchEvent(new Event('submit'));
    const report = http.expectOne(request => request.url === BASE + '/report');
    expect(report.request.params.get('department')).toBe('SINDEPARTAMENTO');
    report.flush({ success: true, data: {
      metrics: ['Total PRJS', 'Total PIC', 'Total STICS'],
      rows: [{ year: '2024', values: [2, 4, 3] }],
      totals: [2, 4, 3],
    } });
    fixture.detectChanges();

    expect([...root.querySelectorAll('app-table thead th')].map(cell => cell.textContent?.trim()))
      .toEqual(['Año', 'Total PRJS', 'Total PIC', 'Total STICS']);
    expect([...root.querySelectorAll('app-table tfoot td')].map(cell => Number(cell.textContent))).toEqual([2, 4, 3]);
    expect(root.querySelector('.page-header button.btn-create')?.textContent?.trim()).toBe('Exportar Excel');
  });
});
