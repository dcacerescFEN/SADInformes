import { DatePipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import {
  ChangeDetectionStrategy, Component, DestroyRef, OnInit, TemplateRef, computed, inject, signal, viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { takeUntil } from 'rxjs';
import { Search } from '../../shared/components/search';
import { Table, TableColumn } from '../../shared/components/table';

interface AuditRow {
  period: string | null;
  courseCode: string;
  courseName: string | null;
  courseNameEnglish: string | null;
  sectionCode: string | null;
  professorCode: string | null;
  professorName: string | null;
  previousLoad: string;
  currentLoad: string;
  username: string | null;
  updatedAt: string | null;
}

interface AuditResponse { success: boolean; data?: { rows: AuditRow[] }; }

const BASE = '/api/reports/others/academic-load-audit';
const FILTER_LENGTH = 50;

@Component({
  selector: 'app-academic-load-audit',
  imports: [DatePipe, ReactiveFormsModule, Search, Table],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './academic-load-audit.html',
  styles: '.search-box { width: 20rem; max-width: 100%; }',
})
export class AcademicLoadAudit implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly updatedAt = viewChild<TemplateRef<unknown>>('updatedAt');
  protected readonly maxLength = FILTER_LENGTH;
  protected readonly form = inject(FormBuilder).nonNullable.group({
    course: ['', Validators.maxLength(FILTER_LENGTH)],
    professor: ['', Validators.maxLength(FILTER_LENGTH)],
    username: ['', Validators.maxLength(FILTER_LENGTH)],
  });
  protected readonly fields = [
    { key: 'course', label: 'Cátedra', hint: 'Código o nombre en español o inglés.' },
    { key: 'professor', label: 'Profesor', hint: 'RUT, nombre, apellido o código.' },
    { key: 'username', label: 'Username', hint: '' },
  ] as const;
  protected readonly columns = computed<readonly TableColumn[]>(() => [
    { key: 'period', name: 'Período', sortable: true },
    { key: 'courseCode', name: 'Cátedra (Código)', sortable: true },
    { key: 'courseName', name: 'Cátedra (Nombre)', sortable: true, renderUrlAsText: true },
    { key: 'courseNameEnglish', name: 'Cátedra (Nombre Inglés)', sortable: true, renderUrlAsText: true },
    { key: 'sectionCode', name: 'Sección (Código)', sortable: true },
    { key: 'professorCode', name: 'Profesor (Código)', sortable: true },
    { key: 'professorName', name: 'Profesor', sortable: true, renderUrlAsText: true },
    { key: 'previousLoad', name: 'Tiene Carga (Anterior)', sortable: true },
    { key: 'currentLoad', name: 'Tiene Carga (Actual)', sortable: true },
    { key: 'username', name: 'Username', sortable: true, renderUrlAsText: true },
    { key: 'updatedAt', name: 'Fecha Actualización', sortable: true, template: this.updatedAt() },
  ]);
  protected readonly rows = signal<AuditRow[] | null>(null);
  protected readonly searchTerm = signal('');
  protected readonly loading = signal(false);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.form.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.rows.set(null);
      this.searchTerm.set('');
      this.loading.set(false);
      this.error.set('');
    });
    this.show();
  }

  protected show(): void {
    if (this.form.invalid || this.loading()) return;

    this.rows.set(null);
    this.searchTerm.set('');
    this.error.set('');
    this.loading.set(true);
    this.http.get<AuditResponse>(BASE + '/report', { params: this.form.getRawValue() })
      .pipe(takeUntil(this.form.valueChanges), takeUntilDestroyed(this.destroyRef)).subscribe({
        next: response => {
          this.loading.set(false);
          if (response.success && response.data) {
            this.rows.set(response.data.rows);
          } else {
            this.error.set('No se pudo cargar el historial de carga académica.');
          }
        },
        error: () => {
          this.loading.set(false);
          this.error.set('No se pudo cargar el historial de carga académica.');
        },
      });
  }
}
