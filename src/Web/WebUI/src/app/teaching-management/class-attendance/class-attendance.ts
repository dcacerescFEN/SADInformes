import { formatDate } from '@angular/common';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, TemplateRef, computed, inject, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { finalize, Subscription } from 'rxjs';
import { NotificationService } from '../../core/services/notification-service';
import { Search } from '../../shared/components/search';
import { DEFAULT_PAGE_SIZE } from '../../shared/components/page-size-picker';
import { Table, TableColumn } from '../../shared/components/table';

interface Option { value: string; text: string; }

interface Filters {
  sector: string;
  from: string;
  to: string;
  school: string;
  courseStatus: string;
  pendingOnly: boolean;
}

interface Row {
  id: number;
  date: string;
  time: string;
  room: string;
  professor: string;
  attended: boolean;
  observation: string | null;
  user: string;
  type: string;
  subject: string;
  course: string;
  school: string;
  version: string;
}

interface Change {
  id: number;
  version: string;
  attended: boolean;
  observation: string | null;
}

interface Response<T> { success: boolean; data: T; }
interface SaveResult { saved: number; conflicts: number[]; }

const BASE = '/api/reports/teaching-management/class-attendance';
const ALL_SECTORS = [{ value: 'TODOS', text: 'Todos' }];
const OBSERVATIONS: Option[] = [
  { value: 'ausencia', text: 'Ausente' },
  { value: 'hall', text: 'Habría jornada en hall' },
  { value: 'ayudante', text: 'Clase la haría el ayudante' },
  { value: 'terreno', text: 'Clase sería en terreno' },
  { value: 'error', text: 'Error en calendarización' },
  { value: 'ayudante_profesor', text: 'Ayudantía la haría el profesor' },
  { value: 'online', text: 'Clase online' },
];

