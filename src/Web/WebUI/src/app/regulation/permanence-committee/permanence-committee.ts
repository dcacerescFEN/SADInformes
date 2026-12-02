import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { NgSelectModule } from '@ng-select/ng-select';
import { AuthService } from '../../core/auth/auth-service';
import { NotificationService } from '../../core/services/notification-service';
import { NavigationService } from '../../core/navigation/navigation-service';
import { Search } from '../../shared/components/search';
import { Table, TableAction, TableColumn } from '../../shared/components/table';
import {
  BASE, EDIT_PERMISSION, EDIT_ROUTE, Filters, OBSERVATION_ENDPOINT, OBSERVATION_ERROR,
  OBSERVATION_MAX_LENGTH, OBSERVATION_SAVED, Option, REPORT_UNAVAILABLE, Report, RowView,
  STUDENT_SECTION, dateStamp, today,
} from './permanence-committee-shared';

const EMPTY_MESSAGE = 'No existen alumnos para los filtros seleccionados.';
const FILTERS_ERROR = 'No se pudieron cargar los filtros.';
const EXPORT_ERROR = 'No se pudo exportar el informe.';
const EMPTY_EXPORT_ERROR = 'No existen registros para exportar.';
const PERIOD_REQUIRED = 'Debe seleccionar el período causal.';

const COLUMNS: readonly TableColumn[] = [
  { key: 'name', name: 'Nombre', sortable: true },
  { key: 'approvedCredits', name: 'Créditos Aprobados', sortable: true },
  { key: 'failedCredits', name: 'Créditos Reprobados', sortable: true },
  { key: 'weightedAverage', name: 'Promedio Pond.', sortable: true },
  { key: 'relativePosition', name: 'Posición Relativa', sortable: true },
  { key: 'fr', name: 'FR', sortable: true },
  { key: 'resolution', name: 'Aprobar/Denegar', sortable: true },
  { key: 'authority', name: 'Resuelve', sortable: true },
];

const OBSERVATION_SAVE: TableAction = {
  icon: 'bi-plus-circle',
  label: 'Agregar observación',
  ariaLabel: () => 'Agregar observación',
  actionKey: 'observation-add',
  iconOnly: true,
  cssClass: 'btn btn-sm btn-outline-success',
};
const OBSERVATION_CLEAR: TableAction = {
  icon: 'bi-eraser',
  label: 'Borrar observación',
  ariaLabel: () => 'Borrar observación',
  actionKey: 'observation-clear',
  iconOnly: true,
  cssClass: 'btn btn-sm btn-outline-danger',
};
function isConfirmed(row: RowView): boolean {
  return row.confirmed === true;
}

/** Row not evaluated yet: opens the editor in add mode. */
const ADD_ACTION: TableAction = {
  icon: 'bi-plus-circle',
  label: 'Agregar',
  ariaLabel: () => 'Agregar',
  actionKey: 'add',
  iconOnly: true,
  cssClass: 'btn btn-sm btn-outline-success',
};

/** Row already evaluated: opens the editor in edit mode. */
const EDIT_ACTION: TableAction = {
  icon: 'bi-pencil-square',
  label: 'Editar',
  ariaLabel: () => 'Editar',
  actionKey: 'edit',
  iconOnly: true,
  cssClass: 'btn btn-sm btn-outline-primary',
};

/** Legacy careers combo always begins with an "all" item whose value is empty. */
function withAll(options: readonly Option[], text: string): Option[] {
  const all = { value: '', text };
  return options.some(option => option.value === '') ? [...options] : [all, ...options];
}

/** The causal period has no "Todos": only the real periods of the procedure are offered. */
function realPeriods(options: readonly Option[]): Option[] {
  return options.filter(option => option.value !== '');
}

function decodeFileName(value: string): string {
  try {
    return decodeURIComponent(value);
  } catch {
    return value;
  }
}

function exportFileName(disposition: string | null, period: string): string {
  const encoded = disposition ? /filename\*=UTF-8''([^;]+)/i.exec(disposition)?.[1] : undefined;
  const plain = disposition ? /filename="?([^";]+)"?/i.exec(disposition)?.[1] : undefined;
  const name = encoded ? decodeFileName(encoded.trim()) : plain?.trim();
  if (name) return name;
  return `evaluacion_comite_permanencia_${period || dateStamp(new Date())}.xlsx`;
}

