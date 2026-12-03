import { NgClass } from '@angular/common';
import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpClient, HttpParams } from '@angular/common/http';
import { ReactiveFormsModule, FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { NgSelectModule } from '@ng-select/ng-select';
import { AuthService } from '../../core/auth/auth-service';
import { Search } from '../../shared/components/search';
import { Table, TableAction, TableColumn } from '../../shared/components/table';

interface Option { value: string; text: string; }
interface Filters { periods: Option[]; careers: Option[]; states: string[]; }
interface Row {
  studentCode: string; name: string; rut: string; studentType: string; mention: string;
  state: string; formDate: string; emailFen: string; emailPersonal: string; mobile: string;
  note: string; updateNumber: string; resolutionDate: string; promotion: string;
  updatedAt: string;
}
interface Report { period: string; state: string; careers: string[]; rows: Row[]; counts: Record<string, number>; }
interface Envelope<T> { success: boolean; data: T; }

const BASE = '/api/reports/ceremony/registration-status';
const STATES = ['TODOS', 'PENDIENTE', 'PRE CONFIRMADO', 'CONFIRMADO', 'POSPUESTO',
  'RENUNCIADO', 'NO CONFIRMADO', 'SIN RESPUESTA'];
const COUNTER_STATES = STATES.slice(1);
const EDIT_ACTION: TableAction = {
  icon: 'bi-pencil-square', label: 'Editar', ariaLabel: () => 'Editar',
  actionKey: 'edit', iconOnly: true, cssClass: 'btn btn-sm btn-outline-primary',
};
const STATE_CLASSES: Record<string, string> = {
  PENDIENTE: 'text-bg-warning',
  'PRE CONFIRMADO': 'text-bg-info',
  CONFIRMADO: 'text-bg-success',
  POSPUESTO: 'text-bg-secondary',
  RENUNCIADO: 'text-bg-danger',
  'NO CONFIRMADO': 'text-bg-dark',
  'SIN RESPUESTA': 'text-bg-primary',
};
const COLUMNS: readonly TableColumn[] = [
  { key: 'name', name: 'Nombre', sortable: true },
  { key: 'rut', name: 'Rut', sortable: true },
  { key: 'studentType', name: 'Tipo Alumno', sortable: true },
  { key: 'mention', name: 'Mención', sortable: true },
  { key: 'state', name: 'Estado', sortable: true, cellBadge: row => ({
    text: String((row as unknown as Row).state ?? ''),
    cssClass: STATE_CLASSES[String((row as unknown as Row).state ?? '')] ?? 'text-bg-light border',
  }) },
  { key: 'formDate', name: 'Fecha Llenó Formulario', sortable: true },
  { key: 'emailFen', name: 'Correo Fen', sortable: true },
  { key: 'emailPersonal', name: 'Correo Personal', sortable: true },
  { key: 'mobile', name: 'Celular', sortable: true },
  { key: 'note', name: 'nota', sortable: true },
  { key: 'updateNumber', name: 'Numero Actualizado', sortable: true },
  { key: 'resolutionDate', name: 'Fecha Resolucion', sortable: true },
  { key: 'promotion', name: 'Promoción', sortable: true },
  { key: 'updatedAt', name: 'Fecha Actualización Funcionario', sortable: true },
];


@Component({
  selector: 'app-ceremony-registration-status',
  imports: [NgClass, ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="container-fluid px-0 py-4">
      <div class="page-header">
        <div class="d-flex flex-wrap justify-content-between align-items-start gap-3">
          <div>
            <h1 class="page-title"><i class="bi bi-award" aria-hidden="true"></i>
              Estado de Inscripción a la Ceremonia</h1>
            <p class="page-subtitle mb-0">Alumnos inscritos en la ceremonia de titulación por período,
              estado y carrera.</p>
          </div>
          <div class="d-flex flex-wrap gap-2">
            <button type="button" class="btn btn-create" data-action="open-add"
              [disabled]="!canEdit()" (click)="openAdd()">
              <i class="bi bi-person-plus me-1" aria-hidden="true"></i>Agregar alumno
            </button>
            <button type="button" class="btn btn-create" data-action="export"
              [disabled]="exporting() || loading() || !loaded()" (click)="download()">
              <i class="bi bi-file-earmark-excel me-1" aria-hidden="true"></i>
              {{ exporting() ? 'Descargando…' : 'Exportar Excel' }}
            </button>
          </div>
        </div>
      </div>

      <div class="form-section mb-3">
        <h2 class="section-title"><i class="bi bi-funnel" aria-hidden="true"></i>Filtros</h2>
        <form [formGroup]="form" (ngSubmit)="submit()">
          <div class="row g-3 align-items-end">
            <div class="col-lg-3 col-md-6">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="ceremony-period">Período</label>
                <ng-select inputId="ceremony-period" formControlName="period" [items]="filters().periods"
                  bindLabel="text" bindValue="value" [clearable]="false" class="form-select ng-select-custom"
                  appendTo="body" />
              </div>
            </div>
            <div class="col-lg-3 col-md-6">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="ceremony-state">Estado</label>
                <ng-select inputId="ceremony-state" formControlName="state" [items]="states()"
                  [clearable]="false" class="form-select ng-select-custom" appendTo="body" />
              </div>
            </div>
            <div class="col-lg-6 col-md-12">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="ceremony-careers">Carreras</label>
                <ng-select inputId="ceremony-careers" formControlName="careers" [items]="filters().careers"
                  bindLabel="text" bindValue="value" [multiple]="true" [clearable]="false"
                  class="form-select ng-select-custom" appendTo="body" />
              </div>
            </div>
            <div class="col-12 d-flex justify-content-end">
              <button type="submit" class="btn btn-search" data-action="search" [disabled]="loading()">
                <i class="bi bi-search me-1" aria-hidden="true"></i>Buscar
              </button>
            </div>
          </div>
        </form>
      </div>

      @if (error()) { <div class="alert alert-warning" role="alert">{{ error() }}</div> }
      @if (loading()) { <p role="status">Cargando informe…</p> }
      @if (loaded()) {
        <div class="form-section">
          <h2 class="section-title"><i class="bi bi-table" aria-hidden="true"></i>Resultados</h2>
          <div class="d-flex justify-content-end mb-3">
            <div class="search-box"><app-search (search)="searchTerm.set($event)" /></div>
          </div>
          <div class="d-flex flex-wrap gap-2 mb-3" data-counters>
            @for (state of counterStates; track state) {
              <span class="badge" [ngClass]="stateClass(state)">{{ state }}: {{ counts()[state] }}</span>
            }
          </div>
          <app-table [loading]="loading()" aria-label="Estado de Inscripción a la Ceremonia"
            [data]="rows()" [columns]="columns()" [rowId]="rowId" [searchTerm]="searchTerm()"
            [showSummary]="false" [showRowNumber]="false" (actionEvent)="handleAction($event)" />
          <p class="fw-semibold mt-3 mb-0">Total: {{ rows().length }}</p>
        </div>
      }
    </div>
  `,
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class CeremonyRegistrationStatus implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);
  readonly form = this.formBuilder.nonNullable.group({
    period: '', state: 'TODOS', careers: [[] as string[]],
  });
  protected readonly filters = signal<Filters>({ periods: [], careers: [], states: [] });
  protected readonly states = signal<string[]>(STATES);
  protected readonly rows = signal<Row[]>([]);
  protected readonly counts = signal<Record<string, number>>({});
  protected readonly loading = signal(false);
  protected readonly loaded = signal(false);
  protected readonly exporting = signal(false);
  private readonly auth = inject(AuthService);
  protected readonly canEdit = computed(() => this.auth.hasPermission('REPORT_EDIT_CEREMONY'));
  protected readonly error = signal('');
  protected readonly counterStates = COUNTER_STATES;
  protected readonly searchTerm = signal('');
  protected readonly rowId = (row: object): string => (row as Row).studentCode;
  protected readonly columns = computed<readonly TableColumn[]>(() => [
    {
      key: 'actions', name: 'Acciones', additionalActions: this.canEdit() ? [EDIT_ACTION] : [],
    },
    ...COLUMNS,
  ]);
  protected periodLabel(): string {
    const period = this.reportState()?.period ?? '';
    return this.filters().periods.find(option => option.value === period)?.text ?? period;
  }

  protected stateClass(state: string): string {
    return STATE_CLASSES[state] ?? "text-bg-light border";
  }
  private readonly reportState = signal<{ period: string; careers: string[]; state: string } | null>(null);

  ngOnInit(): void { this.loadFilters(); }

  protected handleAction(event: { id: string | number | null | undefined; actionKey: string }): void {
    if (event.actionKey !== 'edit') return;
    const row = this.rows().find(item => item.studentCode === String(event.id ?? ''));
    if (!row || !this.canEdit()) return;
    void this.router.navigate(['/ceremony/registration-status/edit'], {
      queryParams: {
        period: this.reportState()?.period ?? '',
        periodLabel: this.periodLabel(),
        studentCode: row.studentCode,
        studentType: row.studentType,
        mention: row.mention,
        name: row.name,
        state: row.state,
        updateNumber: row.updateNumber,
      },
    });
  }

  protected openAdd(): void {
    if (!this.canEdit()) return;
    void this.router.navigate(['/ceremony/registration-status/add'], {
      queryParams: {
        period: this.reportState()?.period ?? '',
        periodLabel: this.periodLabel(),
        careers: this.filters().careers.map(option => option.value).join(','),
      },
    });
  }

  protected submit(): void {
    if (this.loading()) return;
    this.loadReport();
  }

  protected download(): void {
    const state = this.reportState();
    if (!state || this.exporting()) return;
    this.exporting.set(true);
    this.http.get(BASE + '/export', { params: this.params(state), responseType: 'blob' })
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: blob => {
          this.exporting.set(false);
          const url = URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = url;
          link.download = 'Informe de Ceremonia ' + state.period + '.xlsx';
          link.click();
          URL.revokeObjectURL(url);
        },
        error: () => { this.exporting.set(false); this.error.set('No se pudo exportar el informe.'); },
      });
  }

  private loadFilters(): void {
    this.http.get<Envelope<Filters>>(BASE + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: result => {
          if (!result.success || !result.data) { this.error.set('No se pudieron cargar los filtros.'); return; }
          this.filters.set(result.data);
          const period = result.data.periods[0]?.value ?? '';
          const careers = result.data.careers.map(option => option.value);
          this.form.patchValue({ period, careers });
          if (period) this.loadReport();
        },
        error: () => this.error.set('No se pudieron cargar los filtros.'),
      });
  }

  private loadReport(): void {
    const value = this.form.getRawValue();
    if (!value.period || value.careers.length === 0) {
      this.error.set('Seleccione un período y al menos una carrera.');
      return;
    }
    this.loading.set(true);
    this.error.set('');
    const selection = { period: value.period, state: value.state, careers: value.careers };
    this.http.get<Envelope<Report>>(BASE + '/report', { params: this.params(selection) })
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: result => {
          this.loading.set(false);
          if (!result.success || !result.data) { this.error.set('No se pudo cargar el informe.'); return; }
          this.rows.set(result.data.rows);
          this.counts.set(result.data.counts);
          this.reportState.set(selection);
          this.loaded.set(true);
        },
        error: () => { this.loading.set(false); this.error.set('No se pudo cargar el informe.'); },
      });
  }

  private params(selection: { period: string; careers: string[]; state: string }): HttpParams {
    return new HttpParams()
      .set('period', selection.period)
      .set('careers', selection.careers.join(','))
      .set('state', selection.state);
  }
}
