# Equivalencia de permisos: SAD legado → SADInformes

SADInformes reemplaza los servicios de la tabla `Permisos` del SAD por permisos y
roles de Keycloak del cliente físico `SADInformes` (o `SADInformes-iis`). Este
documento es la referencia para asignar accesos y para migrar usuarios; **no crea
roles ni asignaciones**.

## Reglas de lectura

- El permiso SAD es solo el punto de partida: el comportamiento del SAD no era
  uniforme (algunas páginas no validaban nada, otras redirigían y otras solo
  ocultaban botones).
- `PERMISSION_REPORT_*` se valida en el backend. Un permiso en el token que no
  corresponda al cliente físico configurado se ignora.
- `ROLE_REPORT_ADMIN` y `ROLE_REPORT_SUPERADMIN` otorgan todo el módulo, como en
  las demás aplicaciones. No habilitan suplantación.
- Los permisos heredados que redirigían a otros sistemas (`consulta alumnos`,
  `solo informes`) no se reproducen: el acceso se decide dentro de SADInformes.

## Permisos de entrada y navegación

| Permiso SAD legado | Equivalente en SADInformes | Observación |
| --- | --- | --- |
| `Viñeta Informes` | `PERMISSION_REPORT_ACCESS_REPORT_MODULE` | Muestra el destino Informes en la navbar. |
| `ver Postgrado` | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Permiso único para todos los informes de Postgrado; reemplaza los permisos específicos por informe. |
| `informes aplicación reglamento` | `PERMISSION_REPORT_VIEW_REGULATION` | Informe Alumnos egresados hace más de tres años (Aplicación de reglamento). `consulta alumnos` y `solo informes` son comportamiento de navegación legado, no permisos de informes, y no se migran; todo usuario necesita además `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `ICP - EDITAR CONFIRMACION CAUSAL ELIMINACION` | `PERMISSION_REPORT_EDIT_CAUSAL_CONFIRMATION` | Confirma, rechaza o edita la causal de eliminación (Aplicación de reglamento). Exige además `PERMISSION_REPORT_VIEW_REGULATION` y `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `IECP - EDITAR EVALUACION COMITE PERMANENCIA` | `PERMISSION_REPORT_EDIT_PERMANENCE_COMMITTEE` | Graba y edita la evaluación del Comité de Permanencia (Aplicación de reglamento). Exige además `PERMISSION_REPORT_VIEW_REGULATION` y `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `informes ceremonia` | `PERMISSION_REPORT_VIEW_CEREMONY` | Sección Ceremonia; habilita la consulta del estado de inscripción. Exige además `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `informes gestion docente` | `PERMISSION_REPORT_VIEW_TEACHING_MANAGEMENT` | Gestión Docente, incluidos Asistencia de Clases, Uso de Salas, Asistencia Profesor y Profesores Cargas Docentes. La consulta y exportación exigen además `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. Cargas Docentes valida el departamento con el catálogo SAD del usuario autenticado. |
| `cadfpreg` | `PERMISSION_REPORT_VIEW_CADFPREG` | Nómina Pago Docentes. Los filtros, la consulta y las exportaciones exigen además `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. El período inicial es el semestre vigente de pregrado disponible en el selector. Si no hay uno, el operador elige el período. |
| `nexocomunicacion` / `reporte_see` (Profesores de Pregrado) | `PERMISSION_REPORT_VIEW_NEXOCOMUNICACION` / `PERMISSION_REPORT_VIEW_SEE` | El acceso desde cada sección exige su permiso y `PERMISSION_REPORT_ACCESS_REPORT_MODULE`, también para exportar. |
| `reporte_see` (Listado Base de Solicitud de Actas) | `PERMISSION_REPORT_VIEW_SEE` | Los filtros, la consulta y la exportación exigen también `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `reporte_see` (Detalle Cantidad de Actas Pendientes) | `PERMISSION_REPORT_VIEW_SEE` | Los filtros, la consulta y la exportación exigen también `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `reporte_see` (Profesores Part Time) | `PERMISSION_REPORT_VIEW_SEE` | Los filtros, la consulta y la exportación exigen también `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| Edición de Asistencia de Clases en Maestro | `PERMISSION_REPORT_EDIT_CLASS_ATTENDANCE` | Guardar asistencia y observaciones exige también los permisos de entrada y consulta de Gestión Docente. La auditoría usa el usuario autenticado. |
| `editar ceremonia` | `PERMISSION_REPORT_EDIT_CEREMONY` | Edita estado y número actualizado del alumno en la ceremonia. Exige además `PERMISSION_REPORT_VIEW_CEREMONY` y `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `informes otros` | `PERMISSION_REPORT_VIEW_OTHER` | Sección Otros del menú legacy. |
| `cuadro de honor` (Cuadro de Honor) | `PERMISSION_REPORT_VIEW_HONOR_ROLL` | El informe exige además `PERMISSION_REPORT_VIEW_OTHER` y `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `generar listas selectivas` (Listas de Alumnos Selectivas) | `PERMISSION_REPORT_VIEW_SELECTIVE_STUDENT_LISTS` | El informe exige además `PERMISSION_REPORT_VIEW_OTHER` y `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `organismos extracurriculares` (Alumnos Participantes en Organismos Extracurriculares) | `PERMISSION_REPORT_VIEW_EXTRACURRICULAR_ORGANIZATIONS` | El informe exige además `PERMISSION_REPORT_VIEW_OTHER` y `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `reporte formulario salud` (Reporte Formulario Salud) | `PERMISSION_REPORT_VIEW_HEALTH_FORM` | La consulta y la exportación exigen además `PERMISSION_REPORT_VIEW_OTHER` y `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `cargaacademica` (Reporte Carga Académica Auditoría) | `PERMISSION_REPORT_VIEW_ACADEMIC_LOAD_AUDIT` | El informe exige además `PERMISSION_REPORT_VIEW_OTHER` y `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `seleccionados deportivos` (Alumnos Seleccionados Deportivos) | `PERMISSION_REPORT_VIEW_SPORTS_TEAM_STUDENTS` | El informe exige además `PERMISSION_REPORT_VIEW_OTHER` y `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `IO - INFORME ALUMNOS DEPORTISTAS` | `PERMISSION_REPORT_VIEW_STUDENT_ATHLETES` | Informe de alumnos deportistas. También exige `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `IO - INFORME DEPORTISTAS ACADEMICO` | `PERMISSION_REPORT_VIEW_STUDENT_ATHLETES_ACADEMIC` | Informe de alumnos deportistas con indicadores académicos. También exige `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `Informes Otros - Facturacion verano` | `PERMISSION_REPORT_VIEW_SUMMER_TUITION_BILLING` | Facturación de Arancel Verano. También exige `PERMISSION_REPORT_VIEW_OTHER` y `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `alumnos notas pendientes` (Alumnos con Notas Pendientes) | `PERMISSION_REPORT_VIEW_PENDING_GRADES` | El informe exige además `PERMISSION_REPORT_VIEW_OTHER` y `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `consulta alumnos` | — | En el SAD expulsaba al módulo de alumnos. No se migra como permiso de informes. |
| `solo informes` | `PERMISSION_REPORT_ACCESS_REPORT_MODULE` | Solo ocultaba botones del encabezado; el nuevo shell no los tiene. |
| `informes acreditación` | `PERMISSION_REPORT_VIEW_ACCREDITATION` | Habilita la sección Acreditación y los informes Table 2.3: FEN Full-time Faculty PRJ production, Resumen de Publicaciones por Autor y Maestro de Publicaciones junto al acceso al módulo. |
| `informes acreditación` + `formulario salud` (Resumen de Publicaciones por departamento) | `PERMISSION_REPORT_VIEW_DEPARTMENT_PUBLICATIONS` | Conserva el permiso del enlace original. También requiere Acreditación y acceso al módulo. |
| `informes acreditación` | `PERMISSION_REPORT_ACCESS_REPORT_MODULE` | Era un requisito adicional en varias páginas de Postgrado. |
| `cuadro de honor` | `PERMISSION_REPORT_ACCESS_REPORT_MODULE` | En Postgrado era requisito adicional de rankings; allí lo cubre el permiso del informe (`PERMISSION_REPORT_VIEW_POSTGRADUATE`). En Pregrado lo reemplaza `PERMISSION_REPORT_VIEW_HONOR_ROLL`. |
| `encuesta egresados` (Otros · Estadísticas Encuesta de Egresados) | `PERMISSION_REPORT_VIEW_GRADUATE_SURVEY_STATISTICS` | El informe exige además `PERMISSION_REPORT_VIEW_OTHER` y `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `encuesta egresados` (Otros · Estadísticas de Profesores de la Encuesta de Egresados) | `PERMISSION_REPORT_VIEW_GRADUATE_SURVEY_TEACHERS` | El informe exige además `PERMISSION_REPORT_VIEW_OTHER` y `PERMISSION_REPORT_ACCESS_REPORT_MODULE`. |
| `ver Postgrado` + `encuesta egresados` (Estadísticas encuesta salida) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `reporte proximas licenciaturas` | `PERMISSION_REPORT_ACCESS_REPORT_MODULE` | Solo controlaba la visibilidad del enlace. |
| `INFORMES - MANTENEDORES POSTGRADO` | `PERMISSION_REPORT_ACCESS_REPORT_MODULE` | El acceso real lo define cada sistema externo. |
| `INFORMES - MANTENEDORES POSTGRADO CONSTANCIAS` | — | Permiso de una aplicación externa; sigue en su sistema. |
| `INFORMES - MANTENEDORES POSTGRADO D Y C` | — | Permiso de una aplicación externa; sigue en su sistema. |
| `INFORMES - MANTENEDORES POSTGRADO NCE POSTGRADO` | — | Gestión no migrada; sigue en Maestro. |
| `INFORMES - POSTGRADO I NCE POSTGRADO` | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; el listado y el informe requieren este permiso |

La causal de eliminación separa lectura de escritura: `GET /api/reports/regulation/causal-elimination/report`
y `/filters` exigen `PERMISSION_REPORT_ACCESS_REPORT_MODULE` y
`PERMISSION_REPORT_VIEW_REGULATION`, mientras que `POST /api/reports/regulation/causal-elimination/confirm`
exige además `PERMISSION_REPORT_EDIT_CAUSAL_CONFIRMATION`. El usuario y la dirección del cliente
que registra la escritura provienen del contexto autenticado, nunca del cuerpo de la petición.

La evaluación del Comité de Permanencia sigue la misma separación: `GET /api/reports/regulation/permanence-committee/filters`,
`/report` y `/export` exigen `PERMISSION_REPORT_ACCESS_REPORT_MODULE` y `PERMISSION_REPORT_VIEW_REGULATION`,
mientras que `POST /api/reports/regulation/permanence-committee/save` exige además
`PERMISSION_REPORT_EDIT_PERMANENCE_COMMITTEE`. El usuario de auditoría también proviene del contexto
autenticado (`AuthService.AuditUserName`) y la fecha del comité se envía al procedimiento como fecha.

## Informes migrados

Todos los informes de Postgrado usan el mismo permiso `PERMISSION_REPORT_VIEW_POSTGRADUATE`.
El permiso anterior `PERMISSION_REPORT_ACCESS_REPORT_MODULE` solo habilita la entrada al módulo.

| Permiso SAD legado | Equivalente en SADInformes | Estado |
| --- | --- | --- |
| `ver Postgrado` + `informes acreditación` (Encuesta docente por curso) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado |
| `ver Postgrado` + `informes acreditación` (Alumnos sin contestar encuesta docente) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` + `informes acreditación` (Cursos vs alumnos) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| Sin validación propia en el code-behind legado (Cursos Profesores Postgrado) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` + `cuadro de honor` (Inscripción masiva: consulta) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado |
| Inscripción masiva: botón Inscribir (antes sin permiso separado) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; exige también el permiso de consulta |
| `ver Postgrado` + `cuadro de honor` (Inscripción encuesta salida: consulta) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| Inscripción encuesta salida: botón Inscribir (antes sin permiso separado) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; exige también el permiso de consulta |
| `ver Postgrado` + `cuadro de honor` (Ranking notas ponderado) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` + `cuadro de honor` (Alumnos matriculados MBA) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` + `cuadro de honor` (Profesores confirmados por cátedra) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` + `cuadro de honor` (Reporte áreas y cátedras) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` + `cuadro de honor` (Reporte Vista SAD Sigma) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` + `cuadro de honor` (Defensas de tesis) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` + `cuadro de honor` (Ayudantías Postgrado Sigma) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` (Estadísticas encuesta entrada) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` (Evaluación docente/curso) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` (Datos personales Postgrado) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` + `cuadro de honor` (Registro de tesis Postgrado) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` (Estadísticas ISS Postgrado) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` (Estadísticas Encuesta Alumni) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` + `informes acreditación` (Avances AFE) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` (Próximas Licenciaturas Pregrado) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` (Actividades Cursos Postgrado) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| `ver Postgrado` + `cuadro de honor` (Pago Derecho Básico: consulta) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; requiere asignación en Keycloak |
| Pago Derecho Básico: Guardar (antes sin permiso separado) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; exige también el permiso de consulta |
| `ver Postgrado` + `cuadro de honor` (Rankings) | `PERMISSION_REPORT_VIEW_POSTGRADUATE` (propuesto) | Pendiente |
| `INFORMES - POSTGRADO I NCE POSTGRADO` | `PERMISSION_REPORT_VIEW_POSTGRADUATE` | Implementado; reemplaza el iframe/cookie de Maestro |
| `INFORMES - MANTENEDORES POSTGRADO NCE POSTGRADO` | — | Gestión no migrada; `Bloquear/Activar` sigue en Maestro. |

