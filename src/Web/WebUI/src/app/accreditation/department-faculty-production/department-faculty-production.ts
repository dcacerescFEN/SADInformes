import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { takeUntil } from 'rxjs';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface ApiResponse<T> { success: boolean; data?: T; }
interface Filters {
  years: string[];
  departments: { value: string; text: string }[];
}
interface Report {
  metrics: string[];
  rows: { year: string; values: number[] }[];
  totals: number[];
}

const BASE = '/api/reports/accreditation/department-faculty-production';

@Component({
  selector: 'app-department-faculty-production',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './department-faculty-production.html',
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class DepartmentFacultyProduction implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly form = inject(FormBuilder).nonNullable.group({
    from: ['', Validators.required],
    to: ['', Validators.required],
    department: ['', Validators.required],
  });
  protected readonly yearFields = [{ key: 'from', label: 'Desde' }, { key: 'to', label: 'Hasta' }];
  protected readonly filters = signal<Filters | null>(null);
  protected readonly report = signal<Report | null>(null);
  protected readonly searchTerm = signal('');
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const report = this.report();
    const metrics = report?.metrics.map((name, index) => ({
      key: 'metric' + index, name, sortable: true, cellClass: 'text-end',
    })) ?? [];
    return [{ key: 'year', name: 'Año', sortable: true }, ...metrics];
  });
  protected readonly rows = computed(() =>
    (this.report()?.rows ?? []).map(row => this.tableRow(row.year, row.values)));
  protected readonly footer = computed(() => {
    const report = this.report();
    return report?.rows.length ? this.tableRow('Total', report.totals) : null;
  });
  protected readonly loadingFilters = signal(true);
  protected readonly loadingReport = signal(false);
  protected readonly exporting = signal(false);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.form.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.report.set(null);
      this.searchTerm.set('');
      this.loadingReport.set(false);
      this.exporting.set(false);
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
          const year = response.data.years[0];
          const department = response.data.departments[0]?.value;
          if (!year || !department) {
            this.error.set('No hay años o departamentos disponibles en Acreditación.');
            return;
          }

          this.form.setValue({ from: year, to: year, department }, { emitEvent: false });
          this.show();
        },
        error: () => {
          this.loadingFilters.set(false);
          this.error.set('No se pudieron cargar los filtros.');
        },
      });
  }

  protected show(): void {
    if (this.form.invalid || this.loadingFilters() || this.loadingReport() || this.exporting()) return;
    const params = this.form.getRawValue();
    if (params.from > params.to) {
      this.error.set('El año Desde debe ser anterior o igual al año Hasta.');
      return;
    }

    this.report.set(null);
    this.searchTerm.set('');
    this.error.set('');
    this.loadingReport.set(true);
    this.http.get<ApiResponse<Report>>(BASE + '/report', { params })
      .pipe(takeUntil(this.form.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loadingReport.set(false);
          if (response.success && response.data) this.report.set(response.data);
          else this.error.set('No se pudo cargar la producción académica.');
        },
        error: () => {
          this.loadingReport.set(false);
          this.error.set('No se pudo cargar la producción académica.');
        },
      });
  }

  private tableRow(year: string, values: number[]): Record<string, string | number> {
    return { year, ...Object.fromEntries(values.map((value, index) => ['metric' + index, value])) };
  }

  protected download(): void {
    if (!this.report()?.rows.length || this.exporting()) return;
    const params = this.form.getRawValue();
    this.error.set('');
    this.exporting.set(true);
    this.http.get(BASE + '/export', { params, responseType: 'blob' })
      .pipe(takeUntil(this.form.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: workbook => {
          this.exporting.set(false);
          const url = URL.createObjectURL(workbook);
          const link = document.createElement('a');
          link.href = url;
          link.download = `resumen_departamento_${params.from}_${params.to}.xlsx`;
          link.click();
          setTimeout(() => URL.revokeObjectURL(url), 0);
        },
        error: () => {
          this.exporting.set(false);
          this.error.set('No se pudo exportar la tabla 2.3 a Excel.');
        },
      });
  }
}
