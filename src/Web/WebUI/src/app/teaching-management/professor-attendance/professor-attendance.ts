import { formatDate } from '@angular/common';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { finalize } from 'rxjs';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface Option {
  value: string;
  text: string;
}

interface Filters {
  from: string;
  to: string;
  teacher: string;
  school: string;
}

interface Row {
  teacher: string | null;
  course: string | null;
  scheduledClasses: number | null;
  attendance: number | null;
  attendancePercentage: number | null;
}

interface Response<T> {
  success: boolean;
  data: T;
}

const BASE = '/api/reports/teaching-management/professor-attendance';
const ALL_TEACHERS: Option[] = [{ value: '%', text: 'TODOS' }];
const SCHOOLS: Option[] = [
  { value: '0', text: 'TODAS' },
  { value: '1', text: 'PREGRADO' },
  { value: '2', text: 'POSTGRADO FT' },
  { value: '3', text: 'POSTGRADO EXECUTIVE' },
];
const COLUMNS: readonly TableColumn[] = [
  { key: 'teacher', name: 'Profesor', sortable: true },
  { key: 'course', name: 'Cátedra', sortable: true },
  { key: 'scheduledClasses', name: 'Clases programadas', sortable: true },
  { key: 'attendance', name: 'Asistencia', sortable: true },
  { key: 'attendancePercentage', name: 'Porcentaje de asistencia', sortable: true },
];

@Component({
  selector: 'app-professor-attendance',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './professor-attendance.html',
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class ProfessorAttendance {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly today = formatDate(new Date(), 'yyyy-MM-dd', 'en-US');
  protected readonly form = inject(FormBuilder).nonNullable.group({
    school: ['0', Validators.required],
    period: '',
    from: [this.today, Validators.required],
    to: [this.today, Validators.required],
    teacher: ['%', Validators.required],
  });

  protected readonly columns = COLUMNS;
  protected readonly schools = SCHOOLS;
  protected readonly periods = signal<Option[]>([]);
  protected readonly teachers = signal(ALL_TEACHERS);
  protected readonly rows = signal<Row[]>([]);
  protected readonly searchTerm = signal('');
  protected readonly loadingFilters = signal(true);
  protected readonly loading = signal(false);
  protected readonly exporting = signal(false);
  protected readonly loaded = signal(false);
  protected readonly filterError = signal('');
  protected readonly error = signal('');
  private shownFilters: Filters | null = null;
  private catalogueRevision = 0;
  private reportRevision = 0;

  constructor() {
    const { school, period } = this.form.controls;
    school.valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(value => this.loadPeriods(value));
    period.valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(value => this.loadTeachers(value));
    this.form.valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.clearResults());
    this.loadPeriods(school.value);
  }

  private loadPeriods(school: string): void {
    this.periods.set([]);
    this.teachers.set(ALL_TEACHERS);
    this.form.patchValue({ period: '', teacher: '%' }, { emitEvent: false });

    this.loadOptions('/periods', { school }, 'No se pudieron cargar los períodos.', periods => {
      this.periods.set(periods);
      const period = periods[0]?.value ?? '';
      this.form.controls.period.setValue(period, { emitEvent: false });
      this.loadTeachers(period);
    });
  }

  private loadTeachers(period: string): void {
    this.teachers.set(ALL_TEACHERS);
    this.form.controls.teacher.setValue('%', { emitEvent: false });
    if (!period) return;

    this.loadOptions('/teachers', { period }, 'No se pudieron cargar los profesores.',
      teachers => this.teachers.set(teachers));
  }

  private loadOptions(
    path: string, params: Record<string, string>, failure: string, apply: (options: Option[]) => void,
  ): void {
    const revision = ++this.catalogueRevision;
    this.loadingFilters.set(true);
    this.filterError.set('');
    this.http.get<Response<Option[]>>(BASE + path, { params })
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: result => {
          if (revision !== this.catalogueRevision) return;
          this.loadingFilters.set(false);
          if (result.success) apply(result.data);
          else this.filterError.set(failure);
        },
        error: (error: HttpErrorResponse) => {
          if (revision !== this.catalogueRevision) return;
          this.loadingFilters.set(false);
          this.filterError.set(this.errorMessage(error, failure));
        },
      });
  }

  protected loadReport(): void {
    if (this.loadingFilters() || this.filterError() || this.form.invalid) return;
    const { from, to, teacher, school } = this.form.getRawValue();
    const filters = { from, to, teacher, school };
    this.clearResults();
    if (from > to) {
      this.error.set('La fecha desde debe ser anterior o igual a la fecha hasta.');
      return;
    }

    const revision = this.reportRevision;
    this.loading.set(true);
    this.http.get<Response<{ rows: Row[] }>>(BASE + '/report', { params: filters })
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => {
        if (revision === this.reportRevision) this.loading.set(false);
      })).subscribe({
        next: result => {
          if (revision !== this.reportRevision) return;
          if (!result.success) {
            this.error.set('No se pudo cargar el informe.');
            return;
          }
          this.rows.set(result.data.rows);
          this.shownFilters = filters;
          this.loaded.set(true);
        },
        error: (error: HttpErrorResponse) => {
          if (revision === this.reportRevision) {
            this.error.set(this.errorMessage(error, 'No se pudo cargar el informe.'));
          }
        },
      });
  }

  protected download(): void {
    const filters = this.shownFilters;
    if (!filters || this.exporting() || this.rows().length === 0) return;
    const revision = this.reportRevision;
    this.error.set('');
    this.exporting.set(true);
    this.http.get(BASE + '/export', { params: { ...filters }, responseType: 'blob' })
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.exporting.set(false))).subscribe({
        next: blob => {
          if (revision !== this.reportRevision) return;
          const url = URL.createObjectURL(blob);
          const link = document.createElement('a');
          try {
            link.href = url;
            link.download = 'AsistenciaProfesor_' + filters.from + '_' + filters.to + '.xlsx';
            document.body.appendChild(link);
            link.click();
          } finally {
            link.remove();
            URL.revokeObjectURL(url);
          }
        },
        error: (error: HttpErrorResponse) => {
          if (revision === this.reportRevision) {
            this.error.set(this.errorMessage(error, 'No se pudo exportar el informe.'));
          }
        },
      });
  }

  private clearResults(): void {
    this.reportRevision++;
    this.rows.set([]);
    this.searchTerm.set('');
    this.loaded.set(false);
    this.loading.set(false);
    this.error.set('');
    this.shownFilters = null;
  }

  private errorMessage(error: HttpErrorResponse, fallback: string): string {
    return error.status === 403 ? 'No tienes permiso para consultar Asistencia Profesor.' : fallback;
  }
}
