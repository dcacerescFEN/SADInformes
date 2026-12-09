import { NgClass, NgTemplateOutlet } from '@angular/common';
import { NgbPopover } from '@ng-bootstrap/ng-bootstrap';
import { Component, ElementRef, TemplateRef, computed, effect, input, linkedSignal, output, signal, viewChild } from '@angular/core';
import { DEFAULT_PAGE_SIZE, PageSizePicker } from './page-size-picker';

export interface TableColumn {
  key: string;
  name: string;
  group?: string;
  responsiveWidth?: number;
  responsivePriority?: number;
  responsiveDetail?: { group: string; label: string };
  template?: TemplateRef<unknown>;
  searchable?: boolean;
  sortable?: boolean;
  multiline?: boolean;
  renderUrlAsText?: boolean;
  action?: TableAction;
  actionVisible?: (row: object) => boolean;
  actionDisabled?: (row: object) => boolean;
  additionalActions?: readonly TableAction[];
  alternateAction?: TableAction;
  alternateActionVisible?: (row: object) => boolean;
  badges?: boolean;
  emphasized?: boolean;
  cellClass?: string;
  link?: (row: object) => string | null;
  popover?: (row: object) => string;
  popoverTitle?: string;
  popoverIcon?: string;
  popoverClass?: string;
  avatar?: (row: object) => string | null;
  icons?: (row: object) => readonly TableIcon[];
  editText?: TableEditText;
  select?: TableSelect;
  subText?: (row: object) => string;
  /** A single colored badge for the cell value. */
  cellBadge?: (row: object) => { text: string; cssClass: string } | null;
}

export interface TableSelectOption {
  value: string;
  text: string;
}

/** Inline select cell; `options` may depend on the row, as in a cascade. */
export interface TableSelect {
  options: readonly TableSelectOption[] | ((row: object) => readonly TableSelectOption[]);
  value: (row: object) => string;
  input: (row: object, value: string) => void;
  disabled?: (row: object) => boolean;
  visible?: (row: object) => boolean;
  ariaLabel?: (row: object) => string;
}

export interface TableEditText {
  editing: (row: object) => boolean;
  value: (row: object) => string;
  maxLength?: number;
  input: (row: object, value: string) => void;
  actions?: readonly TableAction[];
  audit?: (row: object) => string;
  auditLabel?: string;
}

export interface TableIcon {
  icon: string;
  label: string;
  cssClass?: string;
}

export interface TableAction {
  icon?: string;
  label: string | ((row: object) => string);
  actionKey: string;
  cssClass?: string;
  ariaLabel?: (row: object) => string;
  iconOnly?: boolean;
  visible?: (row: object) => boolean;
}

const DETAIL_CONTROL_WIDTH = 44;
const DEFAULT_COLUMN_WIDTH = 128;
let nextDetailId = 0;

