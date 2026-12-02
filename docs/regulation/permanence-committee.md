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

## Rendimiento

La lectura de prioridad de los alumnos se hace en una sola consulta para todo el
informe; no se consulta `Alumnos` fila por fila. Los indicadores académicos se
calculan con una consulta EF sobre `Alumnos_Catedras` y `ReprobadasReconocidas` para
todos los alumnos del informe, sin ejecutar `spRec_AlumnoIndicadoresTabular` por fila.

La pantalla de edición no ejecuta el informe completo. En modo **Editar** llama solo
a `GET /api/reports/regulation/permanence-committee/entry` con alumno, solicitud,
período causal y nombre; ese endpoint lee la última resolución y la última
observación, sin ejecutar `spRec_EvaluacionComitePermanencia` ni
`spRec_AlumnoIndicadoresTabular`. En modo **Agregar** no hace ninguna petición: la
fila y la fecha vienen del listado.

## Indicadores

El SP principal devuelve los indicadores en cero. La migración los completa con
`spRec_AlumnoIndicadoresTabular` y con `PosicionRelativa`/`FactorRendimiento` de
`Alumnos`, igual que el code-behind legacy.

## Grabación por selección

La primera columna de la tabla es **Acciones**, sin checkbox ni selección múltiple.
Una fila no confirmada muestra **Agregar** y una confirmada **Editar**, ambos solo
icono con tooltip. Abren la misma pantalla de edición enviando `mode=add` o
`mode=edit` y la **Fecha Registro de Comité** seleccionada en los filtros. El botón **Grabar** del
encabezado guarda en una sola petición todas las filas seleccionadas y actualiza
solo esas filas, sin recargar el informe.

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

La observación se edita inline en la tabla, como el legacy: textarea, **Agregar
observación**, borrar y auditoría en tooltip. El botón Agregar usa el mismo SP que
el legacy; si la observación es duplicada o es la primera y está vacía, muestra el
mensaje sin modificar la fila. Al guardar o borrar solo se actualiza esa fila;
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
