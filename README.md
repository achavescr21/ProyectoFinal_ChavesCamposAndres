# MatrículaU

Sistema web para registrar estudiantes, administrar la oferta académica y realizar matrículas universitarias.

## Tecnologías

ASP.NET Core MVC, .NET 8, Entity Framework Core, SQL Server, ASP.NET Identity, Razor, jQuery y Chart.js.


## Uso

El estudiante crea su cuenta, selecciona su carrera, consulta los cursos disponibles y utiliza los filtros para localizar las materias. Después selecciona cursos, revisa el resumen y confirma la matrícula. La información registrada se consulta en Mi matrícula.

El administrador mantiene carreras, cursos y docentes. También asocia cursos con carreras, asigna docentes y habilita sus cuentas de acceso.

El docente consulta Mis cursos y abre Ver estudiantes para revisar las matrículas de los cursos que tiene asignados.

## Reglas principales

- Cada estudiante consulta y matricula cursos de su carrera.
- Un estudiante no puede matricular dos veces el mismo curso.
- La confirmación registra el conjunto de cursos mediante una transacción.
- Un docente se asigna a cursos de su misma carrera.
- Una carrera con información relacionada no puede eliminarse.
- Un curso matriculado no puede eliminarse ni cambiarse de carrera.
- Un docente con cursos asignados no puede eliminarse.

## Organización

Models contiene las entidades; ViewModels, los datos de formularios y consultas; Data, el contexto y los roles; Controllers, las acciones; Views, las pantallas; Migrations, el historial de la base; y wwwroot, los recursos de la interfaz.

La base contiene cinco tablas académicas y siete tablas de ASP.NET Identity. Matriculas almacena la relación entre estudiantes y cursos. El historial de migraciones es una tabla técnica adicional.

## Bibliotecas

Chart.js 4.6.3 se incluye en wwwroot/lib/chartjs junto con su licencia. El gráfico administrativo consulta cantidades reales de matrículas y presenta la misma información en una tabla.