@Component({
  selector: 'app-table',
  imports: [NgClass, NgTemplateOutlet, NgbPopover, PageSizePicker],
  template: `
    <div class="table-container">
      <div #tableViewport class="table-responsive">
        <table class="table table-hover align-middle app-table" [class.table-striped]="!responsive()"
          [class.table-adaptive]="responsive()"
          [attr.aria-busy]="loading()">
          @if (hasHiddenColumns()) {
            <colgroup>
              <col class="table-detail-control" />
              @for (column of visibleColumns(); track column.key) { <col /> }
            </colgroup>
          }
          <thead>
            @if (columnGroups().length > 0) {
              <tr>
                @if (hasHiddenColumns()) { <td></td> }
                @if (selectionEnabled()) { <td></td> }
                @if (showRowNumber()) { <td></td> }
                @for (group of columnGroups(); track $index) {
                  @if (group.name) {
                    <th scope="colgroup" [attr.colspan]="group.span" class="text-center">{{ group.name }}</th>
                  } @else {
                    <td [attr.colspan]="group.span"></td>
                  }
                }
              </tr>
            }
            <tr>
              @if (hasHiddenColumns()) { <th scope="col"><span class="visually-hidden">Detalle</span></th> }
              @if (selectionEnabled()) {
                <th>{{ selectionLabel() }}</th>
              }
              @if (showRowNumber()) {
                <th>{{ rowNumberLabel() }}</th>
              }
              @for (column of visibleColumns(); track column) {
                <th [attr.aria-sort]="ariaSort(column)" [class.fw-bold]="column.emphasized">
                  @if (column.sortable) {
                    <button
                      class="btn btn-link p-0 text-reset text-decoration-none fw-bold table-sort-button"
                      type="button"
                      (click)="toggleSort(column)"
                    >
                      <span>{{ column.name }}</span>
                      <i
                        class="bi ms-1"
                        [ngClass]="
                          sortColumn() !== column.key
                            ? 'bi-arrow-down-up'
                            : sortDirection() === 'asc'
                              ? 'bi-caret-up-fill'
                              : 'bi-caret-down-fill'
                        "
                        aria-hidden="true"
                      ></i>
                    </button>
                  } @else if (column.emphasized) {
                    <span class="btn btn-link p-0 text-reset text-decoration-none fw-bold">{{
                      column.name
                    }}</span>
                  } @else {
                    {{ column.name }}
                  }
                </th>
              }
            </tr>
          </thead>
          <tbody>
            @if (loading()) {
              @for (skeleton of skeletonRows; track skeleton) {
                <tr class="table-skeleton-row" aria-hidden="true">
                  @if (hasHiddenColumns()) { <td></td> }
                  @if (selectionEnabled()) {
                    <td><span class="skeleton skeleton--check"></span></td>
                  }
                  @if (showRowNumber()) {
                    <td><span class="skeleton skeleton--number"></span></td>
                  }
                  @for (column of visibleColumns(); track column; let i = $index) {
                    <td><span class="skeleton" [style.width.%]="skeletonWidth(i)"></span></td>
                  }
                  @if (actions().length > 0) {
                    <td><span class="skeleton skeleton--action"></span></td>
                  }
                </tr>
              }
            } @else {
            @if (getPaginatedData().length === 0) {
              <tr>
                <td
                  [attr.colspan]="
                    visibleColumns().length + (selectionEnabled() ? 1 : 0) + (showRowNumber() ? 1 : 0)
                      + (hasHiddenColumns() ? 1 : 0)
                  "
                  class="text-center empty-state py-4"
                >
                  <i class="bi bi-inbox me-2" style="font-size: 1.5rem;"></i>
                  No se encontraron registros
                </td>
              </tr>
            }

            @for (row of getPaginatedData(); track row; let i = $index) {
              @let details = hasHiddenColumns() ? hiddenDetails(row) : [];
              @let expanded = expandedDetails().has(row);
              <tr
                [class.table-adaptive-stripe]="responsive() && i % 2 === 0"
                [class.row-clickable]="enableRowClick()"
                (click)="enableRowClick() ? rowClick.emit(row) : null"
              >
                @if (hasHiddenColumns()) {
                  <td class="table-detail-toggle-cell">
                    @if (details.length > 0) {
                      <button type="button" class="btn table-detail-toggle"
                        [attr.aria-label]="(expanded ? 'Ocultar detalle' : 'Mostrar detalle') + ' de ' + (getRowId(row) ?? ('fila ' + (i + 1)))"
                        [attr.aria-expanded]="expanded" [attr.aria-controls]="detailId + '-' + i"
                        (click)="$event.stopPropagation(); toggleDetail(row)">
                        <i class="bi" [ngClass]="expanded ? 'bi-caret-down-fill' : 'bi-caret-right-fill'" aria-hidden="true"></i>
                      </button>
                    }
                  </td>
                }
                @if (selectionEnabled()) {
                  <td>
                    @if (!selectionVisible() || selectionVisible()!(row)) {
                      <input
                        class="form-check-input"
                        type="checkbox"
                        [checked]="isRowSelected(row)"
                        (click)="$event.stopPropagation()"
                        (change)="selectionChange.emit(row)"
                      />
                    }
                  </td>
                }
                @if (showRowNumber()) {
                  <td>{{ (currentPage() - 1) * effectivePageSize() + i + 1 }}</td>
                }
                @for (column of visibleColumns(); track column) {
                  @if (column.key !== 'Actions') {
                    @if (column.template) {
                      <td [ngClass]="column.cellClass">
                        <ng-container [ngTemplateOutlet]="column.template" [ngTemplateOutletContext]="{ $implicit: row }" />
                      </td>
                    } @else if (column.additionalActions || column.alternateAction) {
                      <td class="table-action-cell">
                        @if (column.alternateAction && column.alternateActionVisible?.(row)) {
                          <button
                            class="btn"
                            type="button"
                            [ngClass]="column.alternateAction.cssClass"
                            [disabled]="isColumnActionDisabled(row, column)"
                            [attr.aria-label]="
                              column.alternateAction.ariaLabel?.(row) ??
                              actionLabel(column.alternateAction, row)
                            "
                            [attr.title]="
                              column.alternateAction.ariaLabel?.(row) ??
                              actionLabel(column.alternateAction, row)
                            "
                            (click)="
                              $event.stopPropagation();
                              onAction(getRowId(row), column.alternateAction.actionKey)
                            "
                          >
                            @if (column.alternateAction.icon) {
                              <i
                                class="bi"
                                [ngClass]="column.alternateAction.icon"
                                aria-hidden="true"
                              ></i>
                            }
                            @if (!column.alternateAction.iconOnly) {
                              {{ actionLabel(column.alternateAction, row) }}
                            }
                          </button>
                        } @else if (isColumnActionVisible(row, column)) {
                          @if (column.action; as action) {
                            <button
                              class="btn"
                              type="button"
                              [ngClass]="action.cssClass"
                              [disabled]="isColumnActionDisabled(row, column)"
                              [attr.aria-label]="
                                action.ariaLabel?.(row) ?? actionLabel(action, row)
                              "
                              [attr.title]="action.ariaLabel?.(row) ?? actionLabel(action, row)"
                              (click)="
                                $event.stopPropagation(); onAction(getRowId(row), action.actionKey)
                              "
                            >
                              @if (action.icon) {
                                <i class="bi" [ngClass]="action.icon" aria-hidden="true"></i>
                              }
                              @if (!action.iconOnly) { {{ actionLabel(action, row) }} }
                            </button>
                          }
                          @for (action of column.additionalActions ?? []; track action.actionKey) {
                            @if (action.visible?.(row) ?? true) {
                              <button
                                class="btn ms-1"
                                type="button"
                                [ngClass]="action.cssClass"
                                [disabled]="isColumnActionDisabled(row, column)"
                                [attr.aria-label]="
                                  action.ariaLabel?.(row) ?? actionLabel(action, row)
                                "
                                [attr.title]="action.ariaLabel?.(row) ?? actionLabel(action, row)"
                                (click)="
                                  $event.stopPropagation(); onAction(getRowId(row), action.actionKey)
                                "
                              >
                                @if (action.icon) {
                                  <i class="bi" [ngClass]="action.icon" aria-hidden="true"></i>
                                }
                                @if (!action.iconOnly) { {{ actionLabel(action, row) }} }
                              </button>
                            }
                          }
                        }
                      </td>
                    } @else if (column.badges) {
                      <td>
                        @if (milestoneBadges(getCellValue(row, column.key)); as badges) {
                          @if (badges.user) {
                            <span
                              class="badge bg-primary-subtle text-primary-emphasis border border-primary-subtle"
                            >
                              {{ badges.user }}
                            </span>
                          }
                          @if (badges.date) {
                            <div>
                              <span
                                class="badge bg-info-subtle text-info-emphasis border border-info-subtle mt-1"
                              >
                                {{ badges.date }}
                              </span>
                            </div>
                          }
                        }
                        @if (column.action && isColumnActionVisible(row, column)) {
                          <button
                            class="btn mt-1"
                            type="button"
                            [ngClass]="column.action.cssClass"
                            [disabled]="isColumnActionDisabled(row, column)"
                            [attr.aria-label]="
                              column.action.ariaLabel?.(row) ?? actionLabel(column.action, row)
                            "
                            [attr.title]="
                              column.action.ariaLabel?.(row) ?? actionLabel(column.action, row)
                            "
                            (click)="
                              $event.stopPropagation();
                              onAction(getRowId(row), column.action.actionKey)
                            "
                          >
                            @if (column.action.icon) {
                              <i class="bi" [ngClass]="column.action.icon" aria-hidden="true"></i>
                            }
                            @if (!column.action.iconOnly) { {{ actionLabel(column.action, row) }} }
                          </button>
                        }
                      </td>
                    } @else if (column.popover) {
                      <td class="table-action-cell">
                        @if (isColumnActionVisible(row, column)) {
                          <button
                            class="btn btn-sm btn-outline-warning"
                            type="button"
                            #observationPopover="ngbPopover"
                            [ngbPopover]="column.popover(row)"
                            [popoverTitle]="column.popoverTitle ?? column.name"
                            [disabled]="isColumnActionDisabled(row, column)"
                            [attr.aria-label]="column.popover(row)"
                            placement="auto"
                            triggers="manual"
                            container="body"
                            [popoverClass]="column.popoverClass ?? 'observation-popover'"
                            (mouseenter)="observationPopover.open()"
                            (mouseleave)="observationPopover.close()"
                          >
                            <i class="bi" [ngClass]="column.popoverIcon ?? 'bi-journal-text'" aria-hidden="true"></i>
                          </button>
                        }
                      </td>
                    } @else if (column.action && isColumnActionVisible(row, column)) {
                      <td class="table-action-cell">
                        <button
                          class="btn"
                          type="button"
                          [ngClass]="column.action.cssClass"
                          [disabled]="isColumnActionDisabled(row, column)"
                          [attr.aria-label]="
                            column.action.ariaLabel?.(row) ?? actionLabel(column.action, row)
                          "
                          [attr.title]="
                            column.action.ariaLabel?.(row) ?? actionLabel(column.action, row)
                          "
                          (click)="
                            $event.stopPropagation();
                            onAction(getRowId(row), column.action.actionKey)
                          "
                        >
                          @if (column.action.icon) {
                            <i class="bi" [ngClass]="column.action.icon" aria-hidden="true"></i>
                          }
                          @if (!column.action.iconOnly) { {{ actionLabel(column.action, row) }} }
                        </button>
                      </td>
                    } @else if (column.cellBadge?.(row); as badge) {
                      <td [ngClass]="column.cellClass">
                        <span class="badge" [ngClass]="badge.cssClass">{{ badge.text }}</span>
                      </td>
                    } @else if (column.link?.(row); as href) {
                      <td [class.table-cell-multiline]="column.multiline">
                        <a [href]="href" target="_blank" rel="noopener noreferrer">
                          {{ getCellValue(row, column.key) }}
                        </a>
                        @if (column.subText?.(row); as subText) {
                          <div class="table-subtext">{{ subText }}</div>
                        }
                      </td>
                    } @else if (column.select && isCellSelectVisible(row, column)) {
                      <td [ngClass]="column.cellClass">
                        <select
                          class="form-select form-select-sm"
                          [attr.data-select]="column.key"
                          [attr.aria-label]="selectLabel(column, row)"
                          [attr.title]="selectLabel(column, row)"
                          [disabled]="isCellSelectDisabled(row, column)"
                          (click)="$event.stopPropagation()"
                          (change)="onCellSelect(column, row, $any($event.target).value)"
                        >
                          @for (option of selectOptions(column, row); track option.value) {
                            <option
                              [value]="option.value"
                              [selected]="option.value === selectValue(column, row)"
                            >
                              {{ option.text }}
                            </option>
                          }
                        </select>
                      </td>
                    } @else if (column.editText && column.editText.editing(row)) {
                      <td [ngClass]="column.cellClass">
                        <div class="table-edit-cell">
                          <textarea class="form-control form-control-sm table-edit-text"
                            [attr.maxlength]="column.editText.maxLength ?? null"
                            [value]="column.editText.value(row)"
                            (input)="column.editText.input(row, $any($event.target).value)"
                            (click)="$event.stopPropagation()"></textarea>
                          @if (column.editText.actions?.length) {
                            <div class="table-edit-actions">
                              @for (action of column.editText.actions; track action.actionKey) {
                                @if (action.visible?.(row) ?? true) {
                                  <button class="btn btn-sm" type="button"
                                    [ngClass]="action.cssClass"
                                    [attr.aria-label]="action.ariaLabel?.(row) ?? actionLabel(action, row)"
                                    [attr.title]="action.ariaLabel?.(row) ?? actionLabel(action, row)"
                                    (click)="$event.stopPropagation(); onAction(getRowId(row), action.actionKey)">
                                    @if (action.icon) {
                                      <i class="bi" [ngClass]="action.icon" aria-hidden="true"></i>
                                    }
                                  </button>
                                }
                              }
                              @if (column.editText.audit?.(row); as audit) {
                                <button class="btn btn-sm btn-outline-warning" type="button"
                                  #editAuditPopover="ngbPopover"
                                  [ngbPopover]="audit"
                                  [popoverTitle]="column.editText.auditLabel ?? 'Auditoría'"
                                  placement="auto" triggers="manual" container="body"
                                  (mouseenter)="editAuditPopover.open()"
                                  (mouseleave)="editAuditPopover.close()"
                                  [attr.aria-label]="column.editText.auditLabel ?? 'Auditoría'">
                                  <i class="bi bi-clock-history" aria-hidden="true"></i>
                                </button>
                              }
                            </div>
                          }
                        </div>
                      </td>
                    } @else if (column.icons) {
                      <td [class.table-cell-multiline]="column.multiline" [ngClass]="column.cellClass">
                        <div class="table-icon-list">
                          @for (item of column.icons(row); track $index) {
                            <div class="table-icon-list__item">
                              <i class="bi" [ngClass]="[item.icon, item.cssClass ?? '']" [attr.title]="item.label" aria-hidden="true"></i>
                              <span class="table-icon-list__label">{{ item.label }}</span>
                            </div>
                          }
                        </div>
                      </td>
                    } @else if (getValueType(getCellValue(row, column.key)) === 'boolean') {
                      <td [class.table-cell-multiline]="column.multiline" [ngClass]="column.cellClass">
                        @if (getCellValue(row, column.key)) {
                          <i class="bi bi-check-circle-fill"></i>
                        } @else {
                          <i class="bi bi-x-circle-fill"></i>
                        }
                      </td>
                    } @else if (getValueType(getCellValue(row, column.key)) === 'array') {
                      <td>
                        <ul>
                          @for (item of $any(getCellValue(row, column.key)); track item) {
                            <li>{{ item }}</li>
                          }
                        </ul>
                      </td>
                    } @else if (!column.renderUrlAsText && getValueType(getCellValue(row, column.key)) === 'url') {
                      <td>
                        <img
                          [src]="getCellValue(row, column.key)"
                          style="width:40px;height:40px;object-fit:cover;border-radius:50%;"
                          alt="Foto"
                        />
                      </td>
                    } @else {
                      <td [class.table-cell-multiline]="column.multiline" [ngClass]="column.cellClass">
                        @if (column.avatar?.(row); as avatarUrl) {
                          <div class="table-cell-with-avatar">
                            <img class="table-cell-avatar" [src]="avatarUrl" alt="" />
                            <span>{{ getCellValue(row, column.key) }}</span>
                          </div>
                        } @else {
                          {{ getCellValue(row, column.key) }}
                        }
                        @if (column.subText?.(row); as subText) {
                          <div class="table-subtext">{{ subText }}</div>
                        }
                      </td>
                    }
                  }
                }

                @if (actions().length > 0) {
                  <td>
                    @for (action of actions(); track $index) {
                      @if (action.actionKey !== 'toggle') {
                        <button
                          class="btn"
                          [ngClass]="action.cssClass"
                          [attr.title]="action.ariaLabel?.(row) ?? actionLabel(action, row)"
                          (click)="onAction(getRowId(row), action.actionKey)"
                        >
                          <i class="bi" [ngClass]="action.icon"></i>
                          @if (!action.iconOnly) { {{ actionLabel(action, row) }} }
                        </button>
                        <span>&nbsp;</span>
                      } @else {
                        <button
                          class="btn"
                          [ngClass]="isRowActive(row) ? 'btn-warning' : 'btn-danger'"
                          (click)="onAction(getRowId(row), action.actionKey)"
                        >
                          <i
                            class="bi"
                            [ngClass]="isRowActive(row) ? 'bi-pause-fill' : 'bi-play-fill'"
                          ></i>
                          {{ isRowActive(row) ? 'Pausar' : 'Activar' }}
                        </button>
                        <span>&nbsp;</span>
                      }
                    }
                  </td>
                }
              </tr>
              @if (details.length > 0) {
                <tr class="table-detail-row" [id]="detailId + '-' + i" [hidden]="!expanded">
                  <td [attr.colspan]="visibleColumns().length + (selectionEnabled() ? 1 : 0) + (showRowNumber() ? 1 : 0)
                    + (actions().length > 0 ? 1 : 0) + 1">
                    @if (expanded) {
                      <div class="table-detail-content">
                        @for (group of details; track group.name) {
                          <section>
                            @if (group.name) { <p class="table-detail-heading">{{ group.name }}</p> }
                            <dl class="table-detail-fields">
                              @for (field of group.fields; track field.key) {
                                <div><dt>{{ field.label }}</dt><dd>{{ field.value }}</dd></div>
                              }
                            </dl>
                          </section>
                        }
                      </div>
                    }
                  </td>
                </tr>
              }
            }
            }
          </tbody>
          @if (footerRow(); as footer) {
            @if (!loading() && data().length > 0) {
              <tfoot class="table-light fw-semibold">
                <tr>
                  @if (hasHiddenColumns()) { <td></td> }
                  @if (selectionEnabled()) { <td></td> }
                  @if (showRowNumber()) { <td></td> }
                  @for (column of visibleColumns(); track column.key; let first = $first) {
                    @if (first) {
                      <th scope="row" [ngClass]="column.cellClass">{{ getCellValue(footer, column.key) }}</th>
                    } @else {
                      <td [ngClass]="column.cellClass">
                        {{ getCellValue(footer, column.key) }}
                        @if (column.subText?.(footer); as subText) {
                          <div class="table-subtext">{{ subText }}</div>
                        }
                      </td>
                    }
                  }
                  @if (actions().length > 0) { <td></td> }
                </tr>
              </tfoot>
            }
          }
        </table>
      </div>

      @if (showSummary() && data().length > 0) {
        <div class="d-flex justify-content-start">
          <div class="me-3">
            @if (mode() === 'server' && total() === null) {
              Mostrando {{ data().length }} registros
            } @else {
              Mostrando {{ getPaginatedData().length }} de
              {{ total() ?? getFilteredData().length }} registros
            }
          </div>
        </div>
      }

      <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mt-2 mb-3">
        <app-page-size-picker [value]="effectivePageSize()" [disabled]="loading()" (sizeChange)="setPageSize($event)" />
        <nav aria-label="Paginación de la tabla">
          <ul class="pagination mb-0">
            <li class="page-item" [ngClass]="{ disabled: currentPage() === 1 }">
              <button class="page-link" type="button" [disabled]="currentPage() === 1"
                (click)="setPage(currentPage() - 1)">
                Anterior
              </button>
            </li>
            @if (mode() === 'server' && total() === null) {
              <li class="page-item disabled"><span class="page-link">Página {{ currentPage() }}</span></li>
            } @else {
              @for (page of range(); track page) {
                @if (page === '...') {
                  <li class="page-item disabled">
                    <span class="page-link">{{ page }}</span>
                  </li>
                } @else {
                  <li class="page-item" [ngClass]="{ active: currentPage() === page }">
                    <button class="page-link" type="button" (click)="setPage(page)">{{ page }}</button>
                  </li>
                }
              }
            }
            <li class="page-item" [ngClass]="{ disabled: currentPage() === nPage() }">
              <button class="page-link" type="button" [disabled]="currentPage() === nPage()"
                (click)="setPage(currentPage() + 1)">
                Siguiente
              </button>
            </li>
          </ul>
        </nav>
      </div>
    </div>
  `,
  styles: `
    .table-adaptive {
      table-layout: fixed;
      width: 100%;
    }
    .table-adaptive th,
    .table-adaptive td,
    .table-adaptive th .btn {
      white-space: normal;
      overflow-wrap: anywhere;
    }
    .table-adaptive .table-sort-button {
      display: inline-flex;
      align-items: center;
      max-width: 100%;
      text-align: start;
    }
    .table-adaptive .table-sort-button > span { min-width: 0; }
    .table-adaptive .table-sort-button > i { flex: none; }
    .table-adaptive-stripe > * { --bs-table-bg-type: var(--bs-table-striped-bg); }
    .table-detail-control { width: ${DETAIL_CONTROL_WIDTH}px; }
    .table-adaptive .table-detail-toggle-cell { padding: 0; text-align: center; }
    .table-detail-toggle {
      width: 2.25rem;
      height: 2.25rem;
      padding: 0;
      color: var(--layout-text);
    }
    .table-detail-toggle:hover,
    .table-detail-toggle:focus-visible {
      color: var(--layout-text);
      background-color: var(--table-row-hover-background);
    }
    .table-detail-toggle:focus-visible { outline: 2px solid var(--secondary-blue); }
    .table-detail-row[hidden] { display: none; }
    .table-adaptive .table-detail-row td {
      --bs-table-bg: var(--table-header-background);
      --bs-table-bg-type: var(--table-header-background);
      --bs-table-color: var(--layout-text);
    }
    .table-detail-content { display: grid; gap: 0.75rem; padding: 0.5rem; }
    .table-detail-heading { font-weight: 600; margin-bottom: 0.375rem; }
    .table-detail-fields {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(min(100%, 12rem), 1fr));
      gap: 0.375rem 1rem;
      margin: 0;
    }
    .table-detail-fields dt { color: var(--layout-muted-text); font-weight: 500; }
    .table-detail-fields dd { margin: 0; }
    .table-cell-multiline {
      white-space: pre-line;
    }
    .table-cell-with-avatar {
      display: flex;
      align-items: flex-start;
      gap: 0.5rem;
    }
    .table-cell-avatar {
      width: 40px;
      height: 54px;
      object-fit: cover;
      border-radius: 0.35rem;
      flex: 0 0 auto;
    }
    .table-icon-list {
      display: grid;
      gap: 0.35rem;
    }
    .table-icon-list__item {
      display: flex;
      align-items: flex-start;
      gap: 0.4rem;
    }
    .table-icon-list__label {
      white-space: pre-line;
    }
    .table-icon-success,
    .table-boolean-status .bi-check-circle-fill { color: var(--success-green); }
    .table-icon-danger,
    .table-boolean-status .bi-x-circle-fill { color: var(--danger-red); }
    .table-action-cell .btn-outline-danger {
      --bs-btn-color: var(--danger-red);
      --bs-btn-border-color: var(--danger-red);
      --bs-btn-hover-bg: var(--danger-red);
      --bs-btn-hover-border-color: var(--danger-red);
      --bs-btn-active-bg: var(--danger-red);
      --bs-btn-active-border-color: var(--danger-red);
      --bs-btn-disabled-color: var(--danger-red);
      --bs-btn-disabled-border-color: var(--danger-red);
    }
    .table-icon-warning { color: var(--warning-yellow); }
    .table-edit-text {
      min-width: 14rem;
      min-height: 4rem;
    }
    .table-edit-cell {
      display: flex;
      align-items: flex-start;
      gap: 0.35rem;
    }
    .table-edit-actions {
      display: flex;
      flex-direction: column;
      gap: 0.25rem;
    }
    .table-action-cell {
      min-width: 6rem;
      text-align: center;
    }
    .row-clickable {
      cursor: pointer;
    }
    .table-subtext {
      margin-top: 0.15rem;
      color: var(--layout-muted-text);
      font-size: 0.85em;
    }
  `,
})
export class Table {
  readonly data = input<readonly object[]>([]);
  readonly footerRow = input<object | null>(null);
  readonly rowId = input<((row: object) => string | number | null | undefined) | null>(null);
  readonly columns = input<readonly TableColumn[]>([]);
  readonly responsive = input(false);
  private readonly tableViewport = viewChild<ElementRef<HTMLElement>>('tableViewport');
  private readonly viewportWidth = signal(0);
  protected readonly detailId = 'table-row-details-' + nextDetailId++;
  protected readonly expandedDetails = signal<ReadonlySet<object>>(new Set());
  protected readonly visibleColumns = computed(() => {
    const columns = this.columns();
    const width = this.viewportWidth();
    if (!this.responsive() || width <= 0 || columns.length < 2) return columns;

    const fixedWidth = (this.selectionEnabled() ? DETAIL_CONTROL_WIDTH : 0)
      + (this.showRowNumber() ? DETAIL_CONTROL_WIDTH : 0)
      + (this.actions().length ? DEFAULT_COLUMN_WIDTH : 0);
    const columnWidth = (column: TableColumn) => column.responsiveWidth ?? DEFAULT_COLUMN_WIDTH;
    if (fixedWidth + columns.reduce((total, column) => total + columnWidth(column), 0) <= width) return columns;

    const prioritized = [...columns].sort((a, b) => (a.responsivePriority ?? 0) - (b.responsivePriority ?? 0));
    const visible = new Set<TableColumn>();
    let remaining = width - fixedWidth - DETAIL_CONTROL_WIDTH;
    for (const column of prioritized) {
      if (visible.size > 0 && columnWidth(column) > remaining) continue;
      visible.add(column);
      remaining -= columnWidth(column);
    }
    return columns.filter(column => visible.has(column));
  });
  private readonly hiddenColumns = computed(() => {
    if (!this.responsive()) return [];
    const visible = new Set(this.visibleColumns());
    return this.columns().filter(column => !visible.has(column));
  });
  protected readonly hasHiddenColumns = computed(() => this.hiddenColumns().length > 0);
  protected readonly columnGroups = computed(() => {
    const columns = this.visibleColumns();
    const groups: { name: string; span: number }[] = [];
    if (!columns.some(column => column.group)) return groups;

    for (const column of columns) {
      const name = column.group ?? '';
      const previous = groups.at(-1);
      if (previous?.name === name) previous.span++;
      else groups.push({ name, span: 1 });
    }
    return groups;
  });
  readonly actions = input<readonly TableAction[]>([]);
  readonly searchTerm = input<string>('');
  readonly showSummary = input<boolean>(true);
  readonly showRowNumber = input<boolean>(true);
  readonly rowNumberLabel = input<string>('#');
  readonly selectionEnabled = input<boolean>(false);
  readonly selectionLabel = input<string>('Seleccionar');
  readonly selectionVisible = input<((row: object) => boolean) | null>(null);
  readonly loading = input<boolean>(false);
  readonly mode = input<'client' | 'server'>('client');
  readonly total = input<number | null>(null);
  readonly page = input<number>(1);
  readonly pageSize = input(DEFAULT_PAGE_SIZE);
  private readonly clientPageSize = linkedSignal(this.pageSize);
  protected readonly effectivePageSize = computed(() => this.mode() === 'server' ? this.pageSize() : this.clientPageSize());
  readonly hasMore = input<boolean>(false);
  readonly pageChange = output<number>();
  readonly pageSizeChange = output<number>();
  readonly sortChange = output<{ key: string; direction: 'asc' | 'desc' }>();
  readonly actionEvent = output<{
    id: string | number | null | undefined;
    actionKey: string;
  }>();
  readonly enableRowClick = input<boolean>(false);
  readonly rowClick = output<any>();
  readonly selectionChange = output<object>();
  public currentPage = signal(1);
  public readonly sortColumn = signal<string | null>(null);
  public readonly sortDirection = signal<'asc' | 'desc'>('asc');
  protected readonly skeletonRows = [0, 1, 2, 3, 4];
  public maxPagesToShow = 5; // Máximo de páginas a mostrar a la izquierda y derecha

