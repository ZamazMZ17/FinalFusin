# FinalFusin - práctica para el Examen Final FSI (12/12, 19:00)

| Carpeta | Qué es |
|---|---|
| `1_Examen_Manana_Talleres` | El examen del turno mañana (talleres mecánicos), resuelto |
| `2_Practica_Gimnasios` | Otro caso muy parecido (sedes de gimnasio), resuelto. Trae además días de funcionamiento en el reporte 1 |

Cada carpeta tiene `ENUNCIADO.md`, el script `.sql` y la solución `EB_Maldonado_Zamudio_Eli_Yahveh.sln`.

## Para correrlo
1. Ejecuta el `.sql` en SSMS.
2. Cambia `data source=LAPTOP-JDQ2TLR3\SQLEXPRESS` por el servidor de la PC en los 3 `App.config` (Datos, Negocio y Presentación).
3. Abre el `.sln`, compila (NuGet baja EntityFramework 6.4.4 solo) y pon `PresentacionMaldonado` como proyecto de inicio.

## Estructura (igual en los dos)
- `DatosMaldonado`: modelo EF (`ModelEF.edmx`), clases `D...Maldonado` con el CRUD y los reportes, y los DTO (`...ListadoMaldonado`, `...ActivoMaldonado`, `...CerradoMaldonado`) que se llenan con `Select`.
- `NegocioMaldonado`: clases `N...Maldonado` con todas las validaciones.
- `PresentacionMaldonado`: `FormPrincipalMaldonado` con botones (sin MenuStrip), el mantenimiento y los 2 reportes.

En el examen el proyecto se llama `EB_Código_ApellidoPaterno`: pon tu código ahí.
