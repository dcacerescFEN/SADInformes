import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { takeUntil } from 'rxjs';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface Period { value: string; text: string; }
interface Filters { periods: Period[]; defaultPeriod: string | null; }
interface ApiResponse<T> { success: boolean; data?: T; }
interface Professor {
  personCode: string;
  firstName: string;
  middleName: string;
  firstLastName: string;
  secondLastName: string;
  fenEmail: string;
  personalEmail: string;
}
interface Report { period: string; rows: Professor[]; }

const BASE = '/api/reports/see/part-time-professors';
const COLUMNS: readonly TableColumn[] = [
  { key: 'personCode', name: 'Cod_Persona', sortable: true, renderUrlAsText: true },
  { key: 'firstName', name: 'Nombre1', sortable: true, renderUrlAsText: true },
  { key: 'middleName', name: 'Nombre2', sortable: true, renderUrlAsText: true },
  { key: 'firstLastName', name: 'Apellido1', sortable: true, renderUrlAsText: true },
  { key: 'secondLastName', name: 'Apellido2', sortable: true, renderUrlAsText: true },
  { key: 'fenEmail', name: 'MailFEN', sortable: true },
  { key: 'personalEmail', name: 'MailPersonal', sortable: true },
];

@Component({
  selector: 'app-see-part-time-professors',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './part-time-professors.html',
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class SeePartTimeProfessors implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly columns = COLUMNS;
  protected readonly period = new FormControl<string | null>(null);
  protected readonly periods = signal<Period[]>([]);
  protected readonly report = signal<Report | null>(null);
  protected readonly loadingFilters = signal(true);
  protected readonly filtersError = signal(false);
  protected readonly loading = signal(false);
  protected readonly exporting = signal(false);
  protected readonly error = signal('');
  protected readonly searchTerm = signal('');

  ngOnInit(): void {
    this.period.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.exporting.set(false);
      this.loadReport();
    });
    this.loadFilters();
  }

  protected loadFilters(): void {
    this.loadingFilters.set(true);
    this.filtersError.set(false);
    this.http.get<ApiResponse<Filters>>(BASE + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loadingFilters.set(false);
          if (!response.success || !response.data) {
            this.filtersError.set(true);
            return;
          }
          this.periods.set(response.data.periods);
          this.period.setValue(response.data.defaultPeriod);
        },
        error: () => {
          this.loadingFilters.set(false);
          this.filtersError.set(true);
        },
      });
  }

  protected loadReport(): void {
    this.report.set(null);
    this.searchTerm.set('');
    this.error.set('');
    const period = this.period.value;
    this.loading.set(period !== null);
    if (period === null) return;

    this.http.get<ApiResponse<Report>>(BASE + '/report', { params: { period } })
      .pipe(takeUntil(this.period.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loading.set(false);
          if (response.success && response.data) this.report.set(response.data);
          else this.error.set('No se pudo cargar el informe.');
        },
        error: () => {
          this.loading.set(false);
          this.error.set('No se pudo cargar el informe.');
        },
      });
  }

  protected exportExcel(): void {
    const report = this.report();
    if (!report?.rows.length || this.exporting()) return;

    this.error.set('');
    this.exporting.set(true);
    this.http.get(BASE + '/export', { params: { period: report.period }, responseType: 'blob' })
      .pipe(takeUntil(this.period.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: file => {
          this.exporting.set(false);
          const url = URL.createObjectURL(file);
          const link = document.createElement('a');
          link.href = url;
          link.download = `ProfesoresPartTime-${report.period}.xlsx`;
          link.click();
          setTimeout(() => URL.revokeObjectURL(url), 0);
        },
        error: () => {
          this.exporting.set(false);
          this.error.set('No se pudo exportar el informe.');
        },
      });
  }
}