  constructor() {
    effect(() => {
      this.data();
      this.searchTerm();
      if (this.responsive()) this.expandedDetails.set(new Set());
      if (this.mode() === 'server') {
        this.currentPage.set(Math.max(1, this.page()));
      } else {
        this.currentPage.set(1);
      }
    });
    effect(onCleanup => {
      const viewport = this.tableViewport()?.nativeElement;
      if (!this.responsive() || !viewport || typeof ResizeObserver === 'undefined') return;

      this.viewportWidth.set(viewport.clientWidth);
      const observer = new ResizeObserver(([entry]) => {
        if (entry && entry.contentRect.width > 0) this.viewportWidth.set(entry.contentRect.width);
      });
      observer.observe(viewport);
      onCleanup(() => observer.disconnect());
    });
  }

  protected hiddenDetails(row: object) {
    const groups = new Map<string, { name: string; fields: { key: string; label: string; value: string | number }[] }>();
    for (const column of this.hiddenColumns()) {
      const value = this.getCellValue(row, column.key);
      if (typeof value !== 'number' && (typeof value !== 'string' || !value.trim())) continue;

      const name = column.responsiveDetail?.group ?? column.group ?? '';
      let group = groups.get(name);
      if (!group) {
        group = { name, fields: [] };
        groups.set(name, group);
      }
      group.fields.push({ key: column.key, label: column.responsiveDetail?.label ?? column.name, value });
    }
    return [...groups.values()];
  }

