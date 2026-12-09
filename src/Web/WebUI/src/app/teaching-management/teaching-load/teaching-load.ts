import { TablePagination } from '../../shared/components/table-pagination';
import { DecimalPipe } from '@angular/common';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgbNavModule } from '@ng-bootstrap/ng-bootstrap';
import { NgSelectModule } from '@ng-select/ng-select';
import { finalize } from 'rxjs';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface Option {
  value: string;
  text: string;
}

interface RankOption extends Option {
  category: string;
}

interface FilterOptions {
  periods: Option[];
  departments: Option[];
  ranks: RankOption[];
}

interface Filters {
  from: string;
  to: string;
  department: string;
  hours: number;
  ranks: string;
}

interface SchoolSummary {
  school: string;
  load: number;
  outsideLoad: number;
}

interface Report {
  rows: Record<string, string | number | null>[];
  schools: SchoolSummary[];
  accreditationRatio: number | null;
  rankedProfessorRatio: number | null;
}

interface Response<T> {
  success: boolean;
  data: T;
}

const BASE = '/api/reports/teaching-management/teaching-load';
const HOURS = [{ value: 0, text: 'Todas las horas' }, { value: 22, text: '22 horas o más' }];
const COLUMNS: readonly TableColumn[] = [
  { key: 'teacher', name: 'Nombre profesor', sortable: true },
  { key: 'department', name: 'Departamento', sortable: true },
  { key: 'category', name: 'Categoría', sortable: true },
  { key: 'rank', name: 'Jerarquía', sortable: true },
  { key: 'hours', name: 'Horas', sortable: true },
  { key: 'accreditation', name: 'AQ/PQ', sortable: true },
  { key: 'undergraduateLoad', name: 'CCA', group: 'Pregrado', sortable: true },
  { key: 'undergraduateOutsideLoad', name: 'CFCA', group: 'Pregrado', sortable: true },
  { key: 'undergraduateEval134', name: 'Ev. 1-3-4', group: 'Pregrado', sortable: true },
  { key: 'undergraduateEval12', name: 'Ev. 1-12', group: 'Pregrado', sortable: true },
  { key: 'fullTimeLoad', name: 'CA', group: 'Postgrado Full-Time', sortable: true },
  { key: 'fullTimeOutsideLoad', name: 'CFCA', group: 'Postgrado Full-Time', sortable: true },
  { key: 'fullTimeEval134', name: 'Ev. 1-3-4', group: 'Postgrado Full-Time', sortable: true },
  { key: 'fullTimeEval12', name: 'Ev. 1-12', group: 'Postgrado Full-Time', sortable: true },
  { key: 'executiveLoad', name: 'CA', group: 'Postgrado Executive', sortable: true },
  { key: 'executiveOutsideLoad', name: 'CFCA', group: 'Postgrado Executive', sortable: true },
  { key: 'executiveEval134', name: 'Ev. 1-3-4', group: 'Postgrado Executive', sortable: true },
  { key: 'executiveEval12', name: 'Ev. 1-12', group: 'Postgrado Executive', sortable: true },
  { key: 'totalLoad', name: 'Carga FEN', group: 'Totales FEN', sortable: true },
  { key: 'totalOutsideLoad', name: 'Fuera de carga FEN', group: 'Totales FEN', sortable: true },
  { key: 'prjIsi', name: 'PRJ ISI', group: 'Publicaciones', sortable: true },
  { key: 'prjInternationalNonIsi', name: 'PRJ internacional no ISI', group: 'Publicaciones', sortable: true },
  { key: 'oci', name: 'OCI', group: 'Publicaciones', sortable: true },
  { key: 'publications', name: 'Total', group: 'Publicaciones', sortable: true },
];

