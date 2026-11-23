# Causal de eliminación

Migración de `SAD/Informes/AplicacionReglamento/CausalEliminacion.aspx`.

## Permisos

- Sección: `informes aplicación reglamento` → `PERMISSION_REPORT_VIEW_REGULATION`.
- Lectura: `REPORT_ACCESS` + `REPORT_VIEW_REGULATION`.
- Confirmar/editar: además `ICP - EDITAR CONFIRMACION CAUSAL ELIMINACION` →
  `PERMISSION_REPORT_EDIT_CAUSAL_CONFIRMATION`.

## Datos

- Filtros: `GET /api/reports/regulation/causal-elimination/filters`.
  Períodos desde `spRec_PeriodosAcademicos '20040', 0, 'NO', 'SEMESTRAL'`.
- Informe: `GET /api/reports/regulation/causal-elimination/report?period=`.
  SP: `spRec_AlumnosCausalEliminacion`.
- Confirmar/no confirmar/editar: `POST /api/reports/regulation/causal-elimination/confirm`.
  SP: `spPro_ConfirmarCausalEliminacion`.

## Acciones

- **Confirmar**: guarda las 10 causales con
  `CONFIRMACION CAUSAL ELIMINACION`; si hay alguna, deja la situación
  `EN CAUSAL DE ELIMINACION`.
- **No Confirmar**: guarda todas las causales en falso.
- **Editar**: solo con el permiso de edición y si la fila ya está confirmada con
  al menos una causal; usa `EDICION CONFIRMACION CAUSAL ELIMINACION`.

La comprobación previa de una confirmación existente no ejecuta
`spRec_AlumnosCausalEliminacion`: consulta directa e indexada por
`(Periodo, Cod_Alumno)` sobre `CausalEliminacionRevision`.

El usuario de auditoría se obtiene con el mismo `AuthService` de SADAlumnos:
usa `actor_username` cuando existe y, si no, `preferred_username`. La IP se toma
de la conexión. Ninguno de los dos viaja en el cuerpo de la petición.

## Notificación

Al confirmar con causales un alumno que aún no estaba confirmado, se envía un
correo best-effort a `Uname@fen.uchile.cl` con las causales seleccionadas. Si el
envío falla, la confirmación queda guardada y se informa el estado.

La implementación usa la misma plantilla HTML del legacy, con logo y pie de página
incrustados como recursos, y agrega copia al correo personal cuando corresponde.

## Tabla

Código, Nombre, Carrera, Situación, las 10 causales (con las abreviaturas legacy),
Acciones, Responsable y Fecha Confirmación.

Debajo de la tabla se mantiene el bloque **Abreviaturas** del legacy con la
explicación de cada columna.

Las acciones Confirmar y No Confirmar son botones solo-icono con tooltip; No
Confirmar usa `btn-outline-danger` para mantenerse visible en modo oscuro.

El código enlaza a:

```text
students/detail/<Código>/grade-reports/commission-academic-report
```

porque el legacy usaba `modo=35`.

## Ruta

```text
/regulation/causal-elimination
```
