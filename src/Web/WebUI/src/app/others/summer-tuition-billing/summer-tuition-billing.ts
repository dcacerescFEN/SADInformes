import { DecimalPipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import {
  ChangeDetectionStrategy, Component, DestroyRef, OnInit, TemplateRef, computed, inject, signal, viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { takeUntil } from 'rxjs';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface Period { value: string; text: string; }
interface Periods { periods: Period[]; defaultPeriod: string | null; }
interface ApiResponse<T> { success: boolean; data?: T; }
interface BillingRow {
  rut: string | null;
  name: string | null;
  middleName: string | null;
  firstLastName: string | null;
  secondLastName: string | null;
  street: string | null;
  streetNumber: string;
  country: string | null;
  district: string | null;
  city: string | null;
  costCenter: string;
  amount: number | null;
  description: string | null;
  paymentMethod: string | null;
  authorizationCode: string;
  transferAmount: number | null;
  date: string | null;
}
interface Report { period: string; rows: BillingRow[]; }

const BASE = '/api/reports/others/summer-tuition-billing';

@Component({
  selector: 'app-summer-tuition-billing',
  imports: [DecimalPipe, ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './summer-tuition-billing.html',
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class SummerTuitionBilling implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly amount = viewChild<TemplateRef<unknown>>('amount');
  private readonly transferAmount = viewChild<TemplateRef<unknown>>('transferAmount');

  protected readonly form = inject(FormBuilder).nonNullable.group({ period: ['', Validators.required] });
  protected readonly periods = signal<Period[]>([]);
  protected readonly report = signal<Report | null>(null);
  protected readonly waitingPeriods = signal(true);
  protected readonly periodsError = signal(false);
  protected readonly loading = signal(false);
  protected readonly exporting = signal(false);
  protected readonly error = signal('');
  protected readonly searchTerm = signal('');

  protected readonly columns = computed<readonly TableColumn[]>(() => [
    { key: 'rut', name: 'Rut', sortable: true, renderUrlAsText: true },
    { key: 'name', name: 'Nombre', sortable: true, renderUrlAsText: true },
    { key: 'middleName', name: 'Segundo Nombre', sortable: true, renderUrlAsText: true },
    { key: 'firstLastName', name: 'Apellido P', sortable: true, renderUrlAsText: true },
    { key: 'secondLastName', name: 'Apellido M', sortable: true, renderUrlAsText: true },
    { key: 'street', name: 'Calle', sortable: true, renderUrlAsText: true },
    { key: 'streetNumber', name: 'Número', renderUrlAsText: true },
    { key: 'country', name: 'País', renderUrlAsText: true },
    { key: 'district', name: 'Comuna', renderUrlAsText: true },
    { key: 'city', name: 'Ciudad', renderUrlAsText: true },
    { key: 'costCenter', name: 'Centro de Costos', sortable: true, renderUrlAsText: true },
    { key: 'amount', name: 'Monto', sortable: true, template: this.amount(), cellClass: 'text-end' },
    { key: 'description', name: 'Glosa', renderUrlAsText: true },
    { key: 'paymentMethod', name: 'Medio de Pago', sortable: true, renderUrlAsText: true },
    { key: 'authorizationCode', name: 'Cod. Autorización', renderUrlAsText: true },
    { key: 'transferAmount', name: 'Monto Transf.', template: this.transferAmount(), cellClass: 'text-end' },
    { key: 'date', name: 'Fecha' },
  ]);

  ngOnInit(): void {
    this.form.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.resetReport();
      this.loading.set(false);
      this.exporting.set(false);
    });
    this.loadPeriods();
  }

  protected loadPeriods(): void {
    this.waitingPeriods.set(true);
    this.periodsError.set(false);
    this.http.get<ApiResponse<Periods>>(BASE + '/periods')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.waitingPeriods.set(false);
          if (!response.success || !response.data) {
            this.periodsError.set(true);
            return;
          }
          this.periods.set(response.data.periods);
          this.form.controls.period.setValue(response.data.defaultPeriod ?? '');
        },
        error: () => {
          this.waitingPeriods.set(false);
          this.periodsError.set(true);
        },
      });
  }

  protected filter(): void {
    if (this.form.invalid || this.waitingPeriods() || this.loading()) return;

    this.resetReport();
    this.loading.set(true);
    this.http.get<ApiResponse<Report>>(BASE + '/report', { params: this.form.getRawValue() })
      .pipe(takeUntil(this.form.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loading.set(false);
          if (response.success && response.data) this.report.set(response.data);
          else this.error.set('No se pudo cargar el informe.');
        },
        error: () => {
          this.loading.set(false);
          this.error.set('No se pudo cargar el informe.');
        },
      });
  }

  protected exportExcel(): void {
    const report = this.report();
    if (!report?.rows.length || this.exporting()) return;

    this.error.set('');
    this.exporting.set(true);
    this.http.get(BASE + '/export', { params: { period: report.period }, responseType: 'blob' })
      .pipe(takeUntil(this.form.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: file => {
          this.exporting.set(false);
          const url = URL.createObjectURL(file);
          const link = document.createElement('a');
          link.href = url;
          link.download = `Facturación Verano ${report.period}.xlsx`;
          link.click();
          setTimeout(() => URL.revokeObjectURL(url), 0);
        },
        error: () => {
          this.exporting.set(false);
          this.error.set('No se pudo exportar el informe.');
        },
      });
  }

  private resetReport(): void {
    this.report.set(null);
    this.searchTerm.set('');
    this.error.set('');
  }
}