  protected toggleDetail(row: object): void {
    this.expandedDetails.update(current => {
      const next = new Set(current);
      if (!next.delete(row)) next.add(row);
      return next;
    });
  }

  protected skeletonWidth(index: number): number {
    return 55 + ((index * 13) % 30);
  }

  public setPage(pageNumber: number | string) {
    if (typeof pageNumber === 'string') {
      return;
    }
    const target = Math.max(1, pageNumber);
    if (this.mode() === 'server') {
      if (target !== this.currentPage()) this.pageChange.emit(target);
      return;
    }
    this.currentPage.set(Math.min(target, this.nPage()));
  }

  protected setPageSize(size: number): void {
    if (this.mode() === 'client') {
      this.clientPageSize.set(size);
      this.currentPage.set(1);
      this.expandedDetails.set(new Set());
    }
    this.pageSizeChange.emit(size);
  }

  public nPage() {
    if (this.mode() === 'server' && this.total() === null) {
      return this.currentPage() + (this.hasMore() ? 1 : 0);
    }
    const count = this.mode() === 'server' ? (this.total() ?? 0) : this.getFilteredData().length;
    return Math.max(1, Math.ceil(count / this.effectivePageSize()));
  }

  public range() {
    const totalPages = this.nPage();
    const currentPage = this.currentPage();
    const maxPages = this.maxPagesToShow;
    const pages = [];

    let startPage: number;
    let endPage: number;

    if (totalPages <= maxPages) {
      // Si el número total de páginas es menor o igual al máximo, mostrar todas las páginas
      startPage = 1;
      endPage = totalPages;
    } else {
      // Calcular las páginas a mostrar alrededor de la página actual
      const halfMaxPages = Math.floor(maxPages / 2);

      if (currentPage <= halfMaxPages) {
        // Mostrar desde la primera página si la página actual está cerca del inicio
        startPage = 1;
        endPage = maxPages;
      } else if (currentPage + halfMaxPages >= totalPages) {
        // Mostrar hasta la última página si la página actual está cerca del final
        startPage = totalPages - maxPages + 1;
        endPage = totalPages;
      } else {
        // Mostrar páginas alrededor de la página actual
        startPage = currentPage - halfMaxPages;
        endPage = currentPage + halfMaxPages;
      }
    }

    // Agregar primera página y "..."
    if (startPage > 1) {
      pages.push(1);
      if (startPage > 2) {
        pages.push('...');
      }
    }

    // Agregar páginas dentro del rango calculado
    for (let i = startPage; i <= endPage; i++) {
      pages.push(i);
    }

    // Agregar última página y "..."
    if (endPage < totalPages) {
      if (endPage < totalPages - 1) {
        pages.push('...');
      }
      pages.push(totalPages);
    }

    return pages;
  }

