import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { FormGroupDirective } from '@angular/forms';
import { By } from '@angular/platform-browser';
import { ProfessorAttendance } from './professor-attendance';

const BASE = '/api/reports/teaching-management/professor-attendance';

describe('Asistencia Profesor', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ProfessorAttendance],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('descarta profesores de un período anterior y busca en las filas del informe', async () => {
    const fixture = TestBed.createComponent(ProfessorAttendance);
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    const form = fixture.debugElement.query(By.directive(FormGroupDirective)).injector.get(FormGroupDirective).form;

    http.expectOne(BASE + '/periods?school=0').flush({
      success: true, data: [{ value: '2024A', text: 'Primer período' }],
    });
    const staleTeachers = http.expectOne(BASE + '/teachers?period=2024A');

    form.get('school')!.setValue('3');
    http.expectOne(BASE + '/periods?school=3').flush({
      success: true, data: [{ value: '2024B', text: 'Segundo período' }],
    });
    http.expectOne(BASE + '/teachers?period=2024B').flush({
      success: true, data: [{ value: '%', text: 'TODOS' }, { value: 'P123', text: 'Profesora Vigente' }],
    });
    staleTeachers.flush({ success: true, data: [{ value: 'OLD', text: 'Profesor anterior' }] });

    form.patchValue({ from: '2024-05-08', to: '2024-05-31', teacher: 'P123' });
    fixture.detectChanges();
    expect(root.querySelector('ng-select[formcontrolname="teacher"]')?.textContent).toContain('Profesora Vigente');
    root.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));

    const request = http.expectOne(item => item.url === BASE + '/report');
    expect(request.request.params.keys().sort()).toEqual(['from', 'school', 'teacher', 'to']);
    expect(request.request.params.get('teacher')).toBe('P123');
    request.flush({
      success: true,
      data: {
        rows: [
          { teacher: 'Profesora Vigente', course: 'Finanzas', scheduledClasses: 4, attendance: 3, attendancePercentage: 75 },
          { teacher: 'Profesora Vigente', course: 'Economía', scheduledClasses: 2, attendance: 2, attendancePercentage: 100 },
        ],
      },
    });
    fixture.detectChanges();

    const search = root.querySelector<HTMLInputElement>('app-search input')!;
    search.value = 'Finanzas';
    search.dispatchEvent(new Event('input'));
    await fixture.whenStable();
    fixture.detectChanges();

    const table = root.querySelector('app-table tbody')!;
    expect(table.textContent).toContain('Finanzas');
    expect(table.textContent).not.toContain('Economía');
  });
});
