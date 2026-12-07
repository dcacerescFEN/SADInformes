import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { takeUntil } from 'rxjs';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface Option { value: string; text: string; }
interface Filters { periods: Option[]; executives: Option[]; defaultExecutive: string | null; }
interface PendingGradesRow {
  name: string | null;
  studentCode: string;
  courseCode: string;
  courseName: string | null;
  section: string;
  professors: string | null;
}
interface ApiResponse<T> { success: boolean; data?: T; }

const BASE = '/api/reports/others/pending-grades';

@Component({
  selector: 'app-pending-grades',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './pending-grades.html',
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class PendingGrades implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly form = inject(FormBuilder).nonNullable.group({
    period: ['', Validators.required],
    executive: ['', Validators.required],
  });
  protected readonly columns: readonly TableColumn[] = [
    { key: 'name', name: 'Nombre', sortable: true },
    { key: 'studentCode', name: 'Código', sortable: true },
    { key: 'courseCode', name: 'Cátedra', sortable: true },
    { key: 'courseName', name: 'Nombre Cátedra', sortable: true },
    { key: 'section', name: 'Sección', sortable: true },
    { key: 'professors', name: 'Profesor(es)', sortable: true },
  ];
  protected readonly periods = signal<Option[]>([]);
  protected readonly executives = signal<Option[]>([]);
  protected readonly rows = signal<PendingGradesRow[] | null>(null);
  protected readonly searchTerm = signal('');
  protected readonly loadingFilters = signal(true);
  protected readonly loadingReport = signal(false);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.form.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.rows.set(null);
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

          const { periods, executives, defaultExecutive } = response.data;
          this.periods.set(periods);
          this.executives.set(executives);
          this.form.setValue({
            period: periods[0]?.value ?? '',
            executive: defaultExecutive ?? '',
          }, { emitEvent: false });
          if (this.form.invalid) this.error.set('No hay períodos o ejecutivos disponibles.');
        },
        error: () => {
          this.loadingFilters.set(false);
          this.error.set('No se pudieron cargar los filtros.');
        },
      });
  }

  protected detect(): void {
    if (this.loadingFilters() || this.loadingReport() || this.form.invalid) return;

    this.rows.set(null);
    this.searchTerm.set('');
    this.error.set('');
    this.loadingReport.set(true);
    this.http.get<ApiResponse<{ rows: PendingGradesRow[] }>>(BASE + '/report', {
      params: this.form.getRawValue(),
    }).pipe(takeUntil(this.form.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
      next: response => {
        this.loadingReport.set(false);
        if (response.success && response.data) {
          this.rows.set(response.data.rows);
        } else {
          this.error.set('No se pudo cargar el informe.');
        }
      },
      error: () => {
        this.loadingReport.set(false);
        this.error.set('No se pudo cargar el informe.');
      },
    });
  }
}
