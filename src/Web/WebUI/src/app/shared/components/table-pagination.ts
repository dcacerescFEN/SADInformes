import { ChangeDetectionStrategy, Component, computed, input, linkedSignal, signal } from '@angular/core';
import { DEFAULT_PAGE_SIZE, PageSizePicker } from './page-size-picker';

@Component({
  selector: 'app-table-pagination',
  imports: [PageSizePicker],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mt-2 mb-3">
      <app-page-size-picker [value]="pageSize()" (sizeChange)="changeSize($event)" />
      @if (totalPages() > 1) {
        <nav aria-label="Paginación de la tabla">
          <ul class="pagination mb-0">
            <li class="page-item" [class.disabled]="page() === 1">
              <button type="button" class="page-link" [disabled]="page() === 1"
                (click)="setPage(page() - 1)">Anterior</button>
            </li>
            <li class="page-item disabled"><span class="page-link">Página {{ page() }} de {{ totalPages() }}</span></li>
            <li class="page-item" [class.disabled]="page() === totalPages()">
              <button type="button" class="page-link" [disabled]="page() === totalPages()"
                (click)="setPage(page() + 1)">Siguiente</button>
            </li>
          </ul>
        </nav>
      }
    </div>
  `,
})
export class TablePagination {
  readonly rows = input<readonly unknown[]>([]);
  readonly resetKey = input<string>();
  protected readonly pageSize = signal(DEFAULT_PAGE_SIZE);
  private readonly requestedPage = linkedSignal({
    source: () => this.resetKey() ?? this.rows(),
    computation: () => 1,
  });
  protected readonly totalPages = computed(() => Math.max(1, Math.ceil(this.rows().length / this.pageSize())));
  protected readonly page = computed(() => Math.min(this.requestedPage(), this.totalPages()));

  visibleRows<T>(rows: readonly T[]): readonly T[] {
    const pageSize = this.pageSize();
    const lastPage = Math.max(1, Math.ceil(rows.length / pageSize));
    const page = rows === this.rows() || this.resetKey() !== undefined ? Math.min(this.requestedPage(), lastPage) : 1;
    const start = (page - 1) * pageSize;
    return rows.slice(start, start + pageSize);
  }

  setPage(page: number): void {
    this.requestedPage.set(Math.max(1, Math.min(page, this.totalPages())));
  }

  protected changeSize(value: number): void {
    this.pageSize.set(value);
    this.setPage(1);
  }
}
