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
  BASE, EDIT_PERMISSION, LIST_ROUTE, Option, REPORT_UNAVAILABLE, REQUIRED_FIELDS_ERROR,
  AUTHORITIES, RESOLUTIONS, Resolution, Entry, SAVE_ERROR, SAVE_SUCCESS,
  STUDENT_SECTION, TITLE, authorityOptions, dateValue, legacyDate, today,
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
              @if (addMode) {
                <i class="bi bi-plus-circle" aria-hidden="true"></i>
              } @else {
                <i class="bi bi-pencil-square" aria-hidden="true"></i>
              }
              {{ actionLabel }} Comité de Permanencia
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
                <div class="ng-select-container-custom">
                  <label class="floating-label" for="permanence-resolution">Resolución</label>
                  <ng-select id="permanence-resolution" formControlName="resolution"
                    data-field="resolution" [items]="resolutions" bindLabel="text"
                    bindValue="value" [clearable]="false"
                    class="form-select ng-select-custom" appendTo="body" />
                </div>
              </div>
              <div class="col-lg-6">
                <div class="ng-select-container-custom">
                  <label class="floating-label" for="permanence-authority">Autoridad</label>
                  <ng-select id="permanence-authority" formControlName="authority"
                    data-field="authority" [items]="authorityOptions()" bindLabel="text"
                    [disabled]="!form.controls.resolution.value"
                    bindValue="value" [clearable]="false"
                    class="form-select ng-select-custom" appendTo="body" />
                </div>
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
                [disabled]="saving() || !canSave()">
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
    resolution: 'APROBADA' as Resolution | '',
    authority: AUTHORITIES.APROBADA[0].value,
    committeeDate: '',
  });
  protected readonly resolutions = RESOLUTIONS;
  /** `mode=add` comes from an unconfirmed row; `mode=edit` from an evaluated one. */
  protected readonly addMode = this.params.get('mode') === 'add';
  protected readonly actionLabel = this.addMode ? 'Agregar' : 'Editar';
  protected readonly row = signal<Entry | null>(null);
  protected readonly loading = signal(false);
  protected readonly error = signal('');
  protected readonly saving = signal(false);
  private readonly resolution = signal<Resolution | ''>('APROBADA');
  protected readonly authorityOptions = computed<readonly Option[]>(
    () => authorityOptions(this.resolution()),
  );
  readonly authorities = computed<readonly string[]>(
    () => this.authorityOptions().map(option => option.value),
  );
  /** Report-level period used when a row does not carry its own causal period. */
  protected readonly period = this.params.get('period') ?? '';
  /** Enlace al detalle del alumno en SADAlumnos (legacy `modo=35`). */
  protected readonly studentUrl = computed(
    () => this.navigation.studentDetailUrl(this.row()?.studentCode ?? '', STUDENT_SECTION));

  constructor() {
    this.form.controls.resolution.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe(value => {
        const resolution = value as Resolution | '';
        this.resolution.set(resolution);
        const options = authorityOptions(resolution);
        if (!options.some(option => option.value === this.form.controls.authority.value)) {
          this.form.controls.authority.setValue(options[0]?.value ?? '');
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

  /** A save needs a real resolution, its authority and the read-only date. */
  protected canSave(): boolean {
    const resolution = this.form.controls.resolution.value;
    const authority = this.form.controls.authority.value;
    const validResolution = resolution === 'APROBADA' || resolution === 'DENEGADA';
    return validResolution
      && authorityOptions(resolution).some(option => option.value === authority)
      && Boolean(this.form.controls.committeeDate.value);
  }

  protected back(): void {
    if (this.saving()) return;
    void this.router.navigate([LIST_ROUTE]);
  }

  protected save(): void {
    const row = this.row();
    if (!row || this.saving()) return;
    const value = this.form.getRawValue();
    const validResolution = value.resolution === 'APROBADA' || value.resolution === 'DENEGADA';
    const validAuthority = validResolution
      && authorityOptions(value.resolution).some(option => option.value === value.authority);
    if (!validResolution || !validAuthority || !value.committeeDate) {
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
        // La observación se edita inline en el listado: se reenvía la registrada sin cambios.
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
    const studentCode = this.params.get('studentCode') ?? '';
    const requestCode = this.params.get('requestCode') ?? '';
    const causalPeriod = this.params.get('causalPeriod') ?? '';
    const name = this.params.get('name') ?? '';

    // Agregar no necesita red: la fila y la fecha vienen del listado.
    if (this.addMode) {
      this.loading.set(false);
      this.apply({
        studentCode, requestCode, causalPeriod, name,
        resolution: 'APROBADA', authority: AUTHORITIES.APROBADA[0].value, observation: '',
        committeeDate: dateValue(this.params.get('committeeDate')) ?? today(),
        confirmed: false,
      });
      return;
    }

    this.http.get<{ success: boolean; data: Entry }>(BASE + '/entry', {
      params: { studentCode, requestCode, causalPeriod, name },
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        this.loading.set(false);
        if (!result.success || !result.data) {
          this.error.set(REPORT_UNAVAILABLE);
          return;
        }
        this.apply(result.data);
      },
      error: () => {
        this.loading.set(false);
        this.error.set(REPORT_UNAVAILABLE);
      },
    });
  }

  private apply(entry: Entry): void {
    const resolution: Resolution | '' = entry.resolution === 'DENEGADA'
      ? 'DENEGADA'
      : entry.resolution === 'APROBADA' || this.addMode ? 'APROBADA' : '';
    const options = authorityOptions(resolution);
    const authority = options.some(option => option.value === entry.authority)
      ? entry.authority
      : options[0]?.value ?? '';
    this.form.setValue({
      resolution,
      authority,
      committeeDate: this.defaultDate(entry),
    }, { emitEvent: false });
    this.resolution.set(resolution);
    this.row.set(entry);
  }

  /** Add uses the registration date selected in the report; edit keeps the row date. */
  private defaultDate(row: Entry): string {
    if (this.addMode) {
      return dateValue(this.params.get('committeeDate')) ?? today();
    }
    return dateValue(row.committeeDate) ?? dateValue(this.params.get('committeeDate')) ?? today();
  }
}
