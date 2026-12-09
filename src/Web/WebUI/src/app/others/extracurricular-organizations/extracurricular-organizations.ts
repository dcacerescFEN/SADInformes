import { DecimalPipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import {
  ChangeDetectionStrategy, Component, DestroyRef, OnInit, TemplateRef, computed, inject, signal, viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { takeUntil } from 'rxjs';
import { NavigationService } from '../../core/navigation/navigation-service';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface Option { value: string; text: string; }
interface Filters { organizations: Option[]; periods: Option[]; }
interface ApiResponse<T> { success: boolean; data?: T; }

interface Participant {
  name: string | null;
  photoUrl: string;
  period: string | null;
  organization: string | null;
  role: string | null;
  observations: string | null;
  studentCode: string;
  career: string;
  situation: string | null;
  approvedUnits: number | null;
  failedUnits: number | null;
  previousPeriod: string | null;
  previousAverage: number | null;
  cumulativeAverage: number | null;
}

interface Report { rows: Participant[]; defaultPhotoUrl: string; }

const BASE = '/api/reports/others/extracurricular-organizations';
const ALL = 'TODOS';

@Component({
  selector: 'app-extracurricular-organizations',
  imports: [DecimalPipe, ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './extracurricular-organizations.html',
  styles: `
    .search-box { width: 20rem; max-width: 100%; }
    .participant-photo { width: 35px; height: 47px; object-fit: cover; }
  `,
})
export class ExtracurricularOrganizations implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly navigation = inject(NavigationService);
  private readonly photo = viewChild<TemplateRef<unknown>>('photo');
  private readonly previousAverage = viewChild<TemplateRef<unknown>>('previousAverage');
  private readonly cumulativeAverage = viewChild<TemplateRef<unknown>>('cumulativeAverage');

  protected readonly form = inject(FormBuilder).nonNullable.group({
    organization: [ALL, Validators.required],
    period: [ALL, Validators.required],
  });
  protected readonly columns = computed<readonly TableColumn[]>(() => [
    { key: 'name', name: 'Nombre', sortable: true, renderUrlAsText: true },
    { key: 'photoUrl', name: 'Foto', template: this.photo(), searchable: false },
    { key: 'period', name: 'Período', sortable: true },
    { key: 'organization', name: 'Organismo', sortable: true, renderUrlAsText: true },
    { key: 'role', name: 'Cargo', sortable: true, renderUrlAsText: true },
    { key: 'observations', name: 'Observaciones', multiline: true, renderUrlAsText: true },
    {
      key: 'studentCode', name: 'Alumno', sortable: true,
      link: row => this.navigation.studentDetailUrl((row as Participant).studentCode, 'extracurricular'),
    },
    { key: 'career', name: 'Carrera', sortable: true },
    { key: 'situation', name: 'Situación', sortable: true },
    { key: 'approvedUnits', name: 'Ud Aprobadas', sortable: true },
    { key: 'failedUnits', name: 'Ud Reprobadas', sortable: true },
    { key: 'previousPeriod', name: 'Período Anterior', sortable: true },
    { key: 'previousAverage', name: 'Promedio Período Anterior', sortable: true, template: this.previousAverage() },
    { key: 'cumulativeAverage', name: 'Promedio Acumulado', sortable: true, template: this.cumulativeAverage() },
  ]);
  protected readonly organizations = signal<Option[]>([]);
  protected readonly periods = signal<Option[]>([]);
  protected readonly report = signal<Report | null>(null);
  protected readonly searchTerm = signal('');
  protected readonly loadingFilters = signal(true);
  protected readonly loadingReport = signal(false);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.form.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.report.set(null);
      this.searchTerm.set('');
      this.loadingReport.set(false);
      this.error.set('');
    });

    this.form.controls.organization.valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(organization => this.loadFilters(organization));
    this.loadFilters();
  }

  protected show(): void {
    if (this.loadingFilters() || this.loadingReport() || this.form.invalid || !this.periods().length) return;

    this.report.set(null);
    this.searchTerm.set('');
    this.error.set('');
    this.loadingReport.set(true);
    this.http.get<ApiResponse<Report>>(BASE + '/report', { params: this.form.getRawValue() })
      .pipe(takeUntil(this.form.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loadingReport.set(false);
          if (response.success && response.data) {
            this.report.set(response.data);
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

  protected useDefaultPhoto(event: Event, link: HTMLAnchorElement): void {
    const image = event.target as HTMLImageElement;
    const defaultPhoto = this.report()?.defaultPhotoUrl;
    if (defaultPhoto && image.src !== defaultPhoto) {
      link.href = defaultPhoto;
      image.src = defaultPhoto;
    }
  }

  private loadFilters(organization?: string): void {
    this.loadingFilters.set(true);
    this.periods.set([]);
    this.form.controls.period.setValue(ALL, { emitEvent: false });
    this.form.controls.period.disable({ emitEvent: false });
    this.http.get<ApiResponse<Filters>>(BASE + '/filters', { params: organization ? { organization } : {} })
      .pipe(takeUntil(this.form.controls.organization.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loadingFilters.set(false);
          if (!response.success || !response.data) {
            this.error.set('No se pudieron cargar los filtros.');
            return;
          }
          this.organizations.set(response.data.organizations);
          this.periods.set(response.data.periods);
          this.form.controls.period.enable({ emitEvent: false });
        },
        error: () => {
          this.loadingFilters.set(false);
          this.error.set('No se pudieron cargar los filtros.');
        },
      });
  }
}
