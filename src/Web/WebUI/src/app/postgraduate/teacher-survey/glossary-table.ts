import { TablePagination } from '../../shared/components/table-pagination';
import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { GlossaryEntry } from './teacher-survey-glossary';

/** Glosa de preguntas y escala de respuestas. */
@Component({
  selector: 'app-glossary-table',
  imports: [TablePagination],
  template: `
    <div class="table-responsive">
      <table class="table table-striped table-sm align-middle app-table mb-0">
        <thead>
          <tr><th scope="col">{{ firstColumn() }}</th><th scope="col">Descripción</th></tr>
        </thead>
        <tbody>
          @for (entry of pagination.visibleRows(entries()); track entry.code) {
            <tr><td>{{ entry.code }}</td><td>{{ entry.description }}</td></tr>
          }
        </tbody>
      </table>
    </div>
    <app-table-pagination #pagination [rows]="entries()" />
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class GlossaryTable {
  readonly entries = input<readonly GlossaryEntry[]>([]);
  readonly firstColumn = input('Pregunta');
}