@Component({
  selector: 'app-class-attendance',
  imports: [FormsModule, ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './class-attendance.html',
  styles: `
    .search-box { width: 20rem; max-width: 100%; }
    .attendance-observation { min-width: 12rem; }
    .attendance-actions { display: grid; grid-template-columns: repeat(2, 1fr); }
  `,
})
export class ClassAttendance {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly notifications = inject(NotificationService);
  private readonly attendCell = viewChild<TemplateRef<unknown>>('attendCell');
  private readonly observationCell = viewChild<TemplateRef<unknown>>('observationCell');
  private readonly searchBox = viewChild(Search);
  private readonly formBuilder = inject(FormBuilder).nonNullable;
  private readonly defaults = this.defaultFilters();
  protected readonly form = this.formBuilder.group({
    sector: this.defaults.sector,
    from: [this.defaults.from, Validators.required],
    to: [this.defaults.to, Validators.required],
    school: this.defaults.school,
    courseStatus: this.defaults.courseStatus,
    pendingOnly: this.defaults.pendingOnly,
  });

  protected readonly sectors = signal<Option[]>(ALL_SECTORS);
  protected readonly schools: Option[] = [
    { value: '', text: 'Todas' },
    { value: 'PREGRADO', text: 'Pregrado' },
    { value: 'POSTGRADO', text: 'Postgrado' },
  ];
  protected readonly courseStatuses: Option[] = [
    { value: 'all', text: 'Todos' },
    { value: 'inProgress', text: 'En curso' },
  ];
  protected readonly attendanceStatuses = [{ value: false, text: 'Todas' }, { value: true, text: 'Sin registrar' }];
  protected readonly observations = OBSERVATIONS;
  protected readonly canEdit = signal(false);
  protected readonly loadingFilters = signal(true);
  protected readonly filterError = signal('');
  protected readonly loading = signal(false);
  protected readonly saving = signal(false);
  protected readonly confirming = signal(false);
  protected readonly busy = computed(() => this.saving() || this.confirming());
  protected readonly exporting = signal(false);
  protected readonly error = signal('');
  protected readonly applied = signal<Filters | null>(null);
  protected readonly rows = signal<Row[]>([]);
  protected readonly total = signal(0);
  protected readonly page = signal(1);
  protected readonly pageSize = signal(DEFAULT_PAGE_SIZE);
  protected readonly drafts = signal<ReadonlyMap<number, Change>>(new Map());
  protected readonly rowId = (row: object) => (row as Row).id;
  protected readonly displayRows = computed(() => this.rows().map((row, index) => ({
    ...row, ...this.drafts().get(row.id),
    number: (this.page() - 1) * this.pageSize() + index + 1,
    date: row.date.split('-').reverse().join('-'),
    time: row.time.slice(0, 5),
  })));
  protected readonly columns = computed<readonly TableColumn[]>(() => [
    { key: 'number', name: '#' },
    { key: 'date', name: 'Fecha', sortable: true },
    { key: 'time', name: 'Hora', sortable: true },
    { key: 'room', name: 'Sala', sortable: true },
    { key: 'professor', name: 'Profesor', sortable: true },
    { key: 'attended', name: 'Asistencia', template: this.attendCell(), sortable: true },
    { key: 'observation', name: 'Observaciones', template: this.observationCell(), sortable: true },
    { key: 'user', name: 'Usuario', sortable: true },
    { key: 'type', name: 'Tipo', sortable: true },
    { key: 'subject', name: 'Clase', sortable: true },
    { key: 'course', name: 'Cátedra', sortable: true },
    { key: 'school', name: 'Escuela', sortable: true },
  ]);

  private search = '';
  private sort = '';
  private descending = false;
  private reportRequest?: Subscription;

  constructor() {
    this.http.get<Response<{ sectors: Option[]; canEdit: boolean }>>(BASE + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.loadingFilters.set(false)))
      .subscribe({
        next: result => {
          if (!result.success) {
            this.filterError.set('No se pudieron cargar los filtros.');
            return;
          }
          this.sectors.set(result.data.sectors);
          this.canEdit.set(result.data.canEdit);
          this.apply(this.form.getRawValue());
        },
        error: () => this.filterError.set('No se pudieron cargar los filtros de Asistencia de Clases.'),
      });
  }

  protected async filter(): Promise<void> {
    if (this.form.invalid || this.loadingFilters() || this.filterError() || this.busy()) return;
    const filters = this.form.getRawValue();
    if (filters.from > filters.to) {
      this.error.set('La fecha desde debe ser anterior o igual a la fecha hasta.');
      return;
    }
    if (await this.confirmDiscard()) this.apply(filters);
  }

  protected async reset(): Promise<void> {
    if (this.loadingFilters() || this.filterError() || this.busy() || !(await this.confirmDiscard())) return;
    const filters = this.defaultFilters();
    this.form.reset(filters);
    this.apply(filters);
  }

  protected updateSearch(term: string): void {
    if (term === this.search) return;
    this.search = term;
    this.changePage(1);
  }

  protected sortBy(sort: { key: string; direction: 'asc' | 'desc' }): void {
    this.sort = sort.key;
    this.descending = sort.direction === 'desc';
  }

  protected changePage(page: number): void {
    this.page.set(page);
    this.refresh();
  }

  protected changePageSize(size: number): void {
    this.pageSize.set(size);
    this.changePage(1);
  }

  protected changeAttendance(row: Row, attended: boolean): void {
    const original = this.rows().find(item => item.id === row.id);
    if (!original) return;
    const observation = original.attended === attended ? original.observation : attended ? null : 'ausencia';
    this.edit(row, attended, observation);
  }

  protected changeObservation(row: Row, observation: string | null): void {
    if (observation) this.edit(row, false, observation);
  }

  protected observationLabel(value: string | null): string {
    return value === 'no_marcada' ? 'No marcada por operador'
      : this.observations.find(option => option.value === value)?.text ?? value ?? '—';
  }

  protected observationValue(value: string | null): string | null {
    return this.observations.some(option => option.value === value) ? value : null;
  }

  protected async save(): Promise<void> {
    const filters = this.applied();
    const drafts = this.drafts();
    if (!this.canEdit() || !filters || drafts.size === 0 || this.busy()) return;
    this.confirming.set(true);
    try {
      const decision = await this.notifications.confirm(
        'Guardar asistencia', `Se actualizarán ${drafts.size} clases.`, 'Guardar', 'Cancelar');
      if (!decision.isConfirmed || this.destroyRef.destroyed || drafts !== this.drafts() || filters !== this.applied()) return;
      this.saving.set(true);
      this.error.set('');
      this.http.post<Response<SaveResult>>(BASE + '/save', { filters, changes: [...drafts.values()] })
        .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.saving.set(false)))
        .subscribe({
          next: result => {
            if (result.success) this.saved(result.data);
            else this.notifications.showError('Asistencia de Clases', 'No se pudieron guardar los cambios.');
          },
          error: (error: HttpErrorResponse) => {
            if (error.status === 409 && error.error?.data?.conflicts) this.saved(error.error.data);
            else this.notifications.showError('Asistencia de Clases',
              error.status === 403 ? 'No tienes permiso para editar la asistencia.' : 'No se pudieron guardar los cambios.');
          },
        });
    } finally {
      this.confirming.set(false);
    }
  }

  protected download(): void {
    const filters = this.applied();
    if (!filters || this.exporting() || this.total() === 0) return;
    this.exporting.set(true);
    this.http.get(BASE + '/export', { params: { ...filters }, responseType: 'blob' })
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.exporting.set(false)))
      .subscribe({
        next: blob => {
          if (filters !== this.applied()) return;
          const url = URL.createObjectURL(blob);
          const link = document.createElement('a');
          try {
            link.href = url;
            link.download = 'AsistenciaClases_' + filters.from + '_' + filters.to + '.xlsx';
            document.body.appendChild(link);
            link.click();
          } finally {
            link.remove();
            URL.revokeObjectURL(url);
          }
        },
        error: () => this.notifications.showError('Asistencia de Clases', 'No se pudo exportar el informe.'),
      });
  }

  protected cancelEdits(): void {
    this.drafts.set(new Map());
  }

  private async confirmDiscard(): Promise<boolean> {
    if (this.drafts().size === 0) return true;
    this.confirming.set(true);
    try {
      const decision = await this.notifications.confirm(
        'Descartar cambios', 'Hay cambios de asistencia pendientes de guardar.', 'Descartar', 'Cancelar');
      return decision.isConfirmed && !this.destroyRef.destroyed;
    } finally {
      this.confirming.set(false);
    }
  }

  private apply(filters: Filters): void {
    this.applied.set(filters);
    this.drafts.set(new Map());
    this.rows.set([]);
    this.total.set(0);
    this.search = '';
    this.searchBox()?.clear();
    this.changePage(1);
  }

  private refresh(): void {
    const filters = this.applied();
    if (!filters) return;
    this.reportRequest?.unsubscribe();
    this.loading.set(true);
    this.error.set('');
    this.reportRequest = this.http.get<Response<{ rows: Row[]; total: number }>>(BASE + '/report', {
      params: { ...filters, page: this.page(), pageSize: this.pageSize(), search: this.search, sort: this.sort, descending: this.descending },
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        this.loading.set(false);
        if (!result.success) {
          this.rows.set([]);
          this.total.set(0);
          this.error.set('No se pudo cargar el informe.');
          return;
        }
        const lastPage = Math.max(1, Math.ceil(result.data.total / this.pageSize()));
        if (this.page() > lastPage) {
          this.changePage(lastPage);
          return;
        }
        this.rows.set(result.data.rows);
        this.total.set(result.data.total);
      },
      error: () => {
        this.loading.set(false);
        this.rows.set([]);
        this.total.set(0);
        this.error.set('No se pudo cargar el informe de Asistencia de Clases.');
      },
    });
  }

  private edit(row: Row, attended: boolean, observation: string | null): void {
    if (!this.canEdit() || this.busy()) return;
    const original = this.rows().find(item => item.id === row.id);
    if (!original) return;
    const drafts = new Map(this.drafts());
    if (original.attended === attended && original.observation === observation) drafts.delete(row.id);
    else if (drafts.size < 500 || drafts.has(row.id)) {
      drafts.set(row.id, { id: row.id, version: drafts.get(row.id)?.version ?? original.version, attended, observation });
    } else {
      this.notifications.showError('Asistencia de Clases', 'Guarda el lote de 500 cambios antes de editar más clases.');
      return;
    }
    this.drafts.set(drafts);
  }

  private saved(result: SaveResult): void {
    this.drafts.set(new Map());
    if (result.conflicts.length) {
      this.notifications.showError('Cambios concurrentes',
        `Se guardaron ${result.saved} de ${result.saved + result.conflicts.length} cambios. Revisa el informe actualizado.`);
    } else {
      this.notifications.showSuccess('Asistencia guardada', `Se procesaron ${result.saved} clases.`);
    }
    this.refresh();
  }

  private defaultFilters(): Filters {
    const today = formatDate(new Date(), 'yyyy-MM-dd', 'en-US');
    return { sector: 'TODOS', from: today, to: today, school: '', courseStatus: 'inProgress', pendingOnly: false };
  }
}
