import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { AuthService } from '../../core/auth/auth-service';
import { NavigationService } from '../../core/navigation/navigation-service';
import { NotificationService } from '../../core/services/notification-service';
import { Search } from '../../shared/components/search';
import { Table, TableAction, TableColumn, TableIcon } from '../../shared/components/table';

interface Option { value: string; text: string; }

type CausalKey =
  | 'aproboMenosUdPrimerSem'
  | 'aproboMenosUdSemNormal'
  | 'aproboMenosUdNuevasSemestre'
  | 'aproboMenosUdSemVerano'
  | 'reprobo2Vez'
  | 'reprobo3Vez'
  | 'reprobo4Vez'
  | 'reproboMas100Ud'
  | 'ausencia'
  | 'masDe8Anios';

interface Causal { readonly key: CausalKey; readonly label: string; }

interface Row extends Record<CausalKey, boolean> {
  studentCode: string;
  name: string;
  career: string;
  situation: string;
  confirmed: boolean;
  responsible: string;
  confirmedAt: string;
}

interface Filters { periods: Option[]; }
interface Report { period: string; rows: Row[]; }
interface SaveResult { emailSent: boolean; message: string; }

type SaveMode = 'confirm' | 'no-confirm' | 'edit';

const BASE = '/api/reports/regulation/causal-elimination';
const EDIT_PERMISSION = 'REPORT_EDIT_CAUSAL_CONFIRMATION';
const EMPTY_MESSAGE = 'No existen registros para los períodos seleccionados.';
const EDIT_REQUIRES_CAUSAL = 'Debe seleccionar al menos una causal o utilizar No Confirmar.';
const FILTERS_ERROR = 'No se pudieron cargar los filtros.';
const REPORT_ERROR = 'No se pudo cargar el informe.';
const SAVE_ERROR = 'No fue posible guardar la revisión de causales.';
const SUCCESS_TITLE = 'Causal de eliminación';
const STUDENT_SECTION = 'grade-reports/commission-academic-report';

/** Legacy grid columns, in the same order as CausalEliminacion.aspx. */
const CAUSALS: readonly Causal[] = [
  { key: 'aproboMenosUdPrimerSem', label: 'Ud 1er Sem.' },
  { key: 'aproboMenosUdSemNormal', label: 'Ud Sem. Normal' },
  { key: 'aproboMenosUdNuevasSemestre', label: 'Ud Nuevas Sem. Normal' },
  { key: 'aproboMenosUdSemVerano', label: 'Ud Sem. Verano' },
  { key: 'reprobo2Vez', label: 'Rep. 2a Vez' },
  { key: 'reprobo3Vez', label: 'Rep. 3a Vez' },
  { key: 'reprobo4Vez', label: 'Rep. 4a Vez' },
  { key: 'reproboMas100Ud', label: 'Más de 100 Ud Rep.' },
  { key: 'ausencia', label: 'Ausencia' },
  { key: 'masDe8Anios', label: 'Más de 8 Años' },
];

function causalsOf(row: Row): Record<CausalKey, boolean> {
  const values = {} as Record<CausalKey, boolean>;
  for (const causal of CAUSALS) values[causal.key] = row[causal.key] === true;
  return values;
}

function emptyCausals(): Record<CausalKey, boolean> {
  const values = {} as Record<CausalKey, boolean>;
  for (const causal of CAUSALS) values[causal.key] = false;
  return values;
}

function hasCausal(values: Record<CausalKey, boolean>): boolean {
  return CAUSALS.some(causal => values[causal.key] === true);
}

function isChecked(value: boolean): readonly TableIcon[] {
  return value ? [{ icon: 'bi-check-circle-fill', label: '', cssClass: 'table-icon-success' }] : [];
}

