import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { takeUntil } from 'rxjs';
import { NavigationService } from '../../core/navigation/navigation-service';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface ApiResponse<T> { success: boolean; data?: T; }
interface Metric { count: number; weighted: number; }
interface AuthorTableRow { name: string; personCode: string | null; weighted: number[]; }
interface Report {
  metrics: string[];
  rows: { name: string | null; personCode: string | null; values: Metric[] }[];
  totals: Metric[];
}

const weightedNumber = new Intl.NumberFormat('es-CL', { maximumFractionDigits: 1 });

const BASE = '/api/reports/accreditation/author-publications';

@Component({
  selector: 'app-author-publications',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './author-publications.html',
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class AuthorPublications implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly navigation = inject(NavigationService);
  protected readonly form = inject(FormBuilder).nonNullable.group({
    from: ['', Validators.required],
    to: ['', Validators.required],
  });
  protected readonly yearFields = [{ key: 'from', label: 'Desde' }, { key: 'to', label: 'Hasta' }];
  protected readonly years = signal<string[]>([]);
  protected readonly report = signal<Report | null>(null);
  protected readonly searchTerm = signal('');
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const report = this.report();
    const metrics = report?.metrics.map((name, index): TableColumn => ({
      key: 'metric' + index,
      name,
      sortable: true,
      cellClass: 'text-end',
      subText: row => '(' + weightedNumber.format((row as AuthorTableRow).weighted[index]) + ')',
    })) ?? [];
    return [{
      key: 'name',
      name: 'Nombre',
      sortable: true,
      renderUrlAsText: true,
      link: row => this.navigation.teacherPublicationsUrl((row as AuthorTableRow).personCode ?? ''),
    }, ...metrics];
  });
  protected readonly rows = computed(() =>
    (this.report()?.rows ?? []).map(row => this.tableRow(row.name ?? '', row.values, row.personCode)));
  protected readonly footer = computed(() => {
    const report = this.report();
    return report?.rows.length ? this.tableRow('Docentes: ' + report.rows.length, report.totals) : null;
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
    this.http.get<ApiResponse<{ years: string[] }>>(BASE + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loadingFilters.set(false);
          if (!response.success || !response.data) {
            this.error.set('No se pudieron cargar los años.');
            return;
          }

          this.years.set(response.data.years);
          const year = response.data.years[0];
          if (!year) {
            this.error.set('No hay años disponibles en Acreditación.');
            return;
          }

          this.form.setValue({ from: year, to: year }, { emitEvent: false });
          this.show();
        },
        error: () => {
          this.loadingFilters.set(false);
          this.error.set('No se pudieron cargar los años.');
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
          else this.error.set('No se pudo cargar el resumen de publicaciones.');
        },
        error: () => {
          this.loadingReport.set(false);
          this.error.set('No se pudo cargar el resumen de publicaciones.');
        },
      });
  }

  private tableRow(name: string, values: Metric[], personCode: string | null = null): AuthorTableRow {
    return {
      ...Object.fromEntries(values.map((value, index) => ['metric' + index, value.count])),
      name,
      personCode,
      weighted: values.map(value => value.weighted),
    };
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
          link.download = `publicaciones_autor_${params.from}_${params.to}.xlsx`;
          link.click();
          setTimeout(() => URL.revokeObjectURL(url), 0);
        },
        error: () => {
          this.exporting.set(false);
          this.error.set('No se pudo exportar el resumen a Excel.');
        },
      });
  }
}
