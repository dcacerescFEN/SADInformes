import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { NgSelectComponent } from '@ng-select/ng-select';
import { SelectiveStudentLists } from './selective-student-lists';

const BASE = '/api/reports/others/selective-student-lists';
const filters = {
  studentTypes: [{ value: 'Todos', text: 'Todos' }, { value: 'IICG', text: 'IICG' }],
  situations: [{ value: 'VIGENTE', text: 'Vigente' }],
  periods: [{ value: 'Todos', text: 'Todos' }],
  majors: [{ value: 'Todas', text: 'Todas' }],
  fields: [{ value: 'Cod_Alumno', text: 'Código de Alumno' }],
  studentType: 'Todos',
  showsMajor: true,
};

describe('Listas de Alumnos Selectivas', () => {
  beforeEach(() => TestBed.configureTestingModule({
    imports: [SelectiveStudentLists],
    providers: [provideHttpClient(), provideHttpClientTesting()],
  }));
  afterEach(() => TestBed.inject(HttpTestingController).verify());

  function render() {
    const fixture = TestBed.createComponent(SelectiveStudentLists);
    const root: HTMLElement = fixture.nativeElement;
    const http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({ success: true, data: filters });
    fixture.detectChanges();
    const submit = () => root.querySelector('form')!.dispatchEvent(new Event('submit'));
    return { fixture, root, http, submit };
  }

  it('envía los campos elegidos y muestra solo las columnas de la respuesta', () => {
    const { fixture, root, http, submit } = render();
    root.querySelector<HTMLInputElement>('input[type="checkbox"]')!.click();
    submit();
    const report = http.expectOne({ method: 'POST', url: BASE + '/report' });
    expect(report.request.body).toEqual({
      studentType: 'Todos', situation: 'VIGENTE', major: 'Todas', nameFormat: 'junto',
      entryPeriod: 'Todos', attendedPeriod: 'Todos', graduationPeriod: 'Todos', fields: ['Cod_Alumno'],
    });
    report.flush({ success: true, data: {
      columns: [{ key: 'Nombre', label: 'Nombre' }, { key: 'Cod_Alumno', label: 'Código de Alumno' }],
      rows: [{ Nombre: 'Ana García', Cod_Alumno: 'https://example.test/a1' }],
    } });
    fixture.detectChanges();

    expect(Array.from(root.querySelectorAll('th'), th => th.textContent?.trim())).toEqual(['Nombre', 'Código de Alumno']);
    expect(root.querySelector('tbody')?.textContent).toContain('https://example.test/a1');
    expect(root.querySelector('tbody img')).toBeNull();
  });

  it('cancela la lista pendiente y actualiza situaciones y mención al cambiar de tipo', () => {
    const { fixture, root, http, submit } = render();
    submit();
    const pending = http.expectOne(BASE + '/report');
    const select: NgSelectComponent = fixture.debugElement.query(By.directive(NgSelectComponent)).componentInstance;
    select.select(select.itemsList.items[1]);
    expect(pending.cancelled).toBe(true);
    http.expectOne(BASE + '/filters?studentType=IICG').flush({ success: true, data: {
      ...filters, studentType: 'IICG', showsMajor: false, situations: [{ value: 'Todas', text: 'Todas' }],
    } });
    fixture.detectChanges();
    expect(root.querySelector('label[for="selective-student-major"]')).toBeNull();
    submit();
    const report = http.expectOne(BASE + '/report');
    expect(report.request.body).toMatchObject({ studentType: 'IICG', situation: 'Todas', major: 'Todas' });
    report.flush({ success: true, data: { columns: [], rows: [] } });
    fixture.detectChanges();
    expect(root.textContent).toContain('No se encontraron alumnos');
  });
});
