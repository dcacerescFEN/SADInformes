# Ceremony registration status

## Specs
S1. Migrar el informe de Ceremonia «InscripcionCeremoniaTitulo» como pantalla de consulta en la nueva app.
S2. Filtros: período académico, estado (`TODOS`, `PENDIENTE`, `PRE CONFIRMADO`, `CONFIRMADO`, `POSPUESTO`, `RENUNCIADO`, `NO CONFIRMADO`, `SIN RESPUESTA`) y carreras `IC - MA`, `IC - ME`, `IICG`, `CA`.
S3. La tabla debe mostrar nombre, Rut, mención, estado, fecha, correos, celular, promoción y resolución, con contadores por estado.
S4. `SIN RESPUESTA` se deriva de `PENDIENTE` cuando el año del período es anterior al año actual.
S5. Exportar a Excel la tabla visible con los filtros aplicados.
S6. Permiso de lectura `REPORT_VIEW_CEREMONY`; la escritura del legacy (`editar ceremonia`) queda fuera de esta primera entrega.

## Tasks
- [x] T1. Backend: filtros, consulta por carrera/mención, deduplicación, estados derivados y export.
- [x] T2. Frontend: catálogo de Ceremonia, ruta, filtros, tabla, contadores y export.
- [x] T3. Tests backend y Angular, documentación.

## Log
L1. «continua con los informes de ceremonia»
L2. Se prioriza la consulta read-only de InscripcionCeremoniaTitulo; la edición y agregar alumno quedan para una siguiente entrega.

L3. Primera entrega implementada: /ceremony/registration-status read-only con filtros, contadores y export; permiso REPORT_VIEW_CEREMONY. Backend 789/789, Angular 591/591, build correcto.

L4. Ajuste visual: badges de estado con colores distintos, mismo badge en la columna Estado y contadores; columnas visibles alineadas al orden del legacy (incluye Tipo Alumno, Numero Actualizado, Fecha Actualización Funcionario).

L5. Se agregó columna Acciones al inicio con edición de estado y Numero Actualizado; POST /update usa spMod_CeremoniaTitulacionAlumno conservando los demás campos. Permiso REPORT_EDIT_CEREMONY. Backend 789/789, Angular 592/592.

L6. La edición se movió a ruta separada /ceremony/registration-status/edit, igual que Comité de Permanencia; la columna Acciones navega con los datos de la fila. Angular 594/594.

L7. Se agregó Agregar alumno: panel de búsqueda por promoción/carrera/texto, GET/POST /students y alta PENDIENTE con permiso REPORT_EDIT_CEREMONY. Backend 789/789, Angular 595/595.

L8. Agregar alumno se movió a ruta separada /ceremony/registration-status/add; el botón está junto a Exportar. Se verificó el SP real de candidatos con SQL Server (10 filas) y el mapeo EF de Promedio decimal.

L9. Agregar alumno: carrera Todos|NA, filtros con título y lupa; se excluyen alumnos ya presentes en el período de ceremonia.

L10. Agregar alumno excluye a cualquier alumno con registro previo de ceremonia (cualquier período/estado), evitando que reaparezca al cambiar el período.

L11. Resumen de ceremonia implementado en /ceremony/registration-summary con período, tabla Carrera/Mención/Estado/Alumnos, total y buscador. Backend 790/790, Angular 597/597.

L12. Resumen: período movido al page-title con carga automática; pie separa Total filas y Alumnos para evitar confundir 12 filas agrupadas con 388 alumnos.

L13. Profesores Part-Time migrado en /ceremony/part-time-professors con buscador y export; SP fijo a 2014. Backend 790/790, Angular 598/598.

L14. Flujo Expedientes de Licenciatura migrado en /ceremony/license-files con filtros, columnas dinámicas, buscador y export. Solicitud Apertura queda pendiente de la API GestionTitulación. Backend 791/791, Angular 599/599.

L15. Flujo Expedientes de Título migrado en /ceremony/title-files con filtros, columnas dinámicas, buscador y export; SP real verificado. Backend 792/792, Angular 599/599.
