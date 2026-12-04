import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpClient } from '@angular/common/http';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface Row { rut: string; name: string; username: string; mailFen: string; mailPersonal: string; }
interface Envelope<T> { success: boolean; data: T; }

const BASE = '/api/reports/ceremony/part-time-professors';
const COLUMNS: readonly TableColumn[] = [
  { key: 'rut', name: 'Rut', sortable: true },
  { key: 'name', name: 'Nombre', sortable: true },
  { key: 'username', name: 'Uname', sortable: true },
  { key: 'mailFen', name: 'Mail Fen', sortable: true },
  { key: 'mailPersonal', name: 'Mail Personal', sortable: true },
];

@Component({
  selector: 'app-part-time-professors',
  imports: [Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="container-fluid px-0 py-4">
      <div class="page-header">
        <div class="d-flex flex-wrap justify-content-between align-items-start gap-3">
          <div>
            <h1 class="page-title"><i class="bi bi-people" aria-hidden="true"></i>
              Profesores Part-Time</h1>
            <p class="page-subtitle mb-0">Profesores part-time registrados en el SAD.</p>
          </div>
          <button type="button" class="btn btn-create" data-action="export"
            [disabled]="exporting() || loading()" (click)="download()">
            <i class="bi bi-file-earmark-excel me-1" aria-hidden="true"></i>
            {{ exporting() ? 'Descargando…' : 'Exportar Excel' }}
          </button>
        </div>
      </div>
      @if (error()) { <div class="alert alert-warning" role="alert">{{ error() }}</div> }
      @if (loading()) { <p role="status">Cargando profesores…</p> }
      @if (loaded()) {
        <div class="form-section">
          <h2 class="section-title"><i class="bi bi-table" aria-hidden="true"></i>Resultados</h2>
          <div class="d-flex justify-content-end mb-3">
            <div class="search-box"><app-search (search)="searchTerm.set($event)" /></div>
          </div>
          <app-table [loading]="loading()" aria-label="Profesores Part-Time"
            [data]="rows()" [columns]="columns" [searchTerm]="searchTerm()"
            [showSummary]="false" [showRowNumber]="false" />
          <p class="fw-semibold mt-3 mb-0">Total: {{ rows().length }}</p>
        </div>
      }
    </div>
  `,
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class PartTimeProfessors implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly rows = signal<Row[]>([]);
  protected readonly loading = signal(false);
  protected readonly loaded = signal(false);
  protected readonly exporting = signal(false);
  protected readonly error = signal('');
  protected readonly searchTerm = signal('');
  protected readonly columns = COLUMNS;

  ngOnInit(): void { this.load(); }

  private load(): void {
    this.loading.set(true);
    this.error.set('');
    this.http.get<Envelope<Row[]>>(BASE + '/report')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: result => {
          this.loading.set(false);
          if (!result.success || !result.data) { this.error.set('No se pudo cargar el informe.'); return; }
          this.rows.set(result.data);
          this.loaded.set(true);
        },
        error: () => { this.loading.set(false); this.error.set('No se pudo cargar el informe.'); },
      });
  }

  protected download(): void {
    if (this.exporting()) return;
    this.exporting.set(true);
    this.http.get(BASE + '/export', { responseType: 'blob' })
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: blob => {
          this.exporting.set(false);
          const url = URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = url;
          link.download = 'Docentes_PartTime.xlsx';
          link.click();
          URL.revokeObjectURL(url);
        },
        error: () => { this.exporting.set(false); this.error.set('No se pudo exportar el informe.'); },
      });
  }
}
