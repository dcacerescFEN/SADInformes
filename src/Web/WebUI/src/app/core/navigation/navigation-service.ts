import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../auth/auth-service';

export interface NavigationLink { key: string; label: string; icon: string; url: string | null; }
const DESTINATIONS = [
  ['student', 'Alumnos', 'bi-person-badge', 'studentsMenuUrl', 'studentsMenuClientId'],
  ['teacher', 'Profesores', 'bi-person-lines-fill', 'teachersMenuUrl', 'teachersMenuClientId'],
  ['courses', 'Cursos', 'bi-book', 'coursesMenuUrl', 'coursesMenuClientId'],
  ['exams', 'Exámenes', 'bi-clipboard-check', 'examsMenuUrl', 'examsMenuClientId'],
  ['activities', 'Actividades', 'bi-calendar-event', 'activitiesMenuUrl', 'activitiesMenuClientId'],
  ['assistants', 'Ayudantes', 'bi-people', 'assistantsMenuUrl', 'assistantsMenuClientId'],
  ['processes', 'Procesos', 'bi-gear', 'processesMenuUrl', 'processesMenuClientId'],
  ['reports', 'Informes', 'bi-file-earmark-bar-graph', 'reportsMenuUrl', 'reportsMenuClientId'],
  ['administration', 'Administración', 'bi-shield-lock', 'administrationMenuUrl', 'administrationMenuClientId'],
] as const;

function safeUrl(value: unknown): string | null {
  if (typeof value !== 'string' || !/^https?:\/\/[^/?#]/i.test(value)
    || /[\s\\\u0000-\u001f\u007f]/.test(value)) return null;
  try {
    const url = new URL(value);
    return (url.protocol === 'http:' || url.protocol === 'https:') && url.hostname
      && !url.username && !url.password ? value : null;
  } catch { return null; }
}

@Injectable({ providedIn: 'root' })
export class NavigationService {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);
  private readonly menu = signal<Record<string, unknown>>({});
  readonly error = signal('');
  readonly links = computed<NavigationLink[]>(() => {
    if (!this.auth.isAuthenticated()) return [];
    return DESTINATIONS.flatMap(([key, label, icon, urlKey, clientKey]) => {
      const value = this.menu()[clientKey];
      const clientId = typeof value === 'string' ? value.trim() : '';
      return this.auth.hasSiteAccess(clientId)
        ? [{ key, label, icon, url: safeUrl(this.menu()[urlKey]) }] : [];
    });
  });

  studentDetailUrl(studentCode: string, section: string): string | null {
    const base = safeUrl(this.menu()['studentsMenuUrl']);
    const code = studentCode.trim();
    const path = section.trim().replace(/^\/+|\/+$/g, '');
    if (!base || !code || !path) return null;
    const url = new URL(base);
    const prefix = url.pathname.replace(/\/+$/, '');
    url.pathname = `${prefix}/students/detail/${encodeURIComponent(code)}/${path}`;
    url.search = '';
    url.hash = '';
    return url.toString();
  }

  teacherPublicationsUrl(personCode: string): string | null {
    const base = safeUrl(this.menu()['teachersMenuUrl']);
    const code = personCode.trim();
    if (!base || !/^[A-Za-z0-9_-]+$/.test(code)) return null;

    const url = new URL(base);
    url.pathname = url.pathname.replace(/\/+$/, '') + '/publicaciones';
    url.search = '';
    url.searchParams.set('codPersona', code);
    url.hash = '';
    return url.toString();
  }

  studentRequestsUrl(studentCode: string): string | null {
    return this.studentDetailUrl(studentCode, 'registration/requests');
  }

  /** Legacy `alumnos/default.aspx?codigo=<code>&modo=4` (Notas). */
  studentGradesUrl(studentCode: string): string | null {
    return this.studentDetailUrl(studentCode, 'grade-reports/grades');
  }

  /** Legacy `alumnos/default.aspx?codigo=<code>&modo=7` (Avance). */
  studentProgressUrl(studentCode: string): string | null {
    return this.studentDetailUrl(studentCode, 'grade-reports/progress');
  }

  /** Legacy `alumnos/default.aspx?modo=34&codigo=<code>` (Apertura de expediente). */
  studentFileOpeningUrl(studentCode: string): string | null {
    return this.studentDetailUrl(studentCode, 'academic-status/file-opening');
  }

  async load(): Promise<void> {
    this.menu.set({});
    this.error.set('');
    try {
      const config = await firstValueFrom(this.http.get<{ success: boolean; data?: unknown }>('/api/config/site'));
      const menu = config?.data;
      if (config.success !== true || typeof menu !== 'object' || menu === null || Array.isArray(menu))
        throw new Error('Contrato de configuración inválido.');
      this.menu.set(menu as Record<string, unknown>);
    } catch {
      this.menu.set({});
      this.error.set('No se pudo cargar la navegación.');
    }
  }
}
