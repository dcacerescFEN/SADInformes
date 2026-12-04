import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpClient, HttpParams } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface Option { value: string; text: string; }
interface Filters { periods: Option[]; careers: Option[]; states: string[]; }
interface Row { career: string; mention: string; state: string; students: number; }
interface Report { period: string; rows: Row[]; total: number; }
interface Envelope<T> { success: boolean; data: T; }

const BASE = '/api/reports/ceremony/registration-summary';
const COLUMNS: readonly TableColumn[] = [
  { key: 'career', name: 'Carrera', sortable: true },
  { key: 'mention', name: 'Mención', sortable: true },
  { key: 'state', name: 'Estado', sortable: true },
  { key: 'students', name: 'Alumnos', sortable: true },
];
const STATE_CLASSES: Record<string, string> = {
  PENDIENTE: 'text-bg-warning', 'PRE CONFIRMADO': 'text-bg-info',
  CONFIRMADO: 'text-bg-success', POSPUESTO: 'text-bg-secondary',
  RENUNCIADO: 'text-bg-danger', 'NO CONFIRMADO': 'text-bg-dark',
  'SIN RESPUESTA': 'text-bg-primary',
};

@Component({
  selector: 'app-ceremony-registration-summary',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="container-fluid px-0 py-4">
      <div class="page-header">
        <div class="d-flex flex-wrap justify-content-between align-items-center gap-3">
          <div>
            <h1 class="page-title"><i class="bi bi-bar-chart" aria-hidden="true"></i>
              Resumen de Inscripción a la Ceremonia</h1>
            <p class="page-subtitle mb-0">Cantidad de alumnos por carrera, mención y estado.</p>
          </div>
          <div data-period-filter [formGroup]="form">
            <div class="ng-select-container-custom">
              <label class="floating-label" for="summary-period">Período</label>
              <ng-select id="summary-period" formControlName="period" [items]="filters().periods"
                bindLabel="text" bindValue="value" [clearable]="false"
                class="form-select ng-select-custom summary-period" appendTo="body" />
            </div>
          </div>
        </div>
      </div>
      @if (error()) { <div class="alert alert-warning" role="alert">{{ error() }}</div> }
      @if (loading()) { <p role="status">Cargando resumen…</p> }
      @if (loaded()) {
        <div class="form-section">
          <h2 class="section-title"><i class="bi bi-table" aria-hidden="true"></i>Resultados</h2>
          <div class="d-flex justify-content-end mb-3">
            <div class="search-box"><app-search (search)="searchTerm.set($event)" /></div>
          </div>
          <app-table [loading]="loading()" aria-label="Resumen de Inscripción a la Ceremonia"
            [data]="rows()" [columns]="columns" [searchTerm]="searchTerm()"
            [showSummary]="false" [showRowNumber]="false" />
          <p class="fw-semibold mt-3 mb-0">Total filas: {{ rows().length }} · Alumnos: {{ total() }}</p>
        </div>
      }
    </div>
  `,
  styles: '.search-box { width: 20rem; max-width: 100%; } .summary-period { min-width: 18rem; }',
})
export class CeremonyRegistrationSummary implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);
  readonly form = this.formBuilder.nonNullable.group({ period: '' });
  protected readonly filters = signal<Filters>({ periods: [], careers: [], states: [] });
  protected readonly rows = signal<Row[]>([]);
  protected readonly total = signal(0);
  protected readonly loading = signal(false);
  protected readonly loaded = signal(false);
  protected readonly error = signal('');
  protected readonly searchTerm = signal('');
  protected readonly columns = COLUMNS;
  readonly stateClass = (state: string): string => STATE_CLASSES[state] ?? 'text-bg-light border';

  constructor() {
    this.form.controls.period.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.loadReport());
  }

  ngOnInit(): void { this.loadFilters(); }

  private loadFilters(): void {
    this.http.get<Envelope<Filters>>(BASE + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: result => {
          if (!result.success || !result.data) { this.error.set('No se pudieron cargar los filtros.'); return; }
          this.filters.set(result.data);
          const period = result.data.periods[0]?.value ?? '';
          this.form.patchValue({ period });
          if (period) this.loadReport();
        },
        error: () => this.error.set('No se pudieron cargar los filtros.'),
      });
  }

  protected loadReport(): void {
    const period = this.form.controls.period.value;
    if (!period || this.loading()) return;
    this.loading.set(true);
    this.error.set('');
    this.http.get<Envelope<Report>>(BASE + '/report', { params: new HttpParams().set('period', period) })
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: result => {
          this.loading.set(false);
          if (!result.success || !result.data) { this.error.set('No se pudo cargar el resumen.'); return; }
          this.rows.set(result.data.rows);
          this.total.set(result.data.total);
          this.loaded.set(true);
        },
        error: () => { this.loading.set(false); this.error.set('No se pudo cargar el resumen.'); },
      });
  }
}