@Component({
  selector: 'app-teaching-load',
  imports: [TablePagination, ReactiveFormsModule, NgSelectModule, NgbNavModule, DecimalPipe, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './teaching-load.html',
  styles: `
    .search-box { width: 20rem; max-width: 100%; }
    .app-tabs { --primary-blue: var(--secondary-blue); }
  `,
})
export class TeachingLoad {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly form = inject(FormBuilder).nonNullable.group({
    from: ['', Validators.required],
    to: ['', Validators.required],
    department: ['', Validators.required],
    hours: [0, Validators.required],
    allRanks: true,
    ranks: [[] as string[]],
  });

  protected readonly columns = COLUMNS;
  protected readonly hours = HOURS;
  protected readonly options = signal<FilterOptions | null>(null);
  protected readonly report = signal<Report | null>(null);
  protected readonly activeTab = signal<'results' | 'summary'>('results');
  protected readonly searchTerm = signal('');
  protected readonly loadingFilters = signal(false);
  protected readonly loading = signal(false);
  protected readonly exporting = signal(false);
  protected readonly filterError = signal('');
  protected readonly error = signal('');
  private shownFilters: Filters | null = null;
  private revision = 0;

  constructor() {
    this.form.valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.clearResults());
    this.loadFilters();
  }

  private loadFilters(): void {
    this.loadingFilters.set(true);
    this.http.get<Response<FilterOptions>>(BASE + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.loadingFilters.set(false))).subscribe({
        next: result => {
          if (!result.success) {
            this.filterError.set('No se pudieron cargar los filtros.');
            return;
          }
          const options = result.data;
          this.options.set(options);
          const period = options.periods[0]?.value ?? '';
          const department = options.departments.find(item => item.value === 'TODOS')?.value
            ?? options.departments[0]?.value ?? '';
          this.form.patchValue({ from: period, to: period, department }, { emitEvent: false });
          if (!period || !department) this.filterError.set('No hay períodos o departamentos disponibles.');
        },
        error: (error: HttpErrorResponse) =>
          this.filterError.set(this.errorMessage(error, 'No se pudieron cargar los filtros.')),
      });
  }

  protected loadReport(): void {
    if (this.loadingFilters() || this.filterError() || this.form.invalid) return;
    const { from, to, department, hours, allRanks, ranks } = this.form.getRawValue();
    this.clearResults();
    if (from > to) {
      this.error.set('El período desde debe ser anterior o igual al período hasta.');
      return;
    }
    if (!allRanks && ranks.length === 0) {
      this.error.set('Selecciona una jerarquía o marca Todas las jerarquías.');
      return;
    }

    const filters = { from, to, department, hours, ranks: allRanks ? '*' : ranks.join('|') };
    const revision = this.revision;
    this.loading.set(true);
    this.http.get<Response<Report>>(BASE + '/report', { params: filters })
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => {
        if (revision === this.revision) this.loading.set(false);
      })).subscribe({
        next: result => {
          if (revision !== this.revision) return;
          if (!result.success) {
            this.error.set('No se pudo cargar el informe.');
            return;
          }
          this.report.set(result.data);
          this.shownFilters = filters;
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
    if (!filters || this.exporting() || !this.report()?.rows.length) return;
    const revision = this.revision;
    this.error.set('');
    this.exporting.set(true);
    this.http.get(BASE + '/export', { params: { ...filters }, responseType: 'blob' })
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.exporting.set(false))).subscribe({
        next: blob => {
          if (revision !== this.revision) return;
          const url = URL.createObjectURL(blob);
          const link = document.createElement('a');
          try {
            link.href = url;
            link.download = 'Docentes_Cargas_Academicas_' + filters.from + '_' + filters.to + '.xlsx';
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
    this.activeTab.set('results');
    this.report.set(null);
    this.searchTerm.set('');
    this.loading.set(false);
    this.error.set('');
    this.shownFilters = null;
  }

  private errorMessage(error: HttpErrorResponse, fallback: string): string {
    return error.status === 403 ? 'No tienes permiso para esta consulta de Cargas Docentes.' : fallback;
  }
}
