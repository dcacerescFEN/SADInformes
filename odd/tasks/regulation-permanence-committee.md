# Aplicación de reglamento · Evaluación Comité de Permanencia

Octavo informe de la migración de `Aplicación de reglamento`: `SAD/Informes/AplicacionReglamento/EvaluacionComitePermanencia.aspx`.

## Specs

S1. La sección usa `REPORT_VIEW_REGULATION` (legacy `informes aplicación reglamento`). La lectura exige `REPORT_ACCESS`; grabar exige `REPORT_EDIT_PERMANENCE_COMMITTEE` (legacy `IECP - EDITAR EVALUACION COMITE PERMANENCIA`).

S2. La consulta usa `spRec_EvaluacionComitePermanencia` con período causal, año de ingreso y carrera.

S3. Los filtros mantienen: período causal desde `spRec_PeriodosCausalesComite` (fallback `spRec_PeriodosAcademicos '20260',0,'NO','SEMESTRAL'`), año desde `spRec_AnnosIngresoCausalEliminacionComite` y carreras `Todas`/`IC`/`IICG`/`CA`.

S4. La tabla muestra Código, Nombre, Carrera, Año Ingreso, Créditos aprobados/reprobados, Promedio ponderado, Posición relativa, Resolución, Autoridad, Observación y Fecha Comité.

S5. Grabar una evaluación usa `spIns_ComitePermanenciaResolucion` y `spIns_ObservacionComitePermanenciaResolucion`. La resolución solo puede ser `APROBADA` o `DENEGADA`; las autoridades válidas son las del legacy: APROBADA → Comité Inglés, Comité I, Comité II, Comité III; DENEGADA → Comité III. La observación admite hasta 1000 caracteres.

S6. El usuario de auditoría se obtiene con `AuthService.AuditUserName`; la fecha de comité se envía como `yyyyMMdd`.

S7. El correo del legacy estaba definido pero no se invoca; no se implementa envío en esta migración.

S8. Exportación Excel con las columnas disponibles del informe.

S9. Pruebas backend y Angular; documentación y verificación integral.

## Tasks

| ID | Specs | Route | Estado |
| --- | --- | --- | --- |
| T1 | S1-S4 | Permiso, backend lectura, filtros y pruebas | done |
| T2 | S5-S8 | Backend grabar, Excel y pruebas | done |
| T3 | S4-S8 | Frontend catálogo, ruta, tabla, evaluación y export | done |
| T4 | S1-S9 | Documentación y verificación integral | done |

## Log

L1 (usuario): "continua con EvaluacionComitePermanencia.aspx"

L2 (implementación): backend de lectura, filtros, grabación y Excel; frontend con tabla, modal de evaluación por fila, autoridades, observación y exportación. No se implementó correo porque el legacy no invoca esos métodos.

L3 (verificación): backend 768/768; Angular 566/566; build correcto.

L4 (UI): período causal sin Todos (primer período real), fecha de registro de comité en filtros, edición por ruta `/regulation/permanence-committee/edit` en vez de modal, acción icon-only con tooltip, y tabla sin Observación ni auditoría.

L5 (UI/observación): fecha principal en `form-floating`; en edición la fecha es solo lectura; enlace del código a SADAlumnos (`modo=35`); botones de edición a la derecha con estilos del sitio; resolución/autoridad con `ng-select`; observación en formulario separado con guardar/borrar e historial de auditoría.

L6 (observación inline): verificado el legacy; la observación se edita dentro de la tabla con textarea, guardar, borrar y auditoría en tooltip, además de Última modificación. La ruta de edición quedó solo para resolución/autoridad, con fecha de comité no editable.

L7 (columnas legacy): se alineó la tabla al legacy (sin Carrera/Año Ingreso; con Informe Académico Comité, FR y Última modificación); la observación incluye sus botones y auditoría dentro de la misma celda; se agregaron FR y FechaActualizacion al DTO.

L8 (indicadores): el SP principal devuelve créditos/promedio/posición/FR en cero; se completan con `spRec_AlumnoIndicadoresTabular` y los campos de prioridad de `Alumnos`, como el legacy.

L9 (observación incremental): guardar/borrar observación actualiza la fila en memoria y no vuelve a ejecutar la consulta completa del informe.

L10 (agregar observación): verificado el legacy (`AgregarObservacionComite` → `GuardarObservacionDesdeFila` → `spIns_ObservacionComitePermanenciaResolucion`). Se agregó el botón "Agregar observación" y se manejan los resultados 1/0/-1; solo se actualiza la fila cuando el SP inserta (1).

L11 (grabar por selección): se agregaron los checkboxes de selección, selects inline de resolución/autoridad habilitados al seleccionar y el botón Grabar para guardar todas las filas seleccionadas en una sola petición, actualizando solo esas filas.

L12 (checkbox legacy): el checkbox de selección solo se muestra en filas no confirmadas; las confirmadas muestran la acción Evaluar y no permiten selección para Grabar.

L13 (confirmadas): las filas confirmadas no muestran checkbox ni selects inline; muestran el texto de resolución/autoridad y la acción Evaluar. Las no confirmadas mantienen checkbox y selects habilitados al seleccionar.

L14 (acciones por fila): se quitó checkbox/Grabar y la columna de acciones separada; la primera columna es Acciones con Agregar (no confirmada) o Editar (confirmada), navegando a la misma pantalla con mode y la fecha seleccionada.

L15 (acciones/perf): Agregar/Editar quedaron como iconos con tooltip; se eliminó checkbox/Grabar; la lectura de prioridad se batcha en una consulta y el editor usa ng-select con contenedor flotante.

L16 (rendimiento editor): se agregó GET /entry para cargar solo la resolución/observación de una fila; el editor dejó de llamar a /report; modo agregar no hace HTTP; se eliminó el N+1 de Alumnos en el listado.

L17 (rendimiento listado): los indicadores se calculan en una sola consulta EF sobre Alumnos_Catedras y ReprobadasReconocidas; el listado ya no ejecuta un SP por alumno ni SQL crudo.

L18 (selects editor): se quitó la opción vacía de resolución; en modo agregar el placeholder es "Seleccione una opción" y el guardado exige resolución/autoridad válidas.

L19 (guardar editor): el botón Guardar se deshabilita con canSave() hasta tener resolución, autoridad válida y fecha; placeholder estático "Seleccione una opción".

L20 (defaults editor): sin placeholder; modo agregar parte con APROBADA y Comité Inglés; canSave() solo bloquea combinaciones inválidas o sin fecha.
