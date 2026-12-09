import { ChangeDetectionStrategy, Component, computed, effect, input, output } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';

export const DEFAULT_PAGE_SIZE = 10;
const PAGE_SIZES = [DEFAULT_PAGE_SIZE, 20, 50];
let nextPickerId = 0;

@Component({
  selector: 'app-page-size-picker',
  imports: [ReactiveFormsModule, NgSelectModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="d-flex align-items-center gap-2">
      <label class="small text-nowrap" [for]="pickerId">Filas por página</label>
      <ng-select [labelForId]="pickerId" class="ng-select-custom ng-select-custom-plain"
        appendTo="body" [items]="options()" [searchable]="true" [clearable]="false" [readonly]="disabled()"
        [formControl]="selection" />
    </div>
  `,
  styles: 'ng-select { width: 5rem; }',
})
export class PageSizePicker {
  readonly value = input(DEFAULT_PAGE_SIZE);
  readonly disabled = input(false);
  readonly sizeChange = output<number>();
  protected readonly pickerId = 'table-page-size-' + nextPickerId++;
  protected readonly selection = new FormControl(DEFAULT_PAGE_SIZE, { nonNullable: true });
  protected readonly options = computed(() => PAGE_SIZES.includes(this.value())
    ? PAGE_SIZES : [...PAGE_SIZES, this.value()].sort((a, b) => a - b));

  constructor() {
    effect(() => {
      const value = this.value();
      if (this.selection.value !== value) this.selection.setValue(value, { emitEvent: false });
    });
    this.selection.valueChanges.pipe(takeUntilDestroyed()).subscribe(size => {
      if (PAGE_SIZES.includes(size) && size !== this.value()) this.sizeChange.emit(size);
    });
  }
}
