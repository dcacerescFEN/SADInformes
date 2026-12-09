import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface ApiResponse<T> { success: boolean; data?: T; }

interface Publication {
  id: number;
  title: string | null;
  journal: string | null;
  year: string | null;
  authors: string | null;
  detail: string;
  pic: string;
  stics: string;
  forthcoming: boolean | null;
  hasDocument: boolean | null;
}
interface Report { rows: Publication[]; documentsVerified: boolean; }

const BASE = '/api/reports/accreditation/publication-master';

@Component({
  selector: 'app-publication-master',
  imports: [Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './publication-master.html',
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class PublicationMaster implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly report = signal<Report | null>(null);
  protected readonly rows = computed(() => (this.report()?.rows ?? []).map(row => ({
    ...row,
    documentStatus: row.hasDocument === null ? 'Sin verificar' : row.hasDocument ? 'Con archivo' : 'Sin archivo',
  })));
  protected readonly loading = signal(true);
  protected readonly exporting = signal(false);
  protected readonly downloading = signal<number | null>(null);
  protected readonly error = signal('');
  protected readonly searchTerm = signal('');
  protected readonly rowId = (row: object): number => (row as Publication).id;
  protected readonly columns: readonly TableColumn[] = [
    { key: 'title', name: 'Título', sortable: true, multiline: true, renderUrlAsText: true },
    { key: 'journal', name: 'Journal', sortable: true, renderUrlAsText: true },
    { key: 'year', name: 'Año', sortable: true },
    { key: 'authors', name: 'Autores', sortable: true, multiline: true, renderUrlAsText: true },
    { key: 'detail', name: 'Detalle', sortable: true, multiline: true, renderUrlAsText: true },
    { key: 'pic', name: 'PIC', sortable: true, renderUrlAsText: true },
    { key: 'stics', name: 'STICS', sortable: true, renderUrlAsText: true },
    { key: 'forthcoming', name: 'Forthcoming', sortable: true, cellClass: 'table-boolean-status' },
    {
      key: 'documentStatus', name: 'Archivo', sortable: true,
      action: { actionKey: 'pdf', icon: 'bi-file-earmark-pdf', iconOnly: true, cssClass: 'btn-sm btn-outline-danger', label: 'Descargar PDF' },
      actionVisible: row => (row as Publication).hasDocument === true,
      actionDisabled: () => this.downloading() !== null,
    },
  ];

  ngOnInit(): void {
    this.http.get<ApiResponse<Report>>(BASE + '/report')
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loading.set(false);
          if (response.success && response.data) this.report.set(response.data);
          else this.error.set('No se pudo cargar el maestro de publicaciones.');
        },
        error: () => {
          this.loading.set(false);
          this.error.set('No se pudo cargar el maestro de publicaciones.');
        },
      });
  }

  protected downloadExcel(): void {
    if (!this.rows().length || this.exporting()) return;
    this.exporting.set(true);
    this.error.set('');
    this.http.get(BASE + '/export', { responseType: 'blob' })
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: file => {
          this.exporting.set(false);
          this.save(file, 'maestro_publicaciones.xlsx');
        },
        error: () => {
          this.exporting.set(false);
          this.error.set('No se pudo exportar el maestro a Excel.');
        },
      });
  }

  protected downloadPdf(action: { id: string | number | null | undefined; actionKey: string }): void {
    const id = action.id;
    if (action.actionKey !== 'pdf' || typeof id !== 'number' || this.downloading() !== null) return;

    this.downloading.set(id);
    this.error.set('');
    this.http.get(BASE + '/' + id + '/document', { responseType: 'blob' })
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: file => {
          this.downloading.set(null);
          this.save(file, `paper${id}.pdf`);
        },
        error: () => {
          this.downloading.set(null);
          this.error.set('No se pudo descargar el PDF de esta publicación.');
        },
      });
  }

  private save(file: Blob, name: string): void {
    const url = URL.createObjectURL(file);
    const link = document.createElement('a');
    link.href = url;
    link.download = name;
    link.click();
    setTimeout(() => URL.revokeObjectURL(url), 0);
  }
}