  public getFilteredData() {
    if (this.mode() === 'server') {
      return [...this.data()];
    }
    const term = this.searchTerm().trim().toLowerCase();

    if (!term) {
      return [...this.data()];
    }

    return this.data().filter((item) =>
      this.columns().some(
        (column) =>
          column.key !== 'Actions' &&
          column.searchable !== false &&
          this.getSearchValue(this.getCellValue(item, column.key)).includes(term),
      ),
    );
  }

  public getPaginatedData() {
    const filteredData = this.getSortedData();
    if (this.mode() === 'server') {
      return filteredData;
    }
    const pageSize = this.effectivePageSize();
    const startIndex = (this.currentPage() - 1) * pageSize;
    const endIndex = startIndex + pageSize;
    return filteredData.slice(startIndex, endIndex);
  }

  public onAction(id: string | number | null | undefined, actionKey: string) {
    this.actionEvent.emit({ id, actionKey });
  }

  public toggleSort(column: TableColumn): void {
    if (!column.sortable) {
      return;
    }

    if (this.sortColumn() === column.key) {
      this.sortDirection.update((direction) => (direction === 'asc' ? 'desc' : 'asc'));
    } else {
      this.sortColumn.set(column.key);
      this.sortDirection.set('asc');
    }
    if (this.mode() === 'server') {
      this.sortChange.emit({ key: this.sortColumn()!, direction: this.sortDirection() });
      this.pageChange.emit(1);
    } else {
      this.currentPage.set(1);
    }
  }

