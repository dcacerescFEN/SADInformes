# Aplicación de reglamento · Auditoría causal de eliminación

Sexto informe de la migración de `Aplicación de reglamento`: `SAD/Informes/AplicacionReglamento/AuditoriaCausalEliminacion.aspx`.

## Specs

S1. Usa el permiso de sección `REPORT_VIEW_REGULATION`, migrado desde `informes aplicación reglamento`; la API exige además `REPORT_ACCESS`.

S2. El informe es solo lectura y usa `spRec_AuditoriaCausalEliminacion` con `Periodo`, `Carrera` y `EstadoAuditoria`.

S3. Los filtros mantienen las opciones legacy: período causal (desde `spRec_PeriodosCausalesComite`, con fallback a `spRec_PeriodosAcademicos '00000'`), carrera `Todas`/`IC`/`IICG`/`CA` y estado `Todos`/`COINCIDE`/`SOLO_SITUACION`/`SOLO_CAUSAL`.

S4. La tabla mantiene las columnas legacy: Alumno (código + nombre), Carrera, Situación Académica, Período Causal, Estado Auditoría, Usuario Confirma y Fecha Confirma.

S5. El código enlaza a la ficha nueva de SADAlumnos. El legacy usaba `alumnos/default.aspx?modo=11`; `modo=11` corresponde a Solicitudes, ruta nueva `students/detail/:id/registration/requests`.

S6. Exportación Excel: el legacy generaba `.xls`; la migración genera `.xlsx` con las mismas columnas.

S7. La página legacy cargaba la auditoría al entrar con los filtros por defecto (`Todos`); se mantiene esa carga inicial.

S8. Pruebas backend y Angular; documentación y verificación integral.

## Tasks

| ID | Specs | Route | Estado |
| --- | --- | --- | --- |
| T1 | S1-S3, S6 | Backend SP wrappers, filtros, query, endpoint, export y pruebas | done |
| T2 | S3-S7 | Frontend catálogo, ruta, página, filtros, enlace, export y pruebas | done |
| T3 | S1-S8 | Documentación y verificación integral | done |

## Log

L1 (usuario): "continua con auditoria causal de eliminacion"

L2 (implementación): backend con `spRec_AuditoriaCausalEliminacion`, fallback de períodos y export XLSX; frontend con filtros, carga inicial automática, 7 columnas, enlace `modo=11` a `registration/requests` y exportación.

L3 (verificación): backend 724/724; Angular 522/522; build correcto.

L4 (UI): Exportar Excel se movió al encabezado con `btn-create`, igual que los demás informes; en Alumno solo el código es enlace y el nombre se muestra debajo sin enlace mediante `TableColumn.subText`.