@Component({
  selector: 'app-permanence-committee',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="container-fluid px-0 py-4">
      <div class="page-header">
        <div class="d-flex flex-wrap justify-content-between align-items-start gap-3">
          <div>
            <h1 class="page-title">
              <i class="bi bi-people" aria-hidden="true"></i>
              Evaluación Comité de Permanencia
            </h1>
            <p class="page-subtitle mb-0">Alumnos evaluados por el comité de permanencia con su
              resolución, autoridad y fecha de comité.</p>
          </div>
          <div class="d-flex flex-wrap gap-2">
            <button type="button" class="btn btn-create" data-action="export"
              (click)="download()"
              [disabled]="exporting() || loadingFilters() || loading()">
              <i class="bi bi-file-earmark-excel me-1" aria-hidden="true"></i>
              {{ exporting() ? 'Descargando…' : 'Exportar Excel' }}
            </button>
          </div>
        </div>
      </div>

      <div class="form-section mb-3">
        <h2 class="section-title"><i class="bi bi-funnel" aria-hidden="true"></i>Filtros</h2>
        <form [formGroup]="form" data-filter-form (ngSubmit)="submit()">
          <div class="row g-3 align-items-end">
            <div class="col-lg-3 col-md-6">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="permanence-period">Período causal</label>
                <ng-select id="permanence-period" formControlName="period" data-filter="period"
                  [items]="periods()" bindLabel="text" bindValue="value" [clearable]="false"
                  class="form-select ng-select-custom" appendTo="body" />
              </div>
            </div>
            <div class="col-lg-3 col-md-6">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="permanence-entry-year">Año de ingreso</label>
                <ng-select id="permanence-entry-year" formControlName="entryYear" data-filter="entryYear"
                  [items]="years()" bindLabel="text" bindValue="value" [clearable]="false"
                  class="form-select ng-select-custom" appendTo="body" />
              </div>
            </div>
            <div class="col-lg-3 col-md-6">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="permanence-career">Carrera</label>
                <ng-select id="permanence-career" formControlName="career" data-filter="career"
                  [items]="careers()" bindLabel="text" bindValue="value" [clearable]="false"
                  class="form-select ng-select-custom" appendTo="body" />
              </div>
            </div>
            <div class="col-lg-3 col-md-6">
              <div class="form-floating">
                <input id="permanence-committee-date" type="date" class="form-control"
                  formControlName="committeeDate" placeholder="Fecha Registro de Comité"
                  data-filter="committeeDate" />
                <label for="permanence-committee-date">Fecha Registro de Comité</label>
              </div>
            </div>
            <div class="col-12 d-flex justify-content-end">
              <button type="submit" class="btn btn-search" data-action="search"
                [disabled]="loadingFilters() || loading()">
                <i class="bi bi-search me-1" aria-hidden="true"></i>Buscar
              </button>
            </div>
          </div>
        </form>
      </div>

      @if (loadingFilters()) { <p role="status">Cargando filtros…</p> }
      @if (error()) { <div class="alert alert-warning" role="alert">{{ error() }}</div> }

      @if (!error() && !loadingFilters()) {
        <div class="form-section">
          <h2 class="section-title"><i class="bi bi-table" aria-hidden="true"></i>Resultados</h2>
          <div class="d-flex justify-content-end mb-3">
            <div class="search-box"><app-search (search)="searchTerm.set($event)" /></div>
          </div>
          <app-table [loading]="loading() || !loaded()" aria-label="Evaluación Comité de Permanencia"
            [data]="rows()" [columns]="columns()" [searchTerm]="searchTerm()" [rowId]="rowId"
            [showSummary]="false" [showRowNumber]="false"
            (actionEvent)="handleAction($event)" />
          @if (!loading() && loaded() && rows().length === 0) {
            <p class="fw-semibold mt-3 mb-0" data-empty="permanence-committee">{{ emptyMessage }}</p>
          }
          <p class="fw-semibold mt-3 mb-0">Total: {{ rows().length }}</p>
        </div>
      }
    </div>
  `,
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class PermanenceCommittee implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly auth = inject(AuthService);
  private readonly navigation = inject(NavigationService);
  private readonly notification = inject(NotificationService);
  private readonly router = inject(Router);
  readonly form = inject(FormBuilder).nonNullable.group({
    period: '',
    entryYear: '',
    career: '',
    committeeDate: today(),
  });
  protected readonly emptyMessage = EMPTY_MESSAGE;
  protected readonly rowId = (row: object): string => {
    const item = row as RowView;
    return item.requestCode || item.studentCode;
  };
  protected readonly columns = computed<readonly TableColumn[]>(() => [
    this.rowActionColumn(),
    {
      key: 'reportLink',
      name: 'Informe Académico Comité',
      sortable: false,
      link: (row: object) => this.navigation.studentDetailUrl(
        (row as RowView).studentCode, STUDENT_SECTION),
    },
    ...COLUMNS,
    {
      key: 'observation',
      name: 'Observación',
      editText: {
        editing: () => this.canEdit(),
        value: (row: object) => this.observationValue(row as RowView),
        maxLength: OBSERVATION_MAX_LENGTH,
        input: (row: object, value: string) => this.setObservationDraft(row as RowView, value),
        actions: this.canEdit() ? [OBSERVATION_SAVE, OBSERVATION_CLEAR] : [],
        audit: (row: object) => (row as RowView).observationAudit || 'Sin observaciones',
        auditLabel: 'Auditoría de observaciones',
      },
    },
    { key: 'updatedAt', name: 'Última modificación', sortable: true },
  ]);
  protected readonly periods = signal<Option[]>([]);
  protected readonly years = signal<Option[]>([]);
  protected readonly careers = signal<Option[]>([]);
  protected readonly rows = signal<RowView[]>([]);
  protected readonly observationDrafts = signal<Record<string, string>>({});
  protected readonly searchTerm = signal('');
  protected readonly loadingFilters = signal(false);
  protected readonly loading = signal(false);
  protected readonly loaded = signal(false);
  protected readonly exporting = signal(false);
  protected readonly error = signal('');
  /** Edit permission gates the row actions and the inline observation. */
  protected readonly canEdit = computed(() => this.auth.hasPermission(EDIT_PERMISSION));

  ngOnInit(): void {
    this.loadFilters();
  }

  protected submit(): void {
    if (this.loading() || this.loadingFilters()) return;
    if (!this.form.controls.period.value) {
      this.error.set(PERIOD_REQUIRED);
      return;
    }
    this.searchTerm.set('');
    this.loadReport();
  }

  /** The edit page receives the row identity plus the filters that produced it. */
  protected handleAction(event: {
    id: string | number | null | undefined;
    actionKey: string;
  }): void {
    const key = String(event.id ?? '');
    const row = this.rows().find(item => this.rowId(item) === key);
    if (!row) return;
    if (event.actionKey === 'observation-add') { this.saveObservation(row, this.observationValue(row)); return; }
    if (event.actionKey === 'observation-clear') { void this.clearObservation(row); return; }
    if (event.actionKey !== 'add' && event.actionKey !== 'edit') return;
    if (!this.canEdit()) return;
    const { period, entryYear, career, committeeDate } = this.form.getRawValue();
    void this.router.navigate([EDIT_ROUTE], {
      queryParams: {
        period,
        entryYear,
        career,
        requestCode: row.requestCode ?? '',
        studentCode: row.studentCode ?? '',
        name: row.name ?? '',
        causalPeriod: row.causalPeriod ?? '',
        mode: event.actionKey,
        committeeDate,
      },
    });
  }

  protected download(): void {
    if (this.exporting() || this.loading() || this.loadingFilters()) return;
    const { period, entryYear, career } = this.form.getRawValue();
    this.exporting.set(true);
    this.error.set('');
    this.http.get(BASE + '/export', {
      params: { period, entryYear, career }, observe: 'response', responseType: 'blob',
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: response => {
        this.exporting.set(false);
        const blob = response.body ?? new Blob();
        if (blob.size === 0) { this.error.set(EMPTY_EXPORT_ERROR); return; }
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        try {
          link.href = url;
          link.download = exportFileName(response.headers.get('content-disposition'), period);
          document.body.appendChild(link);
          link.click();
        } finally {
          link.remove();
          URL.revokeObjectURL(url);
        }
      },
      error: () => {
        this.exporting.set(false);
        this.error.set(EXPORT_ERROR);
      },
    });
  }

  /**
   * Legacy `Aprobar/Denegar` and `Resuelve` columns are plain text: the resolution and
   * authority are chosen in the edit page, so the table no longer decorates them.
   * The first column offers the row action: Agregar or Editar depending on the row state.
   */
  private rowActionColumn(): TableColumn {
    const actions: readonly TableAction[] = this.canEdit()
      ? [
          { ...ADD_ACTION, visible: row => !isConfirmed(row as RowView) },
          { ...EDIT_ACTION, visible: row => isConfirmed(row as RowView) },
        ]
      : [];
    return { key: 'rowAction', name: 'Acciones', additionalActions: actions };
  }

  private loadFilters(): void {
    this.loadingFilters.set(true);
    this.error.set('');
    this.http.get<{ success: boolean; data: Filters }>(BASE + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: result => {
          this.loadingFilters.set(false);
          if (!result.success || !result.data) {
            this.error.set(FILTERS_ERROR);
            return;
          }
          // Years and careers keep the legacy "Todos"/"Todas" item; the causal period does not.
          const periods = realPeriods(result.data.periods ?? []);
          const years = result.data.years ?? [];
          const careers = withAll(result.data.careers ?? [], 'Todas');
          this.periods.set(periods);
          this.years.set(years);
          this.careers.set(careers);
          this.form.setValue({
            period: periods[0]?.value ?? '',
            entryYear: years[0]?.value ?? '',
            career: careers[0]?.value ?? '',
            committeeDate: today(),
          }, { emitEvent: false });
          if (!this.form.controls.period.value) {
            this.error.set(PERIOD_REQUIRED);
            return;
          }
          // Legacy loaded the report on entry with the default filters.
          this.loadReport();
        },
        error: () => {
          this.loadingFilters.set(false);
          this.error.set(FILTERS_ERROR);
        },
      });
  }

  private loadReport(): void {
    this.loading.set(true);
    this.loaded.set(false);
    this.rows.set([]);
    this.error.set('');
    const { period, entryYear, career } = this.form.getRawValue();
    this.http.get<{ success: boolean; data: Report }>(BASE + '/report', {
      params: { period, entryYear, career },
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        this.loading.set(false);
        this.loaded.set(true);
        if (!result.success || !result.data) {
          this.rows.set([]);
          this.error.set(REPORT_UNAVAILABLE);
          return;
        }
        const careerText = this.careerText(result.data.career);
        this.observationDrafts.set({});
        this.rows.set((result.data.rows ?? []).map(row => ({
          ...row, career: careerText,
          reportLink: row.requestCode || 'Ver informe',
          confirmed: Boolean(row.resolution?.trim() && row.authority?.trim()),
        })));
      },
      error: () => {
        this.loading.set(false);
        this.loaded.set(true);
        this.rows.set([]);
        this.error.set(REPORT_UNAVAILABLE);
      },
    });
  }

  private observationValue(row: RowView): string {
    return this.observationDrafts()[this.rowId(row)] ?? row.observation ?? '';
  }

  private setObservationDraft(row: RowView, value: string): void {
    const key = this.rowId(row);
    this.observationDrafts.update(drafts => ({ ...drafts, [key]: value }));
  }

  private saveObservation(row: RowView, observation: string): void {
    this.postObservation(row, observation, OBSERVATION_SAVED);
  }

  private async clearObservation(row: RowView): Promise<void> {
    const result = await this.notification.confirm(
      'Borrar observación',
      `¿Confirma borrar la observación del alumno ${row.studentCode}?`,
      'Borrar', 'Cancelar');
    if (!result.isConfirmed) return;
    this.postObservation(row, '', 'Se borró la observación.');
  }

  private postObservation(row: RowView, observation: string, successMessage: string): void {
    this.http.post<{ success: boolean; data?: { result?: number; message?: string } }>(
      BASE + OBSERVATION_ENDPOINT, {
        codSolicitud: row.requestCode,
        codAlumno: row.studentCode,
        periodoCausal: row.causalPeriod || this.form.controls.period.value,
        observacion: observation,
      }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        if (!result.success) { this.error.set(OBSERVATION_ERROR); return; }
        if (result.data?.result !== 1) {
          this.notification.showError('Observación',
            result.data?.message || OBSERVATION_ERROR);
          return;
        }
        const key = this.rowId(row);
        this.rows.update(rows => rows.map(item => this.rowId(item) === key
          ? { ...item, observation }
          : item));
        this.observationDrafts.update(drafts => {
          const next = { ...drafts };
          delete next[key];
          return next;
        });
        this.notification.showSuccess('Observación', result.data?.message ?? successMessage);
      },
      error: () => this.error.set(OBSERVATION_ERROR),
    });
  }

  /** The report returns the career code once; the table shows its legacy label. */
  private careerText(value: string | null | undefined): string {
    const code = (value ?? '').trim();
    const option = this.careers().find(item => item.value === code);
    return option?.text ?? code;
  }
}