  public ariaSort(column: TableColumn): 'ascending' | 'descending' | 'none' {
    if (!column.sortable || this.sortColumn() !== column.key) {
      return 'none';
    }

    return this.sortDirection() === 'asc' ? 'ascending' : 'descending';
  }

  public isColumnActionVisible(row: object, column: TableColumn): boolean {
    return column.actionVisible?.(row) ?? true;
  }

  public actionLabel(action: TableAction, row: object): string {
    return typeof action.label === 'function' ? action.label(row) : action.label;
  }

  public isColumnActionDisabled(row: object, column: TableColumn): boolean {
    return column.actionDisabled?.(row) ?? false;
  }

  public selectOptions(column: TableColumn, row: object): readonly TableSelectOption[] {
    const options = column.select?.options;
    if (!options) return [];
    return typeof options === 'function' ? options(row) : options;
  }

  public selectValue(column: TableColumn, row: object): string {
    return column.select?.value(row) ?? '';
  }

  public selectLabel(column: TableColumn, row: object): string {
    return column.select?.ariaLabel?.(row) ?? column.name;
  }

  public isCellSelectVisible(row: object, column: TableColumn): boolean {
    return column.select?.visible?.(row) ?? true;
  }

  public isCellSelectDisabled(row: object, column: TableColumn): boolean {
    return column.select?.disabled?.(row) ?? false;
  }

