import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { Subscription } from 'rxjs';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface Option { value: string; text: string; }
interface Filters {
  studentTypes: Option[];
  situations: Option[];
  periods: Option[];
  majors: Option[];
  fields: Option[];
  studentType: string | null;
  showsMajor: boolean;
}
interface Report {
  columns: { key: string; label: string }[];
  rows: Record<string, string | null>[];
}
interface ApiResponse<T> { success: boolean; data?: T; }

const BASE = '/api/reports/others/selective-student-lists';

@Component({
  selector: 'app-selective-student-lists',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './selective-student-lists.html',
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class SelectiveStudentLists implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private filtersRequest?: Subscription;
  private reportRequest?: Subscription;

  protected readonly form = inject(FormBuilder).nonNullable.group({
    studentType: ['', Validators.required],
    situation: ['', Validators.required],
    major: 'Todas',
    entryPeriod: ['', Validators.required],
    graduationPeriod: ['', Validators.required],
    attendedPeriod: ['', Validators.required],
    nameFormat: 'junto',
  });
  protected readonly periodFields = [
    { key: 'entryPeriod', label: 'Período de ingreso' },
    { key: 'graduationPeriod', label: 'Período de egreso' },
    { key: 'attendedPeriod', label: 'Período cursado' },
  ];
  protected readonly nameFormats: Option[] = [
    { value: 'junto', text: 'Como un solo dato' },
    { value: 'separado', text: 'Separado en nombres y apellidos' },
  ];
  protected readonly filters = signal<Filters | null>(null);
  protected readonly selectedFields = signal<ReadonlySet<string>>(new Set());
  protected readonly report = signal<Report | null>(null);
  protected readonly columns = computed<readonly TableColumn[]>(() =>
    (this.report()?.columns ?? []).map(column => ({ key: column.key, name: column.label, sortable: true, renderUrlAsText: true })));
  protected readonly searchTerm = signal('');
  protected readonly loadingFilters = signal(true);
  protected readonly loadingReport = signal(false);
  protected readonly filterError = signal('');
  protected readonly reportError = signal('');

  ngOnInit(): void {
    this.form.controls.studentType.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(studentType => {
      this.form.patchValue({ situation: '', major: 'Todas' }, { emitEvent: false });
      this.loadFilters(studentType);
    });
    this.form.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => this.clearReport());
    this.loadFilters();
  }

  protected setField(field: string, event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    const selection = new Set(this.selectedFields());
    if (checked) selection.add(field);
    else selection.delete(field);
    this.selectedFields.set(selection);
    this.clearReport();
  }

  protected list(): void {
    if (this.form.invalid || this.loadingFilters() || this.loadingReport()) return;

    this.clearReport();
    this.loadingReport.set(true);
    const body = { ...this.form.getRawValue(), fields: [...this.selectedFields()] };
    this.reportRequest = this.http.post<ApiResponse<Report>>(BASE + '/report', body)
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loadingReport.set(false);
          if (response.success && response.data) this.report.set(response.data);
          else this.reportError.set('No se pudo generar la lista de alumnos.');
        },
        error: () => {
          this.loadingReport.set(false);
          this.reportError.set('No se pudo generar la lista de alumnos.');
        },
      });
  }

  private loadFilters(studentType?: string): void {
    this.filtersRequest?.unsubscribe();
    this.loadingFilters.set(true);
    this.filterError.set('');
    this.filtersRequest = this.http.get<ApiResponse<Filters>>(BASE + '/filters', {
      params: studentType ? { studentType } : {},
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: response => {
        this.loadingFilters.set(false);
        if (!response.success || !response.data) {
          this.filterError.set('No se pudieron cargar los filtros.');
          return;
        }

        const filters = response.data;
        this.filters.set(filters);
        const period = filters.periods[0]?.value ?? '';
        const periods = studentType ? {} : { entryPeriod: period, graduationPeriod: period, attendedPeriod: period };
        this.form.patchValue({
          ...periods,
          studentType: filters.studentType ?? '',
          situation: filters.situations[0]?.value ?? '',
        }, { emitEvent: false });
        if (this.form.invalid) this.filterError.set('No hay opciones disponibles para completar los filtros.');
      },
      error: () => {
        this.loadingFilters.set(false);
        this.filterError.set('No se pudieron cargar los filtros.');
      },
    });
  }

  private clearReport(): void {
    this.reportRequest?.unsubscribe();
    this.loadingReport.set(false);
    this.report.set(null);
    this.searchTerm.set('');
    this.reportError.set('');
  }
}
