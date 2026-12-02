/** Types, constants and small helpers shared by the permanence committee report and its editor. */
export interface Option { value: string; text: string; }

export type Resolution = 'APROBADA' | 'DENEGADA';

export interface Filters { periods: Option[]; years: Option[]; careers: Option[]; }

export interface Row {
  studentCode: string;
  requestCode: string;
  causalPeriod: string;
  name: string;
  entryYear: string;
  studentType: string;
  approvedCredits: string | number;
  failedCredits: string | number;
  weightedAverage: string | number;
  relativePosition: string | number;
  fr: string | number;
  mailFen: string;
  mailPersonal: string;
  resolution: string;
  authority: string;
  firstName: string;
  gender: string;
  committeeDate: string;
  observation: string;
  /** Historial de observaciones ya formateado por el informe; vacío si no hay. */
  observationAudit: string;
  updatedAt: string;
}

export interface Report { period: string; entryYear: string; career: string; rows: Row[]; }

export interface SaveResponse {
  success?: boolean;
  message?: string | null;
  data?: {
    message?: string;
    saved?: number;
    observations?: number;
    duplicates?: number;
    emptyObservations?: number;
  } | null;
}

/** Rows carry the report-level career, which the backend returns once per query. */
export interface RowView extends Row { career: string; reportLink: string; selected?: boolean; confirmed?: boolean; }

/** Element of the batch save: `POST /save` receives `{ items: [...] }`. */
export interface SaveItem {
  codSolicitud: string;
  codAlumno: string;
  periodoCausal: string;
  fechaComite: string;
  resolucion: string;
  autoridad: string;
  observacion: string;
}

export const BASE = '/api/reports/regulation/permanence-committee';
export const OBSERVATION_ENDPOINT = '/observation';
/** Legacy `alumnos/default.aspx?codigo=<code>&modo=35` (informe académico del comité). */
export const STUDENT_SECTION = 'grade-reports/commission-academic-report';
export const LIST_ROUTE = '/regulation/permanence-committee';
export const EDIT_ROUTE = '/regulation/permanence-committee/edit';
export const EDIT_PERMISSION = 'REPORT_EDIT_PERMANENCE_COMMITTEE';
export const TITLE = 'Evaluación Comité de Permanencia';
export const OBSERVATION_MAX_LENGTH = 1000;
export const REPORT_UNAVAILABLE = 'No se pudo cargar el informe.';
export const SAVE_SUCCESS = 'Se guardó la evaluación del comité de permanencia.';
export const SAVE_ERROR = 'No fue posible guardar la evaluación del comité.';
export const OBSERVATION_SAVED = 'Se guardó la observación.';
export const OBSERVATION_ERROR = 'No fue posible guardar la observación.';
export const REQUIRED_FIELDS_ERROR =
  'Debe seleccionar la resolución, la autoridad y la fecha del comité.';

export const RESOLUTIONS: readonly Option[] = [
  { value: 'APROBADA', text: 'APROBADA' },
  { value: 'DENEGADA', text: 'DENEGADA' },
];


/** Legacy authorities: approving allows every committee, denial only Comité III. */
export const AUTHORITIES: Record<Resolution, readonly Option[]> = {
  APROBADA: [
    { value: 'Comité Inglés', text: 'Comité Inglés' },
    { value: 'Comité I', text: 'Comité I' },
    { value: 'Comité II', text: 'Comité II' },
    { value: 'Comité III', text: 'Comité III' },
  ],
  DENEGADA: [{ value: 'Comité III', text: 'Comité III' }],
};

/** Legacy cascade: a row without resolution has no authority options yet. */
export function authorityOptions(resolution: string): readonly Option[] {
  if (resolution === 'APROBADA') return AUTHORITIES.APROBADA;
  if (resolution === 'DENEGADA') return AUTHORITIES.DENEGADA;
  return [];
}

function pad(value: number): string {
  return String(value).padStart(2, '0');
}

export function today(): string {
  const now = new Date();
  return `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}`;
}

/** Normalises a stored date to the `yyyy-MM-dd` value of a date input, or null. */
export function dateValue(value: string | null | undefined): string | null {
  const text = (value ?? '').trim();
  const iso = /^(\d{4})-(\d{2})-(\d{2})/.exec(text);
  if (iso) return `${iso[1]}-${iso[2]}-${iso[3]}`;
  const local = /^(\d{2})[/-](\d{2})[/-](\d{4})$/.exec(text);
  if (local) return `${local[3]}-${local[2]}-${local[1]}`;
  return null;
}

/** Legacy sends the committee date as `yyyyMMdd`. */
export function legacyDate(value: string): string {
  return (value ?? '').replace(/\D/g, '');
}

export function dateStamp(date: Date): string {
  return `${date.getFullYear()}${pad(date.getMonth() + 1)}${pad(date.getDate())}`;
}

export interface Entry {
  studentCode: string; requestCode: string; causalPeriod: string; name: string;
  resolution: string; authority: string; committeeDate: string; observation: string;
  confirmed: boolean;
}