  public onCellSelect(column: TableColumn, row: object, value: string): void {
    column.select?.input(row, value);
  }

  public getCellValue(row: object, key: string): unknown {
    return (row as Record<string, unknown>)[key];
  }

  public milestoneBadges(value: unknown): { user: string; date: string } {
    if (typeof value !== 'string') return { user: '', date: '' };
    const [user = '', date = ''] = value.split('\n');
    const candidate = date.trim();
    const parts = /^(\d{2})\/(\d{2})\/(\d{4}) (\d{2}):(\d{2}):(\d{2})$/.exec(candidate);
    const validDate =
      parts !== null &&
      Number(parts[3]) >= 1 &&
      Number(parts[4]) <= 23 &&
      Number(parts[5]) <= 59 &&
      Number(parts[6]) <= 59 &&
      new Date(Date.UTC(Number(parts[3]), Number(parts[2]) - 1, Number(parts[1])))
        .toISOString()
        .slice(0, 10) === `${parts[3]}-${parts[2]}-${parts[1]}`;
    return {
      user: user.trim(),
      date: validDate ? candidate : '',
    };
  }

  private getSearchValue(value: unknown): string {
    if (typeof value === 'string' || typeof value === 'number') {
      return String(value).toLowerCase();
    }

    if (Array.isArray(value)) {
      return value
        .filter(
          (item): item is string | number => typeof item === 'string' || typeof item === 'number',
        )
        .join(' ')
        .toLowerCase();
    }

    return '';
  }

