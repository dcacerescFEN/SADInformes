import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { NgSelectModule } from '@ng-select/ng-select';
import { AuthService } from '../../core/auth/auth-service';

const BASE = '/api/reports/ceremony/registration-status';
const LIST_ROUTE = '/ceremony/registration-status';
const STATES = ['PENDIENTE', 'PRE CONFIRMADO', 'CONFIRMADO', 'POSPUESTO', 'RENUNCIADO', 'NO CONFIRMADO'];
const NO_PERMISSION = 'No tiene permiso para editar la ceremonia.';

@Component({
  selector: 'app-ceremony-registration-status-edit',
  imports: [ReactiveFormsModule, NgSelectModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="container-fluid px-0 py-4">
      <div class="page-header">
        <div class="d-flex flex-wrap justify-content-between align-items-start gap-3">
          <div>
            <h1 class="page-title"><i class="bi bi-pencil-square" aria-hidden="true"></i>
              Editar Ceremonia</h1>
            <p class="page-subtitle mb-0">{{ name }} ({{ studentCode }}) · Período {{ periodLabel }}</p>
          </div>
          <button type="button" class="btn btn-clear" data-action="back" (click)="back()">
            <i class="bi bi-arrow-left me-1" aria-hidden="true"></i>Volver al informe
          </button>
        </div>
      </div>

      @if (error()) { <div class="alert alert-warning" role="alert">{{ error() }}</div> }

      @if (!error()) {
        <div class="form-section">
          <h2 class="section-title"><i class="bi bi-clipboard-check" aria-hidden="true"></i>Evaluación</h2>
          <form [formGroup]="form" (ngSubmit)="save()" data-edit-form>
            <div class="row g-3">
              <div class="col-lg-4">
                <div class="ng-select-container-custom">
                  <label class="floating-label" for="ceremony-edit-state">Estado</label>
                  <ng-select inputId="ceremony-edit-state" formControlName="state"
                    [items]="states" [clearable]="false" class="form-select ng-select-custom"
                    appendTo="body" />
                </div>
              </div>
              <div class="col-lg-4">
                <div class="form-floating">
                  <input id="ceremony-edit-number" type="text" class="form-control"
                    formControlName="updateNumber" maxlength="9" placeholder="Número actualizado"
                    data-field="updateNumber" />
                  <label for="ceremony-edit-number">Número actualizado</label>
                </div>
              </div>
            </div>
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
})
export class CeremonyRegistrationStatusEdit implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly params = inject(ActivatedRoute).snapshot.queryParamMap;
  private readonly auth = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);
  readonly form = inject(FormBuilder).nonNullable.group({ state: '', updateNumber: '' });
  protected readonly states = STATES;
  protected readonly saving = signal(false);
  protected readonly error = signal('');
  protected readonly period = this.params.get('period') ?? '';
  protected readonly periodLabel = this.params.get('periodLabel') ?? this.period;
  protected readonly studentCode = this.params.get('studentCode') ?? '';
  protected readonly name = this.params.get('name') ?? '';
  private readonly studentType = this.params.get('studentType') ?? '';
  private readonly mention = this.params.get('mention') ?? '';

  ngOnInit(): void {
    if (!this.auth.hasPermission('REPORT_EDIT_CEREMONY')) {
      this.error.set(NO_PERMISSION);
      return;
    }
    this.form.setValue({
      state: this.params.get('state') ?? '',
      updateNumber: this.params.get('updateNumber') ?? '',
    });
    if (!this.period || !this.studentCode) this.error.set('No se identificó la evaluación.');
  }

  protected back(): void {
    if (!this.saving()) void this.router.navigate([LIST_ROUTE]);
  }

  protected save(): void {
    const value = this.form.getRawValue();
    if (!value.state || this.saving()) {
      this.error.set('Seleccione un estado.');
      return;
    }
    this.saving.set(true);
    this.error.set('');
    this.http.post<{ success?: boolean }>(BASE + '/update', {
      period: this.period, studentCode: this.studentCode, studentType: this.studentType,
      mention: this.mention, state: value.state, updateNumber: value.updateNumber,
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        this.saving.set(false);
        if (result?.success !== true) { this.error.set('No se pudo actualizar la ceremonia.'); return; }
        void this.router.navigate([LIST_ROUTE]);
      },
      error: () => { this.saving.set(false); this.error.set('No se pudo actualizar la ceremonia.'); },
    });
  }
}
