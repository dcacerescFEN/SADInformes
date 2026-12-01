import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { NgSelectModule } from '@ng-select/ng-select';
import { AuthService } from '../../core/auth/auth-service';
import { NavigationService } from '../../core/navigation/navigation-service';
import { NotificationService } from '../../core/services/notification-service';
import {
  AUTHORITIES, BASE, EDIT_PERMISSION, LIST_ROUTE, Option, REPORT_UNAVAILABLE, REQUIRED_FIELDS_ERROR,
  RESOLUTIONS, Report, Resolution, Row, SAVE_ERROR, SAVE_SUCCESS, STUDENT_SECTION, TITLE,
  dateValue, legacyDate, today,
} from './permanence-committee-shared';

const NOT_FOUND = 'No se encontró la evaluación del alumno en el informe.';
const NO_PERMISSION = 'No tiene permiso para evaluar el comité de permanencia.';

@Component({
  selector: 'app-permanence-committee-edit',
  imports: [ReactiveFormsModule, NgSelectModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="container-fluid px-0 py-4">
      <div class="page-header">
        <div class="d-flex flex-wrap justify-content-between align-items-start gap-3">
          <div>
            <h1 class="page-title">
              <i class="bi bi-pencil-square" aria-hidden="true"></i>
              Evaluar Comité de Permanencia
            </h1>
            @if (row(); as item) {
              <p class="page-subtitle mb-0">
                {{ item.name }} ({{ item.studentCode }}) · Período causal
                {{ item.causalPeriod || period }}
                @if (studentUrl(); as href) {
                  · <a [href]="href" target="_blank" rel="noopener noreferrer"
                    data-student-link>Ver informe académico</a>
                }
              </p>
            }
          </div>
          <button type="button" class="btn btn-clear" data-action="back" (click)="back()">
            <i class="bi bi-arrow-left me-1" aria-hidden="true"></i>Volver a Evaluación Comité de
            Permanencia
          </button>
        </div>
      </div>

      @if (loading()) { <p role="status">Cargando evaluación…</p> }

      @if (!loading() && !row() && error()) {
        <div class="alert alert-warning" role="alert">{{ error() }}</div>
      }

      @if (row(); as item) {
        <div class="form-section">
          <h2 class="section-title"><i class="bi bi-clipboard-check" aria-hidden="true"></i>Evaluación</h2>
          <p class="mb-3"><strong>Período causal</strong> {{ item.causalPeriod || period }}</p>
          <form [formGroup]="form" (ngSubmit)="save()" data-edit-form>
            <div class="row g-3">
              <div class="col-lg-6">
                <label class="form-label" for="permanence-resolution">Resolución</label>
                <ng-select id="permanence-resolution" formControlName="resolution"
                  data-field="resolution" [items]="resolutions" bindLabel="text"
                  bindValue="value" [clearable]="false" class="form-select ng-select-custom"
                  appendTo="body" />
              </div>
              <div class="col-lg-6">
                <label class="form-label" for="permanence-authority">Autoridad</label>
                <ng-select id="permanence-authority" formControlName="authority"
                  data-field="authority" [items]="authorityOptions()" bindLabel="text"
                  bindValue="value" [clearable]="false" class="form-select ng-select-custom"
                  appendTo="body" />
              </div>
              <div class="col-lg-6">
                <div class="form-floating">
                  <input id="permanence-date" type="date" class="form-control"
                    formControlName="committeeDate" placeholder="Fecha Comité" readonly
                    aria-readonly="true" data-field="committeeDate" />
                  <label for="permanence-date">Fecha Comité</label>
                </div>
              </div>
            </div>
            @if (error()) {
              <div class="alert alert-warning mt-3 mb-0" role="alert">{{ error() }}</div>
            }
            <div class="d-flex flex-wrap justify-content-end gap-2 mt-4">
              <button type="button" class="btn btn-clear" data-action="cancel"
                [disabled]="saving()" (click)="back()">
                <i class="bi bi-x-circle me-1" aria-hidden="true"></i>Cancelar
              </button>
              <button type="submit" class="btn btn-create" data-action="save"
                [disabled]="saving()">
                <i class="bi bi-save me-1" aria-hidden="true"></i>
                {{ saving() ? 'Guardando…' : 'Guardar' }}
              </button>
            </div>
          </form>
        </div>

      }
    </div>
  `,
  styles: '',
})
export class PermanenceCommitteeEdit implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly auth = inject(AuthService);
  private readonly navigation = inject(NavigationService);
  private readonly notification = inject(NotificationService);
  private readonly router = inject(Router);
  private readonly params = inject(ActivatedRoute).snapshot.queryParamMap;
  readonly form = inject(FormBuilder).nonNullable.group({
    resolution: 'APROBADA' as Resolution,
    authority: AUTHORITIES.APROBADA[0].value,
    committeeDate: '',
  });
  protected readonly resolutions = RESOLUTIONS;
  protected readonly row = signal<Row | null>(null);
  protected readonly loading = signal(false);
  protected readonly error = signal('');
  protected readonly saving = signal(false);
  private readonly resolution = signal<Resolution>('APROBADA');
  readonly authorities = computed<readonly string[]>(
    () => (AUTHORITIES[this.resolution()] ?? AUTHORITIES.APROBADA).map(option => option.value),
  );
  protected readonly authorityOptions = computed<readonly Option[]>(
    () => AUTHORITIES[this.resolution()] ?? AUTHORITIES.APROBADA,
  );
  /** Report-level period used when a row does not carry its own causal period. */
  protected readonly period = this.params.get('period') ?? '';
  /** Enlace al detalle del alumno en SADAlumnos (legacy `modo=35`). */
  protected readonly studentUrl = computed(
    () => this.navigation.studentDetailUrl(this.row()?.studentCode ?? '', STUDENT_SECTION));

  constructor() {
    this.form.controls.resolution.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe(value => {
        const resolution = value as Resolution;
        this.resolution.set(resolution);
        const options = AUTHORITIES[resolution] ?? AUTHORITIES.APROBADA;
        if (!options.some(option => option.value === this.form.controls.authority.value)) {
          this.form.controls.authority.setValue(options[0].value);
        }
      });
  }

  ngOnInit(): void {
    if (!this.auth.hasPermission(EDIT_PERMISSION)) {
      this.error.set(NO_PERMISSION);
      return;
    }
    this.load();
  }

  protected back(): void {
    if (this.saving()) return;
    void this.router.navigate([LIST_ROUTE]);
  }

  protected save(): void {
    const row = this.row();
    if (!row || this.saving()) return;
    const value = this.form.getRawValue();
    if (!value.resolution || !value.authority || !value.committeeDate) {
      this.error.set(REQUIRED_FIELDS_ERROR);
      return;
    }
    this.saving.set(true);
    this.error.set('');
    this.http.post<{
      success?: boolean;
      message?: string | null;
      data?: { message?: string } | null;
    }>(BASE + '/save', {
      items: [{
        codSolicitud: row.requestCode,
        codAlumno: row.studentCode,
        periodoCausal: row.causalPeriod || this.period,
        fechaComite: legacyDate(value.committeeDate),
        resolucion: value.resolution,
        autoridad: value.authority,
        // La observación se edita aparte: se reenvía la registrada para no alterarla.
        observacion: row.observation ?? '',
      }],
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        this.saving.set(false);
        if (result?.success === false) {
          this.error.set(SAVE_ERROR);
          return;
        }
        this.notification.showSuccess(TITLE,
          result?.data?.message?.trim() || result?.message?.trim() || SAVE_SUCCESS);
        void this.router.navigate([LIST_ROUTE]);
      },
      error: () => {
        this.saving.set(false);
        this.error.set(SAVE_ERROR);
      },
    });
  }

  private load(): void {
    this.loading.set(true);
    this.error.set('');
    const params = {
      period: this.period,
      entryYear: this.params.get('entryYear') ?? '',
      career: this.params.get('career') ?? '',
    };
    this.http.get<{ success: boolean; data: Report }>(BASE + '/report', { params })
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: result => {
          this.loading.set(false);
          if (!result.success || !result.data) {
            this.error.set(REPORT_UNAVAILABLE);
            return;
          }
          const found = this.find(result.data.rows ?? []);
          if (!found) {
            this.error.set(NOT_FOUND);
            return;
          }
          this.apply(found);
        },
        error: () => {
          this.loading.set(false);
          this.error.set(REPORT_UNAVAILABLE);
        },
      });
  }

  /** The list identifies the row by request code, with the student code as fallback. */
  private find(rows: readonly Row[]): Row | undefined {
    const requestCode = this.params.get('requestCode') ?? '';
    const studentCode = this.params.get('studentCode') ?? '';
    const byRequest = requestCode
      ? rows.find(row => row.requestCode === requestCode)
      : undefined;
    if (byRequest) return byRequest;
    return studentCode ? rows.find(row => row.studentCode === studentCode) : undefined;
  }

  private apply(row: Row): void {
    const resolution: Resolution = row.resolution === 'DENEGADA' ? 'DENEGADA' : 'APROBADA';
    const options = AUTHORITIES[resolution];
    const authority = options.some(option => option.value === row.authority)
      ? row.authority
      : options[0].value;
    this.form.setValue({
      resolution,
      authority,
      committeeDate: this.defaultDate(row),
    }, { emitEvent: false });
    this.resolution.set(resolution);
    this.row.set(row);
  }

  /** The registered committee date of the report defaults the date used when saving. */
  private defaultDate(row: Row): string {
    return dateValue(row.committeeDate) ?? dateValue(this.params.get('committeeDate')) ?? today();
  }
}
