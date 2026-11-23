# Auditoría interna causal de eliminación

Migración de `SAD/Informes/AplicacionReglamento/AuditoriaCausalEliminacion.aspx`.

## Permisos

- Sección: `informes aplicación reglamento` → `PERMISSION_REPORT_VIEW_REGULATION`.
- La API exige además `PERMISSION_REPORT_ACCESS_REPORT_MODULE`.
- El legacy no tenía un permiso específico adicional para esta página.

## Datos

- Filtros: `GET /api/reports/regulation/causal-elimination-audit/filters`.
  Períodos desde `spRec_PeriodosCausalesComite`; si no hay, fallback a
  `spRec_PeriodosAcademicos '00000'`.
- Informe: `GET /api/reports/regulation/causal-elimination-audit/report`.
- SP: `spRec_AuditoriaCausalEliminacion` con `Periodo`, `Carrera` y `EstadoAuditoria`.
- Exportación: `GET /api/reports/regulation/causal-elimination-audit/export`.
- Solo lectura.

## Filtros

```text
Período causal: Todos + períodos disponibles
Carrera: Todas, IC, IICG, CA
Estado: Todos, COINCIDE, SOLO_SITUACION, SOLO_CAUSAL
```

La página carga la auditoría automáticamente al entrar, igual que el legacy, y
permite volver a buscar con **Buscar**. **Exportar Excel** está en el encabezado,
con el mismo estilo y posición que los demás informes.

## Tabla

Alumno (solo el código es enlace; el nombre aparece debajo sin enlace), Carrera,
Situación Académica, Período Causal, Estado Auditoría, Usuario Confirma y Fecha
Confirma.

El código enlaza a la ficha nueva de SADAlumnos:

```text
legacy: alumnos/default.aspx?modo=11
nuevo:  students/detail/<Código>/registration/requests
```

`modo=11` corresponde a **Solicitudes**.

## Exportación

Genera un `.xlsx` con las mismas columnas del legacy:

```text
auditoria_causal_eliminacion_<periodo>.xlsx
```

Si el período es **Todos**, usa la fecha actual como sufijo.

## Ruta

```text
/regulation/causal-elimination-audit
```
