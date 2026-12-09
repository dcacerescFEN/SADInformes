import { TablePagination } from '../../shared/components/table-pagination';
import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgbNavModule } from '@ng-bootstrap/ng-bootstrap';
import { NgSelectModule } from '@ng-select/ng-select';
import { takeUntil } from 'rxjs';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

const BASE = '/api/reports/others/graduate-survey-teachers';

interface Option { value: string; text: string; }
interface Filters { careers: Option[]; periods: Option[]; }
interface Sample {
  rows: { period: string; sample: number; completed: number }[];
  totals: { sample: number; completed: number };
}
interface Ranking {
  key: string;
  name: string;
  columns: string[];
  rows: { name: string; counts: number[]; total: number }[];
}
interface RankingView {
  key: string;
  name: string;
  columns: TableColumn[];
  rows: Record<string, string | number>[];
}
interface ApiResponse<T> { success: boolean; data?: T; }

@Component({
  selector: 'app-graduate-survey-teachers',
  imports: [TablePagination, ReactiveFormsModule, NgbNavModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './graduate-survey-teachers.html',
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class GraduateSurveyTeachers implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly form = inject(FormBuilder).nonNullable.group({
    career: ['', Validators.required],
    from: ['', Validators.required],
    to: ['', Validators.required],
  });
  protected readonly periodFields = [{ key: 'from', label: 'Desde' }, { key: 'to', label: 'Hasta' }];
  protected readonly filters = signal<Filters | null>(null);
  protected readonly sample = signal<Sample | null>(null);
  protected readonly rankings = signal<RankingView[]>([]);
  protected readonly activeRanking = signal('theory');
  protected readonly searchTerm = signal('');
  protected readonly loadingFilters = signal(true);
  protected readonly loadingReport = signal(false);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.form.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.sample.set(null);
      this.rankings.set([]);
      this.searchTerm.set('');
      this.loadingReport.set(false);
      this.error.set('');
    });
    this.http.get<ApiResponse<Filters>>(BASE + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loadingFilters.set(false);
          if (!response.success || !response.data) {
            this.error.set('No se pudieron cargar los filtros.');
            return;
          }
          this.filters.set(response.data);
          const period = response.data.periods[0]?.value ?? '';
          this.form.setValue({ career: response.data.careers[0]?.value ?? '', from: period, to: period }, { emitEvent: false });
          if (!period) this.error.set('No hay períodos de encuesta disponibles.');
        },
        error: () => {
          this.loadingFilters.set(false);
          this.error.set('No se pudieron cargar los filtros.');
        },
      });
  }

  protected show(): void {
    if (this.form.invalid || this.loadingFilters() || this.loadingReport()) return;

    const params = this.form.getRawValue();
    if (params.from > params.to) {
      this.error.set('El período Desde debe ser anterior o igual al período Hasta.');
      return;
    }

    this.error.set('');
    this.sample.set(null);
    this.rankings.set([]);
    this.searchTerm.set('');
    this.activeRanking.set('theory');
    this.loadingReport.set(true);

    this.http.get<ApiResponse<{ sample: Sample; rankings: Ranking[] }>>(BASE + '/report', { params })
      .pipe(takeUntil(this.form.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loadingReport.set(false);
          if (!response.success || !response.data) {
            this.error.set('No se pudieron cargar las estadísticas de profesores.');
            return;
          }
          this.sample.set(response.data.sample);
          this.rankings.set(response.data.rankings.map(ranking => this.toTable(ranking)));
        },
        error: () => {
          this.loadingReport.set(false);
          this.error.set('No se pudieron cargar las estadísticas de profesores.');
        },
      });
  }

  protected selectRanking(key: string): void {
    this.activeRanking.set(key);
    this.searchTerm.set('');
  }

  private toTable(ranking: Ranking): RankingView {
    const periodColumns = ranking.columns.map((name, index) => ({ key: 'period' + index, name, sortable: true }));
    const columns: TableColumn[] = [
      { key: 'name', name: 'Nombre', renderUrlAsText: true, sortable: true },
      ...periodColumns,
      { key: 'total', name: 'Total', sortable: true },
    ];
    const rows = ranking.rows.map(row => ({
      name: row.name,
      ...Object.fromEntries(periodColumns.map((column, index) => [column.key, row.counts[index]])),
      total: row.total,
    }));
    return { key: ranking.key, name: ranking.name, columns, rows };
  }
}
