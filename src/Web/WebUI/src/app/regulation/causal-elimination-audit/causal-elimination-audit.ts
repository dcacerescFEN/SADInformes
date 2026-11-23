import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { NavigationService } from '../../core/navigation/navigation-service';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface Option { value: string; text: string; }
interface Filters { periods: Option[]; careers: Option[]; states: Option[]; }
interface Row {
  studentCode: string;
  name: string;
  career: string;
  academicSituation: string;
  causalPeriod: string;
  auditStatus: string;
  confirmedBy: string;
  confirmedAt: string;
}
type RowView = Row;
interface Report {
  period: string;
  career: string;
  state: string;
  rows: Row[];
}

const BASE = '/api/reports/regulation/causal-elimination-audit';
const EMPTY_MESSAGE = 'No existen registros para los filtros seleccionados.';
const COLUMNS: readonly TableColumn[] = [
  { key: 'studentCode', name: 'Alumno', sortable: true },
  { key: 'career', name: 'Carrera', sortable: true },
  { key: 'academicSituation', name: 'Situación Académica', sortable: true },
  { key: 'causalPeriod', name: 'Período Causal', sortable: true },
  { key: 'auditStatus', name: 'Estado Auditoría', sortable: true },
  { key: 'confirmedBy', name: 'Usuario Confirma', sortable: true },
  { key: 'confirmedAt', name: 'Fecha Confirma', sortable: true },
];

/** Legacy combos always begin with an "all" item whose value is empty. */
function withAll(options: readonly Option[], text: string): Option[] {
  const all = { value: '', text };
  return options.some(option => option.value === '') ? [...options] : [all, ...options];
}

function dateStamp(date: Date): string {
  const pad = (value: number) => String(value).padStart(2, '0');
  return `${date.getFullYear()}${pad(date.getMonth() + 1)}${pad(date.getDate())}`;
}

function exportFileName(disposition: string | null, period: string): string {
  const encoded = disposition ? /filename\*=UTF-8''([^;]+)/i.exec(disposition)?.[1] : undefined;
  const plain = disposition ? /filename="?([^";]+)"?/i.exec(disposition)?.[1] : undefined;
  const name = encoded ? decodeFileName(encoded.trim()) : plain?.trim();
  if (name) return name;
  return `auditoria_causal_eliminacion_${period || dateStamp(new Date())}.xlsx`;
}

function decodeFileName(value: string): string {
  try {
    return decodeURIComponent(value);
  } catch {
    return value;
  }
}

