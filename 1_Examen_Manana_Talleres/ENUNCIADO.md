# Examen Final FSI 2026-20 (sección 6525, turno mañana) - Talleres mecánicos

Profesor: Gustavo E. Morales Flores. 110 minutos. Entity Framework + capas (Datos, Negocio, Presentación).

Nombres: solución `EB_Apellidos_Nombres`, proyecto `EB_Código_ApellidoPaterno`, y clases, capas, variables y funciones con el apellido paterno (ej. `AlquilerSuarez`). Si no, -2 puntos.

## Caso
Red de talleres mecánicos que operan bajo la marca de concesionarios y reciben repuestos de proveedores. Script: `TalleresDB.sql` (la tabla Taller empieza vacía, se llena con el form).

## Validaciones
1. No registrar un taller si la combinación Concesionario + Proveedor ya existe en otro taller no eliminado.
2. Al registrar: FechaCierre nula y Estado = 'Activo'.
3. FechaCierre se llena cuando el estado cambia a 'Cerrado' y no puede ser menor a FechaApertura.
4. No eliminar un taller sin FechaCierre. Siempre preguntar antes de eliminar.
5. Eliminación lógica (Eliminado = 1). Los eliminados no salen en listados ni reportes.

## Puntaje
- (0.5) Combo solo con concesionarios no eliminados.
- (0.5) Combo solo con proveedores no eliminados.
- (3) Grilla: Id Taller, Nombre del Taller, Concesionario (Nombre), Proveedor (RazonSocial), Fecha Apertura, Fecha Cierre, Estado.
- (3) Registrar: (1) no duplicar Concesionario + Proveedor, (1) FechaCierre nula, (1) FechaApertura no mayor a hoy.
- (3) Modificar: (1) cualquier campo, (1) si Estado = 'Cerrado' FechaCierre obligatoria y no menor a FechaApertura, (1) al cambiar Concesionario o Proveedor no generar duplicado.
- (2) Eliminar lógico solo con FechaCierre, siempre preguntando.
- (3) Reporte de talleres activos (Eliminado = 0) filtrados por un Proveedor de un ComboBox.
- (3) Reporte de talleres cerrados en un rango de fechas (FechaCierre en el rango), con el nombre del taller y el total general de talleres cerrados.
- (2) Compila y funciona.

Estados posibles: 'Activo', 'EnReparacion', 'Cerrado'.
