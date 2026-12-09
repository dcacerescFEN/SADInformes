import { HttpClient } from '@angular/common/http';
import {
  ChangeDetectionStrategy, Component, DestroyRef, OnInit, TemplateRef, computed, inject, signal, viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { startWith, takeUntil } from 'rxjs';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface HealthFormRow {
  photoUrl: string;
  name: string | null;
  weight: string | null;
  height: string | null;
  coverage: string;
  contact: string;
  transfer: string;
  diabetes: string;
  hypertension: string;
  cholesterol: string;
  overweight: string;
  familyIllness: string;
  habits: string;
  majorIllness: string;
  allergy: string;
  surgery: string;
  psychiatricHistory: string;
  medication: string;
  symptoms: string;
}

interface Report { rows: HealthFormRow[]; defaultPhotoUrl: string; }
interface ApiResponse<T> { success: boolean; data?: T; }

const BASE = '/api/reports/others/health-form';
const ALL_PERIODS = { value: '', text: 'Todos' };
const FILTERS = [
  'Todos', 'Diabetes', 'Hipertensión', 'Colesterol alto', 'Sobrepeso / Obesidad',
  'Antecedentes de enfermedad familiar', 'Alcohol', 'Fuma', 'Consume drogas',
  'Antecedentes de enfermedad importante', 'Alergia', 'Cirugía', 'Antecedentes psiquiátricos',
  'Medicamentos', 'Dolor en el pecho', 'Falta de aire', 'Cansancio', 'Taquicardia', 'Pérdida de conciencia',
].map((text, value) => ({ value, text }));

@Component({
  selector: 'app-health-form',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './health-form.html',
  styles: `
    .search-box { width: 20rem; max-width: 100%; }
    .student-photo { width: 35px; height: 47px; object-fit: cover; }
  `,
})
export class HealthForm implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly photo = viewChild<TemplateRef<unknown>>('photo');
  protected readonly form = inject(FormBuilder).nonNullable.group({ filter: 0, entryPeriod: '' });
  protected readonly filters = FILTERS;
  protected readonly periods = signal([ALL_PERIODS]);
  protected readonly loadingPeriods = signal(true);
  protected readonly periodsError = signal(false);
  protected readonly needsPeriod = signal(false);
  protected readonly report = signal<Report | null>(null);
  protected readonly searchTerm = signal('');
  protected readonly loading = signal(true);
  protected readonly exporting = signal(false);
  protected readonly error = signal('');
  protected readonly columns = computed<readonly TableColumn[]>(() => [
    { key: 'photoUrl', name: 'Foto', template: this.photo(), searchable: false },
    { key: 'name', name: 'Nombre', sortable: true, renderUrlAsText: true },
    { key: 'weight', name: 'Peso', sortable: true },
    { key: 'height', name: 'Estatura', sortable: true },
    { key: 'coverage', name: 'Previsión', multiline: true, renderUrlAsText: true },
    { key: 'contact', name: 'Contacto', multiline: true, renderUrlAsText: true },
    { key: 'transfer', name: 'Trasladar', multiline: true, renderUrlAsText: true },
    { key: 'diabetes', name: 'Diabetes', multiline: true, renderUrlAsText: true },
    { key: 'hypertension', name: 'Hipertensión', multiline: true, renderUrlAsText: true },
    { key: 'cholesterol', name: 'Colesterol', multiline: true, renderUrlAsText: true },
    { key: 'overweight', name: 'Sobrepeso', multiline: true, renderUrlAsText: true },
    { key: 'familyIllness', name: 'Enfermedad familiar', multiline: true, renderUrlAsText: true },
    { key: 'habits', name: 'Hábitos', multiline: true, renderUrlAsText: true },
    { key: 'majorIllness', name: 'Enfermedad importante', multiline: true, renderUrlAsText: true },
    { key: 'allergy', name: 'Alergia', multiline: true, renderUrlAsText: true },
    { key: 'surgery', name: 'Cirugía', multiline: true, renderUrlAsText: true },
    { key: 'psychiatricHistory', name: 'Antecedentes psiquiátricos', multiline: true, renderUrlAsText: true },
    { key: 'medication', name: 'Medicamentos', multiline: true, renderUrlAsText: true },
    { key: 'symptoms', name: 'Síntomas', multiline: true, renderUrlAsText: true },
  ]);

  ngOnInit(): void {
    this.form.valueChanges.pipe(startWith(this.form.getRawValue()), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        this.exporting.set(false);
        this.loadReport();
      });
    this.loadPeriods();
  }

  protected loadPeriods(): void {
    this.loadingPeriods.set(true);
    this.periodsError.set(false);
    this.http.get<ApiResponse<{ periods: string[] }>>(BASE + '/periods')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loadingPeriods.set(false);
          if (response.success && response.data) {
            this.periods.set([ALL_PERIODS, ...response.data.periods.map(value => ({ value, text: value }))]);
          } else {
            this.periodsError.set(true);
          }
        },
        error: () => {
          this.loadingPeriods.set(false);
          this.periodsError.set(true);
        },
      });
  }

  protected loadReport(): void {
    const params = this.form.getRawValue();
    this.report.set(null);
    this.searchTerm.set('');
    this.error.set('');
    this.needsPeriod.set(params.filter !== 0 && !params.entryPeriod);
    if (this.needsPeriod()) {
      this.loading.set(false);
      return;
    }

    this.loading.set(true);
    this.http.get<ApiResponse<Report>>(BASE + '/report', { params })
      .pipe(takeUntil(this.form.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loading.set(false);
          if (response.success && response.data) {
            this.report.set(response.data);
          } else {
            this.error.set('No se pudo cargar el reporte de salud.');
          }
        },
        error: () => {
          this.loading.set(false);
          this.error.set('No se pudo cargar el reporte de salud.');
        },
      });
  }

  protected exportExcel(): void {
    if (!this.report()?.rows.length || this.exporting()) return;
    this.error.set('');
    this.exporting.set(true);
    this.http.get(BASE + '/export', { params: this.form.getRawValue(), responseType: 'blob' })
      .pipe(takeUntil(this.form.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: file => {
          this.exporting.set(false);
          const url = URL.createObjectURL(file);
          const link = document.createElement('a');
          link.href = url;
          link.download = 'ReporteSalud.xlsx';
          link.click();
          setTimeout(() => URL.revokeObjectURL(url), 0);
        },
        error: () => {
          this.exporting.set(false);
          this.error.set('No se pudo exportar el reporte de salud.');
        },
      });
  }

  protected useDefaultPhoto(event: Event, link: HTMLAnchorElement): void {
    const image = event.target as HTMLImageElement;
    const defaultPhoto = this.report()?.defaultPhotoUrl;
    if (defaultPhoto && image.src !== defaultPhoto) {
      link.href = defaultPhoto;
      image.src = defaultPhoto;
    }
  }
}
