# Estado de Inscripción a la Ceremonia

`/ceremony/registration-status` migra la consulta read-only de
`Informes/Ceremonia/InscripcionCeremoniaTitulo.aspx`.

## Filtros

- Período académico.
- Estado: TODOS, PENDIENTE, PRE CONFIRMADO, CONFIRMADO, POSPUESTO, RENUNCIADO,
  NO CONFIRMADO o SIN RESPUESTA.
- Carreras: IC - MA, IC - ME, IICG y CA. Se pueden seleccionar varias.

`SIN RESPUESTA` no existe en la tabla: se deriva de `PENDIENTE` cuando el año del
período es anterior al año actual. La deduplicación usa período + código de alumno.

## Tabla y exportación

La tabla usa el mismo orden de columnas visibles del legacy: Id, Nombre, Rut,
Tipo Alumno, Mención, Estado, Fecha Llenó Formulario, Correo Fen, Correo Personal,
Celular, nota, Numero Actualizado, Fecha Resolucion, Promoción y Fecha Actualización
Funcionario. El estado se muestra con un badge de color propio, y los contadores
usan el mismo color para cada estado. Los contadores se calculan sobre las filas
visibles. **Exportar Excel** descarga la misma tabla filtrada como
`Informe de Ceremonia <periodo>.xlsx`.

## API y permisos

Base: `/api/reports/ceremony/registration-status`.

- `GET /filters`
- `GET /report?period=&careers=IC|MA,CA|NA&state=`
- `GET /export`

Las rutas de consulta exigen `PERMISSION_REPORT_ACCESS_REPORT_MODULE` y
`PERMISSION_REPORT_VIEW_CEREMONY`. La columna **Acciones** abre la ruta separada
`/ceremony/registration-status/edit`, que permite editar el estado y el número
actualizado con `POST /update`. Esa escritura exige además
`PERMISSION_REPORT_EDIT_CEREMONY` y conserva los demás datos del alumno.

El botón **Agregar alumno** abre la ruta separada
`/ceremony/registration-status/add`, con búsqueda por período de promoción, carrera (incluye **Todos**) y texto. Los alumnos que ya tienen cualquier registro en la ceremonia no se listan, aunque el registro sea de un período anterior y esté NO CONFIRMADO. Usa `GET /students` para listar titulados disponibles y
`POST /students` para insertarlos como `PENDIENTE`, con la misma validación de
mínimo 3 caracteres y de no duplicar período + alumno del legacy.

## Resumen de ceremonia

`/ceremony/registration-summary` migra `InscripcionCeremoniaEstadisticas.aspx`.
Filtra por período y muestra carrera, mención, estado y cantidad de alumnos, con
total y buscador. Usa `spRec_CeremoniaTitulacionEstadisticas` mediante
`GET /api/reports/ceremony/registration-summary/report`.

El período del resumen está en el encabezado y recarga automáticamente al cambiarlo.
El pie muestra por separado la cantidad de filas y el total de alumnos.

## Profesores Part-Time

`/ceremony/part-time-professors` migra `ProfesoresPartTime.aspx`: lista Rut, Nombre,
Uname, Mail Fen y Mail Personal desde `spRec_Docentes_PartTime`, con buscador y
exportación `Docentes_PartTime.xlsx`. Usa `REPORT_VIEW_CEREMONY`. El SP sigue
fijando el año 2014, por lo que el informe es histórico.

## Flujo Expedientes de Licenciatura

`/ceremony/license-files` migra `FlujosLicenciatura.aspx`. Filtra por flujo
(Pueden Abrir Expediente, Expedientes en Proceso, Licenciaturas con Resolución),
carrera, mención y período (incluye Todos). Usa `spRec_EstadosLicenciatura` y
permite buscar y exportar a Excel. La columna **Solicitud Apertura** queda vacía:
en el legacy se completaba llamando a la API externa GestionTitulación por cada
alumno; esa integración queda pendiente.

## Flujo Expedientes de Título

`/ceremony/title-files` migra `FlujosTitulo.aspx`. Filtra por flujo, carrera,
mención y período; muestra detección de título, promociones, nota, apertura,
resolución y ceremonia, con buscador y exportación. Usa `spRec_EstadosTitulo`.
La columna **Solicitud Apertura** sigue pendiente de la API GestionTitulación.
