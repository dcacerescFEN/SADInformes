import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { NgSelectModule } from '@ng-select/ng-select';
import { takeUntil } from 'rxjs';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface Professor {
  firstName: string;
  middleName: string;
  firstSurname: string;
  secondSurname: string;
  username: string | null;
  institutionalEmail: string | null;
  personalEmail: string;
  courseCode: string;
  sectionCode: string;
  studentType: string;
}

interface ApiResponse<T> { success: boolean; data?: T; }
interface Filters { periods: string[]; defaultPeriod: string | null; }

const COLUMNS: readonly TableColumn[] = [
  { key: 'firstName', name: 'Primer nombre', sortable: true, renderUrlAsText: true },
  { key: 'middleName', name: 'Segundo nombre', sortable: true, renderUrlAsText: true },
  { key: 'firstSurname', name: 'Primer apellido', sortable: true, renderUrlAsText: true },
  { key: 'secondSurname', name: 'Segundo apellido', sortable: true, renderUrlAsText: true },
  { key: 'username', name: 'Username', sortable: true, renderUrlAsText: true },
  { key: 'institutionalEmail', name: 'Correo FEN', sortable: true, renderUrlAsText: true },
  { key: 'personalEmail', name: 'Correo personal', sortable: true, renderUrlAsText: true },
  { key: 'courseCode', name: 'Cátedra', sortable: true },
  { key: 'sectionCode', name: 'Sección', sortable: true },
  { key: 'studentType', name: 'Tipo de alumno', sortable: true },
];

@Component({
  selector: 'app-undergraduate-professors',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './undergraduate-professors.html',
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class UndergraduateProfessors implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly section = inject(ActivatedRoute).snapshot.data['section'] === 'see' ? 'see' : 'nexocomunicacion';
  private readonly base = '/api/reports/' + this.section + '/undergraduate-professors';

  protected readonly columns = COLUMNS;
  protected readonly period = new FormControl<string | null>(null);
  protected readonly periods = signal<string[]>([]);
  protected readonly rows = signal<Professor[] | null>(null);
  protected readonly searchTerm = signal('');
  protected readonly loadingFilters = signal(true);
  protected readonly loadingReport = signal(false);
  protected readonly exporting = signal(false);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.period.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(period => {
      this.exporting.set(false);
      this.loadReport(period);
    });
    this.http.get<ApiResponse<Filters>>(this.base + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loadingFilters.set(false);
          if (!response.success || !response.data) {
            this.error.set('No se pudieron cargar los períodos de pregrado.');
            return;
          }
          const { periods, defaultPeriod } = response.data;
          this.periods.set(periods);
          if (defaultPeriod) this.period.setValue(defaultPeriod);
          if (!periods.length) this.error.set('No hay períodos de pregrado disponibles.');
        },
        error: () => {
          this.loadingFilters.set(false);
          this.error.set('No se pudieron cargar los períodos de pregrado.');
        },
      });
  }

  protected loadReport(period: string | null): void {
    this.rows.set(null);
    this.searchTerm.set('');
    this.error.set('');
    this.loadingReport.set(!!period);
    if (!period) return;

    this.http.get<ApiResponse<{ rows: Professor[] }>>(this.base + '/report', { params: { period } })
      .pipe(takeUntil(this.period.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loadingReport.set(false);
          if (response.success && response.data) {
            this.rows.set(response.data.rows);
          } else {
            this.error.set('No se pudo cargar el listado de profesores.');
          }
        },
        error: () => {
          this.loadingReport.set(false);
          this.error.set('No se pudo cargar el listado de profesores.');
        },
      });
  }

  protected exportExcel(): void {
    const period = this.period.value;
    if (!period || !this.rows()?.length || this.exporting()) return;

    this.error.set('');
    this.exporting.set(true);
    this.http.get(this.base + '/export', { params: { period }, responseType: 'blob' })
      .pipe(takeUntil(this.period.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: blob => {
          this.exporting.set(false);
          const url = URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = url;
          link.download = 'Listado.xlsx';
          link.click();
          setTimeout(() => URL.revokeObjectURL(url), 0);
        },
        error: () => {
          this.exporting.set(false);
          this.error.set('No se pudo exportar el listado de profesores.');
        },
      });
  }
}