const CONFIRM_ACTION: TableAction = {
  icon: 'bi-check-lg',
  label: 'Confirmar',
  ariaLabel: () => 'Confirmar',
  actionKey: 'confirm',
  iconOnly: true,
  cssClass: 'btn btn-sm btn-outline-success',
  visible: row => !(row as Row).confirmed,
};
const NO_CONFIRM_ACTION: TableAction = {
  icon: 'bi-x-lg',
  label: 'No Confirmar',
  ariaLabel: () => 'No Confirmar',
  actionKey: 'no-confirm',
  iconOnly: true,
  cssClass: 'btn btn-sm btn-outline-danger',
  visible: row => !(row as Row).confirmed,
};
const EDIT_ACTION: TableAction = {
  icon: 'bi-pencil',
  label: 'Editar confirmación causal',
  actionKey: 'edit',
  iconOnly: true,
  cssClass: 'btn btn-sm btn-outline-primary',
};
const CONFIRMED_STATUS_ACTION: TableAction = {
  label: row => (hasCausal(causalsOf(row as Row)) ? 'CONFIRMADO' : 'CONFIRMADO SIN CAUSAL'),
  actionKey: 'confirmed',
  cssClass: 'btn btn-sm btn-link text-success fw-semibold text-decoration-none',
  ariaLabel: row => (hasCausal(causalsOf(row as Row)) ? 'Confirmado' : 'Confirmado sin causal'),
  visible: row => (row as Row).confirmed,
};

