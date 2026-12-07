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
  room: string;
  school: string;
}

interface Row {
  date: string;
  course: string | null;
  type: string;
  room: string;
  scheduledClasses: number | null;
  attendance: number | null;
  attendancePercentage: number | null;
  school: string;
}

interface Response<T> {
  success: boolean;
  data: T;
}

const BASE = '/api/reports/teaching-management/room-usage';
const COLUMNS: readonly TableColumn[] = [
  { key: 'date', name: 'Fecha', sortable: true },
  { key: 'course', name: 'Cátedra', sortable: true },
  { key: 'type', name: 'Tipo', sortable: true },
  { key: 'room', name: 'Sala', sortable: true },
  { key: 'scheduledClasses', name: 'Clases programadas', sortable: true },
  { key: 'attendance', name: 'Asistencia', sortable: true },
  { key: 'attendancePercentage', name: 'Porcentaje de asistencia', sortable: true },
  { key: 'school', name: 'Escuela', sortable: true },
];

@Component({
  selector: 'app-room-usage',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './room-usage.html',
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class RoomUsage {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly today = new Intl.DateTimeFormat('sv-SE').format(new Date());
  protected readonly form = inject(FormBuilder).nonNullable.group({
    from: [this.today, Validators.required],
    to: [this.today, Validators.required],
    room: ['%', Validators.required],
    school: ['0', Validators.required],
  });

  protected readonly columns = COLUMNS;
  protected readonly rooms = signal<Option[]>([]);
  protected readonly schools = signal<Option[]>([]);
  protected readonly rows = signal<Row[]>([]);
  protected readonly searchTerm = signal('');
  protected readonly loadingFilters = signal(true);
  protected readonly loading = signal(false);
  protected readonly exporting = signal(false);
  protected readonly loaded = signal(false);
  protected readonly filterError = signal('');
  protected readonly error = signal('');
  private shownFilters: Filters | null = null;
  private revision = 0;

  constructor() {
    this.form.valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.clearResults());
    this.loadFilters();
  }

  protected loadFilters(): void {
    this.filterError.set('');
    this.loadingFilters.set(true);
    this.http.get<Response<{ rooms: Option[]; schools: Option[] }>>(BASE + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.loadingFilters.set(false)))
      .subscribe({
        next: result => {
          if (!result.success) {
            this.filterError.set('No se pudieron cargar los filtros.');
            return;
          }
          this.rooms.set(result.data.rooms);
          this.schools.set(result.data.schools);
        },
        error: (error: HttpErrorResponse) =>
          this.filterError.set(this.errorMessage(error, 'No se pudieron cargar los filtros.')),
      });
  }

  protected loadReport(): void {
    if (this.loadingFilters() || this.filterError() || this.form.invalid) return;
    const filters = this.form.getRawValue();
    this.clearResults();
    if (filters.from > filters.to) {
      this.error.set('La fecha desde debe ser anterior o igual a la fecha hasta.');
      return;
    }

    const revision = this.revision;
    this.loading.set(true);
    this.http.get<Response<{ rows: Row[] }>>(BASE + '/report', { params: { ...filters } })
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => {
        if (revision === this.revision) this.loading.set(false);
      }))
      .subscribe({
        next: result => {
          if (revision !== this.revision) return;
          if (!result.success) {
            this.error.set('No se pudo cargar el informe.');
            return;
          }
          this.rows.set(result.data.rows.map(row => ({
            ...row,
            date: row.date.replace('T', ' ').slice(0, 19),
          })));
          this.shownFilters = filters;
          this.loaded.set(true);
        },
        error: (error: HttpErrorResponse) => {
          if (revision === this.revision) {
            this.error.set(this.errorMessage(error, 'No se pudo cargar el informe.'));
          }
        },
      });
  }

  protected download(): void {
    const filters = this.shownFilters;
    if (!filters || this.exporting() || this.rows().length === 0) return;
    const revision = this.revision;
    this.error.set('');
    this.exporting.set(true);
    this.http.get(BASE + '/export', { params: { ...filters }, responseType: 'blob' })
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.exporting.set(false)))
      .subscribe({
        next: blob => {
          if (revision !== this.revision) return;
          const url = URL.createObjectURL(blob);
          const link = document.createElement('a');
          try {
            link.href = url;
            link.download = 'UsoDeSalas_' + filters.from + '_' + filters.to + '.xlsx';
            document.body.appendChild(link);
            link.click();
          } finally {
            link.remove();
            URL.revokeObjectURL(url);
          }
        },
        error: (error: HttpErrorResponse) => {
          if (revision === this.revision) {
            this.error.set(this.errorMessage(error, 'No se pudo exportar el informe.'));
          }
        },
      });
  }

  private clearResults(): void {
    this.revision++;
    this.rows.set([]);
    this.searchTerm.set('');
    this.loaded.set(false);
    this.loading.set(false);
    this.error.set('');
    this.shownFilters = null;
  }

  private errorMessage(error: HttpErrorResponse, fallback: string): string {
    return error.status === 403 ? 'No tienes permiso para consultar Uso de Salas.' : fallback;
  }
}