Los nombres propuestos **no existen todavía** en Keycloak: se definen al migrar
cada informe, con su prueba de autorización.

Programación Docente Postgrado X Programa y Modalidad agrega el permiso
`PERMISSION_REPORT_VIEW_POSTGRADUATE`. Su página legada no
incluye una validación específica en el code-behind; la migración protege tanto
el catálogo como el listado con este permiso o los roles administrativos REPORT.
No se crean roles ni asignaciones de Keycloak automáticamente.

Cursos Profesores Postgrado agrega `PERMISSION_REPORT_VIEW_POSTGRADUATE`.
Además del permiso, el alcance de datos depende del usuario SAD configurado en
AppConfig (`PostgraduateUser`, con `mvenegas` como valor nulo predeterminado):
la API solo devuelve los departamentos visibles para ese usuario y rechaza el
resto antes de ejecutar el informe. El usuario no se elige desde el cliente.

## Diferencias de comportamiento a tener presentes

1. El SAD consultaba la tabla `Permisos` en cada sesión y aceptaba `*` como acceso
   total. SADInformes solo confía en el token del cliente físico.
2. En el SAD, ocultar un enlace no protegía la operación. Aquí toda consulta de
   datos exige un permiso de backend; ocultar un elemento de la interfaz es solo
   presentación.
3. `consulta alumnos` expulsaba a otro módulo y `solo informes` cambiaba el
   encabezado: son diferencias de navegación del sistema legado, no permisos de
   informes, y no se replican.
4. La suplantación de usuarios del SAD no se incorporó a SADInformes.

## Cómo asignar acceso

1. Crear en Keycloak, dentro del cliente `SADInformes`, el rol
   `PERMISSION_REPORT_ACCESS_REPORT_MODULE` y los permisos `PERMISSION_REPORT_*` que existan.
2. Asignar a cada usuario o grupo solo los permisos de los informes que necesita.
3. Verificar con un token real que `resource_access.SADInformes.roles` los incluye;
   sin eso la API responde 403 aunque la navbar muestre el destino.
