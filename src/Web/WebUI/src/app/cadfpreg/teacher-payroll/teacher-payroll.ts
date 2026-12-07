import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { finalize, takeUntil } from 'rxjs';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';
import { TEACHER_PAYROLL_REPORT } from '../cadfpreg-catalogue';

interface Period {
  value: string;
  text: string;
}

interface Course {
  code: string;
  section: string;
  name: string | null;
  core: string;
  area: string;
  payment: string;
  hours: number;
  oneClassPerWeek: string;
}

interface Teacher {
  rut: string;
  firstName: string;
  middleName: string | null;
  firstSurname: string;
  secondSurname: string | null;
  email: string;
  degree: string | null;
  department: string;
  rank: string;
  period: string;
  courses: Course[];
}

interface Response<T> {
  success: boolean;
  data: T;
}

type ExportFormat = 'csv' | 'xlsx' | 'pdf';

const BASE = '/api/reports/cadfpreg/teacher-payroll';
const TEACHER_COLUMNS: readonly TableColumn[] = [
  { key: 'rut', name: 'Rut', sortable: true, responsivePriority: -3, responsiveWidth: 96 },
  { key: 'firstName', name: 'Nombre(1)', sortable: true, responsivePriority: -1, responsiveWidth: 104 },
  { key: 'middleName', name: 'Nombre(2)', sortable: true },
  { key: 'firstSurname', name: 'Apellido(1)', sortable: true, responsivePriority: -2, responsiveWidth: 104 },
  { key: 'secondSurname', name: 'Apellido(2)', sortable: true },
  { key: 'email', name: 'Correo', responsiveWidth: 200 },
  { key: 'degree', name: 'Grado Académico' },
  { key: 'department', name: 'Departamento', sortable: true },
  { key: 'rank', name: 'Jerarquía', sortable: true },
  { key: 'period', name: 'Periodo' },
];
const COURSE_COLUMNS: readonly (Pick<TableColumn, 'key' | 'name' | 'responsiveWidth'> & { field: keyof Course })[] = [
  { field: 'code', key: 'code', name: 'Código Cátedra' },
  { field: 'section', key: 'section', name: 'Código Sección', responsiveWidth: 90 },
  { field: 'name', key: 'name', name: 'Cátedra', responsiveWidth: 180 },
  { field: 'core', key: 'core', name: 'Curso Core' },
  { field: 'area', key: 'area', name: 'Área Curso' },
  { field: 'payment', key: 'description', name: 'Descripción de pago', responsiveWidth: 176 },
  { field: 'payment', key: 'payment', name: 'Tipo de pago' },
  { field: 'hours', key: 'hours', name: 'Horas dedicadas' },
  { field: 'oneClassPerWeek', key: 'oneClassPerWeek', name: '1 Clase a la semana' },
];

@Component({
  selector: 'app-teacher-payroll',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './teacher-payroll.html',
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class TeacherPayroll {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly report = TEACHER_PAYROLL_REPORT;
  protected readonly form = inject(FormBuilder).nonNullable.group({ period: ['', Validators.required] });
  protected readonly period = this.form.controls.period;
  protected readonly periods = signal<Period[]>([]);
  protected readonly searchTerm = signal('');
  protected readonly loadingFilters = signal(true);
  protected readonly loading = signal(false);
  protected readonly loaded = signal(false);
  protected readonly exporting = signal<ExportFormat | null>(null);
  protected readonly filterError = signal('');
  protected readonly error = signal('');
  private readonly teachers = signal<Teacher[]>([]);

  protected readonly rows = computed(() => this.teachers().map(({ courses, ...teacher }) => {
    const row: Record<string, string | number | null> = { ...teacher };
    courses.forEach((course, index) => {
      for (const column of COURSE_COLUMNS) row[this.courseKey(index, column.key)] = course[column.field];
    });
    return row;
  }));

  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const count = this.teachers().reduce((max, row) => Math.max(max, row.courses.length), 0);
    const courses = Array.from({ length: count }, (_, index) => COURSE_COLUMNS.map(column => ({
      name: column.name + ' (' + (index + 1) + ')',
      key: this.courseKey(index, column.key),
      responsiveWidth: column.responsiveWidth,
      responsiveDetail: { group: 'Cátedra ' + (index + 1), label: column.name },
    })));
    return [...TEACHER_COLUMNS, ...courses.flat()];
  });

  constructor() {
    this.period.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => this.clearResults());
    this.loadPeriods();
  }

  protected loadPeriods(): void {
    this.loadingFilters.set(true);
    this.filterError.set('');
    this.http.get<Response<{ periods: Period[]; defaultPeriod: string | null }>>(BASE + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.loadingFilters.set(false)))
      .subscribe({
        next: result => {
          this.loadingFilters.set(false);
          if (!result.success) {
            this.filterError.set('No se pudieron cargar los períodos.');
            return;
          }
          this.periods.set(result.data.periods);
          if (result.data.defaultPeriod) {
            this.period.setValue(result.data.defaultPeriod);
            this.loadReport();
          }
        },
        error: (error: HttpErrorResponse) =>
          this.filterError.set(this.errorMessage(error, 'No se pudieron cargar los períodos.')),
      });
  }

  protected loadReport(): void {
    if (this.period.invalid || this.loadingFilters() || this.loading() || this.filterError()) return;
    this.clearResults();
    this.loading.set(true);
    this.http.get<Response<{ rows: Teacher[] }>>(BASE + '/report', { params: { period: this.period.value } })
      .pipe(takeUntil(this.period.valueChanges), takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loading.set(false)))
      .subscribe({
        next: result => {
          if (result.success) {
            this.teachers.set(result.data.rows);
            this.loaded.set(true);
          } else {
            this.error.set('No se pudo consultar la nómina.');
          }
        },
        error: (error: HttpErrorResponse) =>
          this.error.set(this.errorMessage(error, 'No se pudo consultar la nómina.')),
      });
  }

  protected download(format: ExportFormat): void {
    if (!this.loaded() || this.exporting() || this.rows().length === 0) return;
    const period = this.period.value;
    this.exporting.set(format);
    this.error.set('');
    this.http.get(BASE + '/export', { params: { period, format, search: this.searchTerm() }, responseType: 'blob' })
      .pipe(takeUntil(this.period.valueChanges), takeUntilDestroyed(this.destroyRef),
        finalize(() => this.exporting.set(null)))
      .subscribe({
        next: blob => {
          const url = URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = url;
          link.download = 'NominaPagoDocentes_' + period + '.' + format;
          try {
            document.body.appendChild(link);
            link.click();
          } finally {
            link.remove();
            URL.revokeObjectURL(url);
          }
        },
        error: (error: HttpErrorResponse) => this.error.set(this.errorMessage(error, error.status === 400
          ? 'No hay resultados para exportar.' : 'No se pudo exportar la nómina.')),
      });
  }

  private clearResults(): void {
    this.teachers.set([]);
    this.searchTerm.set('');
    this.loaded.set(false);
    this.error.set('');
  }

  private courseKey(index: number, field: string): string {
    return 'course_' + index + '_' + field;
  }

  private errorMessage(error: HttpErrorResponse, fallback: string): string {
    return error.status === 403 ? 'No tienes permiso para consultar Nómina Pago Docentes.' : fallback;
  }
}
