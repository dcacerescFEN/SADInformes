import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpClient, HttpParams } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { NavigationService } from '../../core/navigation/navigation-service';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface Option { value: string; text: string; }
interface Filters { careers: Option[]; mentions: Option[]; periods: Option[]; options: Option[]; }
interface Row {
  studentCode: string; rut: string; name: string; studentType: string; decree: string;
  mention: string; mailFen: string; mailPersonal: string; phone: string;
  detectionDate: string; promotionCursos: string; note: string; promotionTitulo: string;
  openingRequestDate: string; openingDate: string; resolutionDate: string;
  ceremonyPeriod: string; ceremonyState: string; examPeriod: string;
}
interface Report { option: number; career: string; mention: string; period: string; rows: Row[]; }
interface Envelope<T> { success: boolean; data: T; }

const BASE = '/api/reports/ceremony/title-files';

@Component({
  selector: 'app-title-files',
  imports: [ReactiveFormsModule, NgSelectModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="container-fluid px-0 py-4">
      <div class="page-header">
        <div class="d-flex flex-wrap justify-content-between align-items-start gap-3">
          <div>
            <h1 class="page-title"><i class="bi bi-file-earmark-text" aria-hidden="true"></i>
              Flujo Expedientes de T�tulo</h1>
            <p class="page-subtitle mb-0">Alumnos detectados, con expediente en proceso o titulados.</p>
          </div>
          <button type="button" class="btn btn-create" data-action="export"
            [disabled]="exporting() || loading() || !loaded()" (click)="download()">
            <i class="bi bi-file-earmark-excel me-1" aria-hidden="true"></i>
            {{ exporting() ? 'Descargando…' : 'Exportar Excel' }}
          </button>
        </div>
      </div>

      <div class="form-section mb-3">
        <h2 class="section-title"><i class="bi bi-funnel" aria-hidden="true"></i>Filtros</h2>
        <form [formGroup]="form" (ngSubmit)="loadReport()">
          <div class="row g-3 align-items-end">
            <div class="col-lg-3">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="license-option">Flujo</label>
                <ng-select inputId="license-option" formControlName="option" [items]="filters().options"
                  bindLabel="text" bindValue="value" [clearable]="false"
                  class="form-select ng-select-custom" appendTo="body" />
              </div>
            </div>
            <div class="col-lg-2">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="license-career">Carrera</label>
                <ng-select inputId="license-career" formControlName="career" [items]="filters().careers"
                  bindLabel="text" bindValue="value" [clearable]="false"
                  class="form-select ng-select-custom" appendTo="body" />
              </div>
            </div>
            <div class="col-lg-2">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="license-mention">Mención</label>
                <ng-select inputId="license-mention" formControlName="mention" [items]="mentions()"
                  bindLabel="text" bindValue="value" [clearable]="false"
                  class="form-select ng-select-custom" appendTo="body" />
              </div>
            </div>
            <div class="col-lg-3">
              <div class="ng-select-container-custom">
                <label class="floating-label" for="license-period">Período</label>
                <ng-select inputId="license-period" formControlName="period" [items]="filters().periods"
                  bindLabel="text" bindValue="value" [clearable]="false"
                  class="form-select ng-select-custom" appendTo="body" />
              </div>
            </div>
            <div class="col-lg-2 d-flex justify-content-end">
              <button type="submit" class="btn btn-search" data-action="search" [disabled]="loading()">
                <i class="bi bi-search me-1" aria-hidden="true"></i>Buscar
              </button>
            </div>
          </div>
        </form>
      </div>

      @if (error()) { <div class="alert alert-warning" role="alert">{{ error() }}</div> }
      @if (loading()) { <p role="status">Cargando flujo…</p> }
      @if (loaded()) {
        <div class="form-section">
          <h2 class="section-title"><i class="bi bi-table" aria-hidden="true"></i>Resultados</h2>
          <div class="d-flex justify-content-end mb-3">
            <div class="search-box"><app-search (search)="searchTerm.set($event)" /></div>
          </div>
          <app-table [loading]="loading()" aria-label="Flujo Expedientes de T�tulo"
            [data]="rows()" [columns]="columns()" [searchTerm]="searchTerm()"
            [showSummary]="false" [showRowNumber]="false" />
          <p class="fw-semibold mt-3 mb-0">Total: {{ rows().length }}</p>
        </div>
      }
    </div>
  `,
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class TitleFiles implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly navigation = inject(NavigationService);
  private readonly formBuilder = inject(FormBuilder);
  readonly form = this.formBuilder.nonNullable.group({
    option: '1', career: 'TODAS', mention: 'TODAS', period: '99999',
  });
  protected readonly filters = signal<Filters>({ careers: [], mentions: [], periods: [], options: [] });
  protected readonly rows = signal<Row[]>([]);
  protected readonly loading = signal(false);
  protected readonly loaded = signal(false);
  protected readonly exporting = signal(false);
  protected readonly error = signal('');
  protected readonly searchTerm = signal('');
  protected readonly activeOption = signal(1);
  protected readonly activePeriod = signal('99999');
  protected readonly career = signal('TODAS');
  protected readonly mentions = computed(() => {
    const career = this.career();
    if (career === 'IC') return this.filters().mentions.filter(item => ['TODAS', 'MA', 'ME'].includes(item.value));
    if (career === 'TODAS') return this.filters().mentions.filter(item => item.value === 'TODAS');
    return this.filters().mentions.filter(item => item.value === 'NA');
  });
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const option = this.activeOption();
    const columns: TableColumn[] = [
      { key: 'studentCode', name: 'Código', sortable: true,
        link: row => this.navigation.studentFileOpeningUrl((row as Row).studentCode) },
      { key: 'rut', name: 'Rut', sortable: true },
      { key: 'name', name: 'Nombre', sortable: true },
      { key: 'decree', name: 'Decreto', sortable: true },
      { key: 'mention', name: 'Mención', sortable: true },
      { key: 'mailFen', name: 'Mail Fen', sortable: true },
      { key: 'detectionDate', name: 'Detección Título', sortable: true },
      { key: 'promotionCursos', name: 'Promoción Cursos', sortable: true },
      { key: 'note', name: 'Nota', sortable: true },
      { key: 'promotionTitulo', name: 'Promoción Título', sortable: true },
      { key: 'openingRequestDate', name: 'Solicitud Apertura', sortable: true },
    ];
    if (option >= 2) columns.push({ key: 'openingDate', name: 'Apertura Expediente', sortable: true });
    if (option === 3) {
      columns.push({ key: 'resolutionDate', name: 'Resolución', sortable: true },
        { key: 'ceremonyPeriod', name: 'Ceremonia', sortable: true },
        { key: 'ceremonyState', name: 'Estado Ceremonia', sortable: true });
    }
    return columns;
  });

  ngOnInit(): void {
    this.http.get<Envelope<Filters>>(BASE + '/filters')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: result => {
          if (!result.success || !result.data) { this.error.set('No se pudieron cargar los filtros.'); return; }
          this.filters.set(result.data);
          const period = result.data.periods[0]?.value ?? '99999';
          this.form.patchValue({ period }, { emitEvent: false });
          this.loadReport();
        },
        error: () => this.error.set('No se pudieron cargar los filtros.'),
      });
    this.form.controls.career.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(value => {
      this.career.set(value);
      const valid = this.mentions().some(item => item.value === this.form.controls.mention.value);
      if (!valid) this.form.controls.mention.setValue(this.mentions()[0]?.value ?? 'TODAS', { emitEvent: false });
    });
  }

  protected loadReport(): void {
    if (this.loading()) return;
    const value = this.form.getRawValue();
    this.loading.set(true);
    this.error.set('');
    this.http.get<Envelope<Report>>(BASE + '/report', {
      params: new HttpParams().set('option', value.option).set('career', value.career)
        .set('mention', value.mention).set('period', value.period),
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        this.loading.set(false);
        if (!result.success || !result.data) { this.error.set('No se pudo cargar el flujo.'); return; }
        this.rows.set(result.data.rows);
        this.activeOption.set(result.data.option);
        this.activePeriod.set(result.data.period);
        this.loaded.set(true);
      },
      error: () => { this.loading.set(false); this.error.set('No se pudo cargar el flujo.'); },
    });
  }

  protected download(): void {
    if (this.exporting()) return;
    const value = this.form.getRawValue();
    this.exporting.set(true);
    this.http.get(BASE + '/export', {
      params: new HttpParams().set('option', value.option).set('career', value.career)
        .set('mention', value.mention).set('period', value.period),
      responseType: 'blob',
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: blob => {
        this.exporting.set(false);
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = 'Flujo Titulo.xlsx';
        link.click();
        URL.revokeObjectURL(url);
      },
      error: () => { this.exporting.set(false); this.error.set('No se pudo exportar el flujo.'); },
    });
  }
}
