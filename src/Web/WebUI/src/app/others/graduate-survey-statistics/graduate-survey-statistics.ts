import { TablePagination } from '../../shared/components/table-pagination';
import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { Subscription } from 'rxjs';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

const BASE = '/api/reports/others/graduate-survey-statistics';

interface Option { value: string; text: string; }
interface Section { key: string; name: string; group: string; }
interface Filters { periods: Option[]; careers: string[]; sections: Section[]; }
interface SampleRow { type: string | null; sample: number; incomplete: number; completed: number; }
interface Sample { rows: SampleRow[]; totals: SampleRow; }
interface SurveyTable { title: string | null; columns: string[]; rows: (string | null)[][]; }
interface TableView {
  title: string | null;
  columns: TableColumn[];
  rows: Record<string, string | null>[];
}
interface ApiResponse<T> { success: boolean; data?: T; }

@Component({
  selector: 'app-graduate-survey-statistics',
  imports: [TablePagination, ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './graduate-survey-statistics.html',
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class GraduateSurveyStatistics implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private sampleRequest?: Subscription;
  private sectionRequest?: Subscription;

  protected readonly scope = inject(FormBuilder).nonNullable.group({ period: '', career: '' });
  protected readonly sectionControl = inject(FormBuilder).nonNullable.control('');
  protected readonly filters = signal<Filters | null>(null);
  protected readonly sample = signal<Sample | null>(null);
  protected readonly tables = signal<TableView[] | null>(null);
  protected readonly searchTerm = signal('');
  protected readonly loadingFilters = signal(true);
  protected readonly loadingSample = signal(false);
  protected readonly loadingSection = signal(false);
  protected readonly filterError = signal('');
  protected readonly sampleError = signal('');
  protected readonly sectionError = signal('');
  protected readonly hasRows = (table: TableView): boolean => table.rows.length > 0;

  ngOnInit(): void {
    this.scope.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.sectionControl.setValue('', { emitEvent: false });
      this.clearSection();
      this.loadSample();
    });
    this.sectionControl.valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(section => this.loadSection(section));

    this.http.get<ApiResponse<Filters>>(BASE + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loadingFilters.set(false);
          if (!response.success || !response.data) {
            this.filterError.set('No se pudieron cargar los filtros.');
            return;
          }
          const filters = response.data;
          this.filters.set(filters);
          this.scope.setValue({ period: filters.periods[0]?.value ?? '', career: filters.careers[0] ?? '' });
          if (!filters.periods.length) this.filterError.set('No hay períodos de encuesta disponibles.');
        },
        error: () => {
          this.loadingFilters.set(false);
          this.filterError.set('No se pudieron cargar los filtros.');
        },
      });
  }

  private loadSample(): void {
    this.sampleRequest?.unsubscribe();
    this.sample.set(null);
    this.loadingSample.set(false);
    this.sampleError.set('');
    const params = this.scope.getRawValue();
    if (!params.period || !params.career) return;

    this.loadingSample.set(true);
    this.sampleRequest = this.http.get<ApiResponse<Sample>>(BASE + '/sample', { params })
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loadingSample.set(false);
          if (response.success && response.data) this.sample.set(response.data);
          else this.sampleError.set('No se pudo cargar la muestra.');
        },
        error: () => {
          this.loadingSample.set(false);
          this.sampleError.set('No se pudo cargar la muestra.');
        },
      });
  }

  private loadSection(section: string): void {
    this.clearSection();
    const params = this.scope.getRawValue();
    if (!section || !params.period || !params.career) return;

    this.loadingSection.set(true);
    this.sectionRequest = this.http.get<ApiResponse<{ tables: SurveyTable[] }>>(
      BASE + '/sections/' + encodeURIComponent(section), { params },
    ).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: response => {
        this.loadingSection.set(false);
        if (response.success && response.data) this.tables.set(response.data.tables.map(table => this.tableView(table)));
        else this.sectionError.set('No se pudo cargar la sección.');
      },
      error: () => {
        this.loadingSection.set(false);
        this.sectionError.set('No se pudo cargar la sección.');
      },
    });
  }

  private clearSection(): void {
    this.sectionRequest?.unsubscribe();
    this.tables.set(null);
    this.searchTerm.set('');
    this.loadingSection.set(false);
    this.sectionError.set('');
  }

  private tableView(table: SurveyTable): TableView {
    const columns = table.columns.map((name, index) => ({
      key: 'column' + index,
      name,
      renderUrlAsText: true,
      multiline: true,
      cellClass: 'text-break',
    }));
    return {
      title: table.title,
      columns,
      rows: table.rows.map(row => Object.fromEntries(columns.map((column, index) => [column.key, row[index]]))),
    };
  }
}
