# Evaluación Comité de Permanencia

Migración de `SAD/Informes/AplicacionReglamento/EvaluacionComitePermanencia.aspx`.

## Permisos

- Sección: `informes aplicación reglamento` → `PERMISSION_REPORT_VIEW_REGULATION`.
- Lectura: `REPORT_ACCESS` + `REPORT_VIEW_REGULATION`.
- Grabar: además `IECP - EDITAR EVALUACION COMITE PERMANENCIA` →
  `PERMISSION_REPORT_EDIT_PERMANENCE_COMMITTEE`.

## Datos

- Filtros: `GET /api/reports/regulation/permanence-committee/filters`.
  Períodos desde `spRec_PeriodosCausalesComite`, con fallback a
  `spRec_PeriodosAcademicos '20260',0,'NO','SEMESTRAL'`. El período no tiene
  opción **Todos**: se selecciona el primero disponible.
  Años desde `spRec_AnnosIngresoCausalEliminacionComite`.
- La pantalla incluye **Fecha Registro de Comité** en un `form-floating`, por
  defecto hoy.
- Informe: `GET /api/reports/regulation/permanence-committee/report`.
  SP: `spRec_EvaluacionComitePermanencia`.
- Exportación: `GET /api/reports/regulation/permanence-committee/export`.
- Grabación: `POST /api/reports/regulation/permanence-committee/save`.

## Indicadores

El SP principal devuelve los indicadores en cero. La migración los completa con
`spRec_AlumnoIndicadoresTabular` y con `PosicionRelativa`/`FactorRendimiento` de
`Alumnos`, igual que el code-behind legacy.

## Grabación

- SP: `spIns_ComitePermanenciaResolucion` y
  `spIns_ObservacionComitePermanenciaResolucion`.
- Resolución: `APROBADA` o `DENEGADA`.
- Autoridades:
  - APROBADA: Comité Inglés, Comité I, Comité II, Comité III.
  - DENEGADA: Comité III.
- Observación máxima: 1000 caracteres.
- Usuario de auditoría: `AuthService.AuditUserName`.
- Fecha de comité: se normaliza a `yyyyMMdd` para el SP.
- No se implementa envío de correo: en el legacy los métodos de notificación
  existían pero no eran invocados por el flujo de grabación.

## Tabla

Informe Académico Comité (enlace a SADAlumnos, `modo=35`), Nombre, Créditos
Aprobados, Créditos Reprobados, Promedio Pond., Posición Relativa, FR,
Aprobar/Denegar, Resuelve, Observación inline con guardar/borrar/auditoría,
Última modificación y Acción (icono con tooltip). No se muestran Carrera ni Año
de Ingreso, porque tampoco aparecen en la tabla legacy.

La observación se edita inline en la tabla, como el legacy: textarea, guardar,
borrar y auditoría en tooltip. Al guardar o borrar solo se actualiza esa fila;
no se vuelve a cargar el informe completo. La ruta de edición solo modifica resolución y
autoridad; la fecha del comité es solo lectura. Guardar o borrar la observación no
modifica resolución, autoridad ni fecha.

## Rutas

```text
/regulation/permanence-committee
/regulation/permanence-committee/edit
```

En edición, resolución y autoridad usan `ng-select`; los botones van a la derecha
con `btn-clear` (Cancelar) y `btn-create` (Guardar).
