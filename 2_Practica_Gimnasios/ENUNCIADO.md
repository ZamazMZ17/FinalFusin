# Práctica 2 (parecida al examen de la mañana) - Cadena de gimnasios

Mismo formato: Entity Framework + capas (Datos, Negocio, Presentación), nombres con el apellido paterno.

## Caso
Una cadena de gimnasios abre sedes que operan bajo distintas franquicias y reciben equipos de distintos distribuidores. Script: `SedesFitDB.sql` (la tabla Sede empieza vacía; hay 1 franquicia y 1 distribuidor eliminados para probar los combos).

## Validaciones
1. No registrar una sede si la combinación Franquicia + Distribuidor ya existe en otra sede no eliminada.
2. Al registrar: FechaClausura nula y Estado = 'Operativa'.
3. FechaClausura se llena cuando el estado cambia a 'Clausurada' y no puede ser menor a FechaInauguracion.
4. No eliminar una sede sin FechaClausura. Siempre preguntar antes de eliminar.
5. Eliminación lógica (Eliminado = 1). Las eliminadas no salen en listados ni reportes.

## Puntaje
- (0.5) Combo solo con franquicias no eliminadas.
- (0.5) Combo solo con distribuidores no eliminados.
- (3) Grilla: Id Sede, Nombre de la Sede, Franquicia (Nombre), Distribuidor (RazonSocial), Fecha Inauguración, Fecha Clausura, Estado.
- (3) Registrar: (1) no duplicar Franquicia + Distribuidor, (1) FechaClausura nula, (1) FechaInauguracion no mayor a hoy.
- (3) Modificar: (1) cualquier campo, (1) si Estado = 'Clausurada' FechaClausura obligatoria y no menor a FechaInauguracion, (1) al cambiar Franquicia o Distribuidor no generar duplicado.
- (2) Eliminar lógico solo con FechaClausura, siempre preguntando.
- (3) Reporte de sedes activas (Eliminado = 0) filtradas por un Distribuidor de un ComboBox, mostrando también los días de funcionamiento: `(DateTime.Today - sede.FechaInauguracion).Days`.
- (3) Reporte de sedes clausuradas en un rango de fechas (FechaClausura en el rango), con el nombre de la sede y el total general de sedes clausuradas.
- (2) Compila y funciona.

Estados posibles: 'Operativa', 'EnRemodelacion', 'Clausurada'.
