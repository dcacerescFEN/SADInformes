import { HttpClient } from '@angular/common/http';
import {
  ChangeDetectionStrategy, Component, DestroyRef, OnInit, TemplateRef, computed, inject, signal, viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { takeUntil } from 'rxjs';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface Period { id: string; name: string; }
interface Discipline { id: number; name: string; }
interface Filters { periods: Period[]; disciplines: Discipline[]; defaultPeriod: string | null; }
interface ApiResponse<T> { success: boolean; data?: T; }
interface StudentAthlete {
  firstLastName: string;
  secondLastName: string;
  name: string;
  photoUrl: string;
  rut: string;
  studentCode: string;
  career: string;
  sport: string;
  entryType: string;
  athleticLevel: string | null;
  email: string;
}
interface Report { rows: StudentAthlete[]; uniqueStudents: number; defaultPhotoUrl: string; }

const BASE = '/api/reports/others/student-athletes';
const ALL_DISCIPLINES = { id: 0, name: 'Todas las disciplinas' };

@Component({
  selector: 'app-student-athletes',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './student-athletes.html',
  styles: `
    .search-box { width: 20rem; max-width: 100%; }
    .student-photo { width: 35px; height: 47px; object-fit: cover; }
  `,
})
export class StudentAthletes implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly builder = inject(FormBuilder);
  private readonly photo = viewChild<TemplateRef<unknown>>('photo');

  protected readonly form = this.builder.group({
    period: this.builder.control<string | null>(null),
    disciplineId: this.builder.nonNullable.control(ALL_DISCIPLINES.id),
  });
  protected readonly columns = computed<readonly TableColumn[]>(() => [
    { key: 'firstLastName', name: '1er Apellido', sortable: true, renderUrlAsText: true },
    { key: 'secondLastName', name: '2do Apellido', sortable: true, renderUrlAsText: true },
    { key: 'name', name: 'Nombre', sortable: true, renderUrlAsText: true },
    { key: 'photoUrl', name: 'Foto', template: this.photo(), searchable: false },
    { key: 'rut', name: 'RUT', sortable: true, renderUrlAsText: true },
    { key: 'studentCode', name: 'Código Estudiante', sortable: true, renderUrlAsText: true },
    { key: 'career', name: 'Carrera', sortable: true, renderUrlAsText: true },
    { key: 'sport', name: 'Deporte', sortable: true, renderUrlAsText: true },
    { key: 'entryType', name: 'Tipo Ingreso', sortable: true, renderUrlAsText: true },
    { key: 'athleticLevel', name: 'Nivel Deportivo', sortable: true, renderUrlAsText: true },
    { key: 'email', name: 'Correo FEN', sortable: true },
  ]);
  protected readonly periods = signal<Period[]>([]);
  protected readonly disciplines = signal<Discipline[]>([]);
  protected readonly report = signal<Report | null>(null);
  protected readonly searchTerm = signal('');
  protected readonly loadingFilters = signal(true);
  protected readonly filtersError = signal(false);
  protected readonly loading = signal(false);
  protected readonly exporting = signal(false);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.form.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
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
          const { periods, disciplines, defaultPeriod } = response.data;
          this.periods.set(periods);
          this.disciplines.set([ALL_DISCIPLINES, ...disciplines]);
          this.form.setValue({ period: defaultPeriod, disciplineId: ALL_DISCIPLINES.id });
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
    const params = this.params();
    this.loading.set(params !== null);
    if (!params) return;

    this.http.get<ApiResponse<Report>>(BASE + '/report', { params })
      .pipe(takeUntil(this.form.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loading.set(false);
          if (response.success && response.data) {
            this.report.set(response.data);
          } else {
            this.error.set('No se pudo cargar el informe.');
          }
        },
        error: () => {
          this.loading.set(false);
          this.error.set('No se pudo cargar el informe.');
        },
      });
  }

  protected exportExcel(): void {
    const params = this.params();
    if (!params || !this.report()?.rows.length || this.exporting()) return;
    this.error.set('');
    this.exporting.set(true);
    this.http.get(BASE + '/export', { params, responseType: 'blob', observe: 'response' })
      .pipe(takeUntil(this.form.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.exporting.set(false);
          if (!response.body) {
            this.error.set('No se pudo exportar el informe.');
            return;
          }
          const url = URL.createObjectURL(response.body);
          const link = document.createElement('a');
          const disposition = response.headers.get('content-disposition') ?? '';
          link.href = url;
          link.download = /filename="?([^";]+)/i.exec(disposition)?.[1] ?? 'AlumnosDeportistas.xlsx';
          link.click();
          setTimeout(() => URL.revokeObjectURL(url), 0);
        },
        error: () => {
          this.exporting.set(false);
          this.error.set('No se pudo exportar el informe.');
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

  private params(): Record<string, string | number> | null {
    const { period, disciplineId } = this.form.getRawValue();
    if (!period) return null;
    return disciplineId === ALL_DISCIPLINES.id ? { period } : { period, disciplineId };
  }
}