@Component({
  selector: 'app-causal-elimination-audit',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="container-fluid px-0 py-4">
      <div class="page-header">
        <div class="d-flex flex-wrap justify-content-between align-items-start gap-3">
          <div>
            <h1 class="page-title">
              <i class="bi bi-clipboard2-check" aria-hidden="true"></i>
              Auditoría interna causal de eliminación
            </h1>
            <p class="page-subtitle mb-0">Auditoría interna que contrasta la situación académica con la
              causal de eliminación confirmada de cada alumno.</p>
          </div>
          <button type="button" class="btn btn-create" data-action="export"
            (click)="download()"
            [disabled]="exporting() || loadingFilters() || loading()">
            <i class="bi bi-file-earmark-excel me-1" aria-hidden="true"></i>
            {{ exporting() ? 'Descargando…' : 'Exportar Excel' }}
          </button>
        </div>
      </div>

      <div class="form-section mb-3">
        <h2 class="section-title"><i class="bi bi-funnel" aria-hidden="true"></i>Filtros</h2>
        <form [formGroup]="form" (ngSubmit)="submit()">
          <div class="row g-3 align-items-end">
            <div class="col-lg-3 col-md-6">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="audit-period">Período causal</label>
                <ng-select id="audit-period" formControlName="period" data-filter="period"
                  [items]="periods()" bindLabel="text" bindValue="value" [clearable]="false"
                  class="form-select ng-select-custom" appendTo="body" />
              </div>
            </div>
            <div class="col-lg-3 col-md-6">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="audit-career">Carrera</label>
                <ng-select id="audit-career" formControlName="career" data-filter="career"
                  [items]="careers()" bindLabel="text" bindValue="value" [clearable]="false"
                  class="form-select ng-select-custom" appendTo="body" />
              </div>
            </div>
            <div class="col-lg-3 col-md-6">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="audit-state">Estado auditoría</label>
                <ng-select id="audit-state" formControlName="state" data-filter="state"
                  [items]="states()" bindLabel="text" bindValue="value" [clearable]="false"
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

      @if (searched() && !error()) {
        <div class="form-section">
          <h2 class="section-title"><i class="bi bi-table" aria-hidden="true"></i>Resultados</h2>
          <div class="d-flex justify-content-end mb-3">
            <div class="search-box"><app-search (search)="searchTerm.set($event)" /></div>
          </div>
          <app-table [loading]="loading() || !loaded()" aria-label="Auditoría causal de eliminación"
            [data]="rows()" [columns]="columns" [searchTerm]="searchTerm()"
            [showSummary]="false" [showRowNumber]="false" />
          @if (!loading() && loaded() && rows().length === 0) {
            <p class="fw-semibold mt-3 mb-0" data-empty="causal-elimination-audit">{{ emptyMessage }}</p>
          }
          <p class="fw-semibold mt-3 mb-0">Total: {{ rows().length }}</p>
        </div>
      }
    </div>
  `,
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class CausalEliminationAudit implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly navigation = inject(NavigationService);
  readonly form = inject(FormBuilder).nonNullable.group({
    period: '', career: '', state: '',
  });
  protected readonly emptyMessage = EMPTY_MESSAGE;
  protected readonly columns = COLUMNS.map(column => column.key === 'studentCode'
    ? {
        ...column,
        link: (row: object) => this.navigation.studentRequestsUrl((row as Row).studentCode),
        subText: (row: object) => (row as Row).name,
      }
    : column);
  protected readonly periods = signal<Option[]>([]);
  protected readonly careers = signal<Option[]>([]);
  protected readonly states = signal<Option[]>([]);
  protected readonly rows = signal<RowView[]>([]);
  protected readonly searchTerm = signal('');
  protected readonly loadingFilters = signal(false);
  protected readonly loading = signal(false);
  protected readonly loaded = signal(false);
  protected readonly searched = signal(false);
  protected readonly exporting = signal(false);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.loadFilters();
  }

  protected submit(): void {
    if (this.loading() || this.loadingFilters()) return;
    const { period, career, state } = this.form.getRawValue();
    this.searched.set(true);
    this.searchTerm.set('');
    this.loadReport({ period, career, state });
  }

  protected download(): void {
    if (this.exporting() || this.loading() || this.loadingFilters()) return;
    const { period, career, state } = this.form.getRawValue();
    this.exporting.set(true);
    this.error.set('');
    this.http.get(BASE + '/export', {
      params: { period, career, state }, observe: 'response', responseType: 'blob',
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: response => {
        this.exporting.set(false);
        const blob = response.body ?? new Blob();
        if (blob.size === 0) { this.error.set('No existen registros para exportar.'); return; }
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
        this.error.set('No se pudo exportar el informe.');
      },
    });
  }

  private loadFilters(): void {
    this.loadingFilters.set(true);
    this.error.set('');
    this.http.get<{ success: boolean; data: Filters }>(BASE + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: result => {
          this.loadingFilters.set(false);
          if (!result.success || !result.data) {
            this.error.set('No se pudieron cargar los filtros.');
            return;
          }
          this.periods.set(withAll(result.data.periods, 'Todos'));
          this.careers.set(withAll(result.data.careers, 'Todas'));
          this.states.set(withAll(result.data.states, 'Todos'));
          // Legacy loaded the audit on entry with the default (all) filters.
          this.submit();
        },
        error: () => {
          this.loadingFilters.set(false);
          this.error.set('No se pudieron cargar los filtros.');
        },
      });
  }

  private loadReport(params: Record<string, string>): void {
    this.loading.set(true);
    this.loaded.set(false);
    this.rows.set([]);
    this.http.get<{ success: boolean; data: Report }>(BASE + '/report', { params })
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: result => {
          this.loading.set(false);
          this.loaded.set(true);
          if (!result.success || !result.data) {
            this.error.set('No se pudo cargar el informe.');
            return;
          }
          this.rows.set(result.data.rows.map(row => ({ ...row })));
        },
        error: () => {
          this.loading.set(false);
          this.loaded.set(true);
          this.rows.set([]);
          this.error.set('No se pudo cargar el informe.');
        },
      });
  }
}