@Component({
  selector: 'app-causal-elimination',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="container-fluid px-0 py-4">
      <div class="page-header">
        <div>
          <h1 class="page-title">
            <i class="bi bi-exclamation-octagon" aria-hidden="true"></i>
            Causal de eliminación
          </h1>
          <p class="page-subtitle mb-0">Alumnos regulares que tienen en el período al menos una
            causal de eliminación.</p>
        </div>
      </div>

      <div class="form-section mb-3">
        <h2 class="section-title"><i class="bi bi-funnel" aria-hidden="true"></i>Filtros</h2>
        <form [formGroup]="form" data-filter-form (ngSubmit)="submit()">
          <div class="row g-3 align-items-end">
            <div class="col-lg-3 col-md-6">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="causal-period">Período</label>
                <ng-select id="causal-period" formControlName="period" data-filter="period"
                  [items]="periods()" bindLabel="text" bindValue="value" [clearable]="false"
                  class="form-select ng-select-custom" appendTo="body" />
              </div>
            </div>
            <div class="col-auto">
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
      @if (actionError()) { <div class="alert alert-warning" role="alert">{{ actionError() }}</div> }

      @if (!error() && !loadingFilters()) {
        <div class="form-section">
          <h2 class="section-title"><i class="bi bi-table" aria-hidden="true"></i>Resultados</h2>
          <div class="d-flex justify-content-end mb-3">
            <div class="search-box"><app-search (search)="searchTerm.set($event)" /></div>
          </div>
          <app-table [loading]="loading() || !loaded()" aria-label="Causal de eliminación"
            [data]="rows()" [columns]="columns()" [searchTerm]="searchTerm()"
            [showSummary]="false" [showRowNumber]="false" (actionEvent)="handleAction($event)" />
          @if (!loading() && loaded() && rows().length === 0) {
            <p class="fw-semibold mt-3 mb-0" data-empty="causal-elimination">{{ emptyMessage }}</p>
          }
          <p class="fw-semibold mt-3 mb-0">Total: {{ rows().length }}</p>
        </div>
      }

      <section class="form-section mt-3" data-abbreviations>
        <h2 class="section-title"><i class="bi bi-info-circle" aria-hidden="true"></i>Abreviaturas</h2>
        <p class="mb-0 small">
          <strong>Ud 1er Sem.:</strong> aprobó menos de 14 Ud en el primer semestre.<br>
          <strong>Ud 1er Año:</strong> aprobó menos de 44 Ud en el primer año si es IICG o menos de 48 Ud si es IC.<br>
          <strong>Ud Sem. Normal:</strong> aprobó menos de 20 Ud obligatorias/electivas en un semestre normal.<br>
          <strong>Ud Sem. Verano:</strong> aprobó menos de 10 Ud obligatorias/electivas en un semestre de Verano, si es IC, 8 si es IICG.<br>
          <strong>Rep. 2a vez:</strong> tiene al menos una cátedra reprobada 2 veces.<br>
          <strong>Rep. 3a vez:</strong> tiene al menos una cátedra reprobada 3 veces.<br>
          <strong>Rep. 4a vez:</strong> tiene al menos una cátedra reprobada 4 veces.<br>
          <strong>Más de 100 Ud Rep.:</strong> ha reprobado más de 100 Ud en el transcurso de la carrera.<br>
          <strong>Ausencia:</strong> no ha inscrito asignaturas en más de 2 semestres consecutivos o 4 alternados.<br>
          <strong>Más de 8 Años:</strong> han transcurrido más de 8 años desde que ingresó a la carrera.
        </p>
      </section>

      @if (modalOpen()) {
        @if (selectedRow(); as row) {
          <div class="modal fade show d-block" tabindex="-1" role="dialog" aria-modal="true"
            aria-labelledby="causal-modal-title" data-causal-modal (click)="closeModal()">
            <div class="modal-dialog modal-dialog-centered" (click)="$event.stopPropagation()">
              <div class="modal-content">
                <div class="modal-header">
                  <h2 class="modal-title h5" id="causal-modal-title">
                    {{ modalMode() === 'edit'
                      ? 'Editar confirmación de causal'
                      : 'Confirmar causal de eliminación' }}
                  </h2>
                  <button type="button" class="btn-close" aria-label="Cerrar"
                    (click)="closeModal()"></button>
                </div>
                <form [formGroup]="modalForm" (ngSubmit)="saveModal()">
                  <div class="modal-body">
                    <p class="mb-1"><strong>Alumno</strong> {{ row.name }} ({{ row.studentCode }})</p>
                    <p class="mb-3"><strong>Período</strong> {{ form.controls.period.value }}</p>
                    @for (causal of causals; track causal.key) {
                      <div class="form-check">
                        <input class="form-check-input" type="checkbox"
                          [id]="'causal-' + causal.key" [formControlName]="causal.key" />
                        <label class="form-check-label" [for]="'causal-' + causal.key">
                          {{ causal.label }}
                        </label>
                      </div>
                    }
                    @if (modalError()) {
                      <div class="alert alert-warning mt-3 mb-0" role="alert">{{ modalError() }}</div>
                    }
                  </div>
                  <div class="modal-footer">
                    <button type="submit" class="btn btn-primary" data-action="save"
                      [disabled]="saving()">
                      <i class="bi bi-save me-1" aria-hidden="true"></i>
                      {{ saving() ? 'Guardando…' : 'Guardar' }}
                    </button>
                    <button type="button" class="btn btn-secondary" data-action="cancel"
                      [disabled]="saving()" (click)="closeModal()">Cancelar</button>
                  </div>
                </form>
              </div>
            </div>
          </div>
          <div class="modal-backdrop fade show"></div>
        }
      }
    </div>
  `,
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class CausalElimination implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly navigation = inject(NavigationService);
  private readonly auth = inject(AuthService);
  private readonly notification = inject(NotificationService);
  readonly form = inject(FormBuilder).nonNullable.group({ period: '' });
  protected readonly modalForm = inject(FormBuilder).nonNullable.group(
    Object.fromEntries(CAUSALS.map(causal => [causal.key, false])) as Record<CausalKey, boolean>,
  );
  protected readonly causals = CAUSALS;
  protected readonly emptyMessage = EMPTY_MESSAGE;
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const edit = this.hasEditPermission();
    const actions: TableAction[] = [
      CONFIRM_ACTION,
      NO_CONFIRM_ACTION,
      { ...EDIT_ACTION, visible: row => edit
        && (row as Row).confirmed && hasCausal(causalsOf(row as Row)) },
      CONFIRMED_STATUS_ACTION,
    ];
    return [
      {
        key: 'studentCode', name: 'Código', sortable: true,
        link: row => this.navigation.studentDetailUrl((row as Row).studentCode, STUDENT_SECTION),
      },
      { key: 'name', name: 'Nombre', sortable: true },
      { key: 'career', name: 'Carrera', sortable: true },
      { key: 'situation', name: 'Situación', sortable: true },
      ...CAUSALS.map(causal => ({
        key: causal.key,
        name: causal.label,
        icons: (row: object) => isChecked((row as Row)[causal.key] === true),
      })),
      { key: 'actions', name: 'Acciones', additionalActions: actions },
      { key: 'responsible', name: 'Responsable', sortable: true },
      { key: 'confirmedAt', name: 'Fecha Confirmación', sortable: true },
    ];
  });
  protected readonly periods = signal<Option[]>([]);
  protected readonly rows = signal<Row[]>([]);
  protected readonly searchTerm = signal('');
  protected readonly loadingFilters = signal(false);
  protected readonly loading = signal(false);
  protected readonly loaded = signal(false);
  protected readonly error = signal('');
  protected readonly actionError = signal('');
  protected readonly modalOpen = signal(false);
  protected readonly modalMode = signal<'confirm' | 'edit'>('confirm');
  protected readonly selectedRow = signal<Row | null>(null);
  protected readonly modalError = signal('');
  protected readonly saving = signal(false);

  ngOnInit(): void {
    this.loadFilters();
  }

  protected submit(): void {
    if (this.loading() || this.loadingFilters()) return;
    this.searchTerm.set('');
    this.loadReport();
  }

  protected handleAction(event: {
    id: string | number | null | undefined;
    actionKey: string;
  }): void {
    const row = this.rows().find(item => item.studentCode === String(event.id ?? ''));
    if (!row) return;
    if (event.actionKey === 'confirm') this.openModal(row, 'confirm');
    if (event.actionKey === 'edit') this.openModal(row, 'edit');
    if (event.actionKey === 'no-confirm') this.askNoConfirm(row);
  }

  protected openModal(row: Row, mode: 'confirm' | 'edit'): void {
    if (this.saving()) return;
    if (mode === 'edit' && !this.canEditRow(row)) return;
    this.modalForm.setValue(causalsOf(row));
    this.modalError.set('');
    this.selectedRow.set(row);
    this.modalMode.set(mode);
    this.modalOpen.set(true);
  }

  protected closeModal(): void {
    if (this.saving()) return;
    this.modalOpen.set(false);
    this.modalError.set('');
    this.selectedRow.set(null);
  }

  protected saveModal(): void {
    const row = this.selectedRow();
    const mode = this.modalMode();
    if (!row || this.saving()) return;
    const causals = this.modalForm.getRawValue();
    if (mode === 'edit' && !hasCausal(causals)) {
      this.modalError.set(EDIT_REQUIRES_CAUSAL);
      return;
    }
    this.save(row, mode, causals);
  }

  private askNoConfirm(row: Row): void {
    if (this.saving()) return;
    const period = this.form.controls.period.value;
    void this.notification.confirm(
      'No confirmar causal de eliminación',
      `¿Confirma que el alumno ${row.studentCode} no tiene causales de eliminación en el período ${period}?`,
      'Sí, no confirmar',
      'Cancelar',
    ).then(result => {
      if (!result.isConfirmed) return;
      this.save(row, 'no-confirm', emptyCausals());
    });
  }

  private save(row: Row, mode: SaveMode, causals: Record<CausalKey, boolean>): void {
    if (this.saving()) return;
    this.saving.set(true);
    this.modalError.set('');
    this.actionError.set('');
    this.http.post<{ success: boolean; data: SaveResult }>(BASE + '/confirm', {
      studentCode: row.studentCode,
      period: this.form.controls.period.value,
      mode,
      ...causals,
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        this.saving.set(false);
        if (!result.success || !result.data) {
          this.showSaveError();
          return;
        }
        this.rows.update(rows => rows.map(item => item.studentCode === row.studentCode
          ? { ...item, ...causals, confirmed: true }
          : item));
        this.modalOpen.set(false);
        this.selectedRow.set(null);
        this.notification.showSuccess(SUCCESS_TITLE, result.data.message);
      },
      error: () => {
        this.saving.set(false);
        this.showSaveError();
      },
    });
  }

  private showSaveError(): void {
    if (this.modalOpen()) {
      this.modalError.set(SAVE_ERROR);
      return;
    }
    this.actionError.set(SAVE_ERROR);
  }

  private canEditRow(row: Row): boolean {
    return this.hasEditPermission() && row.confirmed && hasCausal(causalsOf(row));
  }

  private hasEditPermission(): boolean {
    return this.auth.hasPermission(EDIT_PERMISSION);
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
          const periods = result.data.periods ?? [];
          this.periods.set(periods);
          this.form.controls.period.setValue(periods[0]?.value ?? '');
          // Legacy loaded the report on entry with the default period.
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
    this.http.get<{ success: boolean; data: Report }>(BASE + '/report', {
      params: { period: this.form.controls.period.value },
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        this.loading.set(false);
        this.loaded.set(true);
        if (!result.success || !result.data) {
          this.rows.set([]);
          this.error.set(REPORT_ERROR);
          return;
        }
        this.rows.set(result.data.rows.map(row => ({ ...row })));
      },
      error: () => {
        this.loading.set(false);
        this.loaded.set(true);
        this.rows.set([]);
        this.error.set(REPORT_ERROR);
      },
    });
  }
}
