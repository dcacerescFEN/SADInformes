import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpClient, HttpParams } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { NgSelectModule } from '@ng-select/ng-select';
import { AuthService } from '../../core/auth/auth-service';
import { Table, TableAction, TableColumn } from '../../shared/components/table';

interface Option { value: string; text: string; }
interface Filters { periods: Option[]; careers: Option[]; states: string[]; }
interface Student {
  studentCode: string; name: string; rut: string; email: string; studentType: string;
  mention: string; average: string; promotion: string; ceremonyState: string;
}
interface Envelope<T> { success: boolean; data: T; }

const BASE = '/api/reports/ceremony/registration-status';
const LIST = '/ceremony/registration-status';
const ADD_ACTION: TableAction = {
  icon: 'bi-plus-circle', label: 'Agregar', ariaLabel: () => 'Agregar alumno',
  actionKey: 'add-student', iconOnly: true, cssClass: 'btn btn-sm btn-outline-success',
};
const COLUMNS: readonly TableColumn[] = [
  { key: 'name', name: 'Nombre', sortable: true },
  { key: 'rut', name: 'Rut', sortable: true },
  { key: 'email', name: 'Correo', sortable: true },
  { key: 'studentCode', name: 'Cod. Alumno', sortable: true },
  { key: 'studentType', name: 'Tipo Alumno', sortable: true },
  { key: 'mention', name: 'Mención', sortable: true },
  { key: 'average', name: 'Promedio', sortable: true },
  { key: 'promotion', name: 'Promoción', sortable: true },
  { key: 'ceremonyState', name: 'Estado Ceremonia', sortable: true },
];