  public getRowId(row: object): string | number | null | undefined {
    const custom = this.rowId();
    if (custom) return custom(row);
    const idKey = this.columns()[0]?.key;

    if (!idKey) {
      return undefined;
    }

    const value = this.getCellValue(row, idKey);

    if (typeof value === 'string' || typeof value === 'number' || value == null) {
      return value;
    }

    return undefined;
  }

  public isRowActive(row: object): boolean {
    return this.getCellValue(row, 'isActive') === true;
  }

  public isRowSelected(row: object): boolean {
    return this.getCellValue(row, 'selected') === true;
  }

  private getSortedData(): object[] {
    if (this.mode() === 'server') {
      return this.getFilteredData();
    }
    const column = this.sortColumn();
    if (!column) {
      return this.getFilteredData();
    }

    const direction = this.sortDirection() === 'asc' ? 1 : -1;
    return this.getFilteredData()
      .map((row, index) => ({ row, index }))
      .sort((left, right) => {
        const comparison = String(this.getCellValue(left.row, column) ?? '').localeCompare(
          String(this.getCellValue(right.row, column) ?? ''),
          undefined,
          { numeric: true, sensitivity: 'base' },
        );
        return comparison === 0 ? left.index - right.index : comparison * direction;
      })
      .map(({ row }) => row);
  }

  public getValueType(value: unknown): 'boolean' | 'array' | 'number' | 'url' | 'other' {
    if (typeof value === 'boolean') {
      return 'boolean';
    }

    if (Array.isArray(value)) {
      return 'array';
    }

    if (typeof value === 'number') {
      return 'number';
    }

    if (
      typeof value === 'string' &&
      (value.startsWith('https://') || value.startsWith('http://'))
    ) {
      return 'url';
    }

    return 'other';
  }
}