@Component({
  selector: 'app-ceremony-registration-status-add',
  imports: [ReactiveFormsModule, NgSelectModule, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="container-fluid px-0 py-4">
      <div class="page-header">
        <div class="d-flex flex-wrap justify-content-between align-items-start gap-3">
          <div>
            <h1 class="page-title"><i class="bi bi-person-plus" aria-hidden="true"></i>
              Agregar alumno a la ceremonia</h1>
            <p class="page-subtitle mb-0">Período {{ periodLabel }}</p>
          </div>
          <button type="button" class="btn btn-clear" data-action="back" (click)="back()">
            <i class="bi bi-arrow-left me-1" aria-hidden="true"></i>Volver al informe
          </button>
        </div>
      </div>

      <div class="form-section mb-3">
        <h2 class="section-title"><i class="bi bi-funnel" aria-hidden="true"></i>Filtros</h2>
        <form [formGroup]="form" (ngSubmit)="search()">
          <div class="row g-3 align-items-end">
            <div class="col-lg-3">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="ceremony-add-promotion">Período promoción</label>
                <ng-select inputId="ceremony-add-promotion" formControlName="promotion"
                  [items]="filters().periods" bindLabel="text" bindValue="value"
                  [clearable]="false" class="form-select ng-select-custom" appendTo="body" />
              </div>
            </div>
            <div class="col-lg-3">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="ceremony-add-career">Carrera</label>
                <ng-select inputId="ceremony-add-career" formControlName="career"
                  [items]="filters().careers" bindLabel="text" bindValue="value"
                  [clearable]="false" class="form-select ng-select-custom" appendTo="body" />
              </div>
            </div>
            <div class="col-lg-4">
              <div class="form-floating">
                <input id="ceremony-add-text" type="text" class="form-control"
                  formControlName="text" maxlength="1000" placeholder="Buscar alumno"
                  data-field="studentText" />
                <label for="ceremony-add-text">Texto búsqueda</label>
              </div>
            </div>
            <div class="col-lg-2 d-flex justify-content-end">
              <button type="submit" class="btn btn-search" data-action="search-student"
                [disabled]="loading()">
                <i class="bi bi-search me-1" aria-hidden="true"></i>Buscar
              </button>
            </div>
          </div>
        </form>
      </div>

      @if (error()) { <div class="alert alert-warning" role="alert">{{ error() }}</div> }
      @if (loading()) { <p role="status">Buscando alumnos…</p> }
      @if (!loading() && students().length > 0) {
        <div class="form-section">
          <app-table [data]="students()" [columns]="columns" [rowId]="rowId"
            [showSummary]="false" [showRowNumber]="false"
            (actionEvent)="handleAction($event)" />
        </div>
      }
      @if (!loading() && searched() && students().length === 0 && !error()) {
        <p class="fw-semibold mt-3 mb-0">No se encontraron alumnos disponibles.</p>
      }
    </div>
  `,
})
export class CeremonyRegistrationStatusAdd implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly params = inject(ActivatedRoute).snapshot.queryParamMap;
  private readonly auth = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);
  readonly form = this.formBuilder.nonNullable.group({ promotion: '', career: '', text: '' });
  protected readonly filters = signal<Filters>({ periods: [], careers: [], states: [] });
  protected readonly students = signal<Student[]>([]);
  protected readonly loading = signal(false);
  protected readonly searched = signal(false);
  protected readonly error = signal('');
  protected readonly columns: readonly TableColumn[] = [
    { key: 'actions', name: 'Acción', additionalActions: [ADD_ACTION] },
    ...COLUMNS,
  ];
  protected readonly rowId = (row: object): string => (row as Student).studentCode;
  protected readonly period = this.params.get('period') ?? '';
  protected readonly periodLabel = this.params.get('periodLabel') ?? this.period;

  ngOnInit(): void {
    if (!this.auth.hasPermission('REPORT_EDIT_CEREMONY')) {
      this.error.set('No tiene permiso para agregar alumnos a la ceremonia.');
      return;
    }
    this.loadFilters();
  }

  protected back(): void { void this.router.navigate([LIST]); }

  protected search(): void {
    const value = this.form.getRawValue();
    if (!value.promotion || !value.career) {
      this.error.set('Seleccione período de promoción y carrera.');
      return;
    }
    if (value.text.trim().length > 0 && value.text.trim().length < 3) {
      this.error.set('Ingrese al menos 3 caracteres para buscar.');
      return;
    }
    this.loading.set(true);
    this.error.set('');
    this.students.set([]);
    this.searched.set(false);
    this.http.get<Envelope<Student[]>>(BASE + '/students', {
      params: new HttpParams().set('period', this.period)
        .set('promotion', value.promotion).set('career', value.career)
        .set('text', value.text.trim()),
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        this.loading.set(false);
        if (result.success !== true) { this.error.set('No se pudieron buscar alumnos.'); return; }
        this.students.set(result.data);
        this.searched.set(true);
      },
      error: () => { this.loading.set(false); this.error.set('No se pudieron buscar alumnos.'); },
    });
  }

  protected handleAction(event: { id: string | number | null | undefined; actionKey: string }): void {
    if (event.actionKey !== 'add-student' || this.loading()) return;
    const student = this.students().find(row => row.studentCode === String(event.id ?? ''));
    if (!student) return;
    const value = this.form.getRawValue();
    this.loading.set(true);
    this.error.set('');
    this.http.post<Envelope<{ added: boolean }>>(BASE + '/students', {
      period: this.period, promotion: value.promotion, career: value.career,
      studentCode: student.studentCode, text: value.text.trim(),
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        this.loading.set(false);
        if (result.success !== true) { this.error.set('No se pudo agregar el alumno.'); return; }
        void this.router.navigate([LIST]);
      },
      error: () => { this.loading.set(false); this.error.set('No se pudo agregar el alumno.'); },
    });
  }

  private loadFilters(): void {
    this.http.get<Envelope<Filters>>(BASE + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: result => {
          if (!result.success || !result.data) { this.error.set('No se pudieron cargar los filtros.'); return; }
          const careers = [{ value: 'Todos|NA', text: 'Todos' }, ...result.data.careers];
          this.filters.set({ ...result.data, careers });
          const period = result.data.periods.some(item => item.value === this.period)
            ? this.period : result.data.periods[0]?.value ?? '';
          // Igual que el legacy, la carrera del alta parte en Todos.
          const career = careers.find(item => item.value === 'Todos|NA')?.value
            ?? result.data.careers[0]?.value ?? '';
          this.form.patchValue({ promotion: period, career });
        },
        error: () => this.error.set('No se pudieron cargar los filtros.'),
      });
  }
}
