# BakeMan Selenium

Pruebas automatizadas con **Selenium WebDriver + C# (NUnit)** sobre una web nueva de BakeMan (ASP.NET Core MVC + SQLite).
Tarea 4 - Programación III (ITLA). No se usa Selenium IDE: todas las pruebas son código.

## Estructura
- `src/BakeMan.Web`: web (login por cookies + CRUD de ingredientes), SQLite local `bakeman.db` con datos semilla.
- `tests/BakeMan.Tests`: pruebas (Page Object Model), `Support/` (BaseTest, config, capturas, reporte).
- `reports/`: `ReporteSelenium.html` y `screenshots/` generados al ejecutar las pruebas.
- `docs/`: backlog de Jira (CSV de importación y Excel).

## Requisitos
.NET 9 SDK y Google Chrome instalado (Selenium Manager descarga chromedriver automáticamente).

## Cómo ejecutar
Crear la solución (una sola vez):
```
dotnet new sln -n BakeManSelenium
dotnet sln add src/BakeMan.Web tests/BakeMan.Tests
```
Terminal 1 - levantar la web (http://localhost:5080, usuario `admin` / `Admin123!`):
```
dotnet run --project src/BakeMan.Web
```
Terminal 2 - ejecutar las pruebas (agregar `HEADLESS=1` para correr sin ventana):
```
dotnet test tests/BakeMan.Tests
```
El reporte queda en `reports/ReporteSelenium.html`.

## Historias de usuario y pruebas (15 escenarios)
| Historia | Clase de pruebas | Escenarios |
|---|---|---|
| HU-03 Iniciar sesión | LoginTests | LOG-01 feliz, LOG-02 negativa, LOG-03 límites |
| HU-04 Crear ingrediente | CreateIngredientTests | CRE-01, CRE-02, CRE-03 |
| HU-05 Consultar y buscar | SearchIngredientTests | REA-01, REA-02, REA-03 |
| HU-06 Actualizar | UpdateIngredientTests | UPD-01, UPD-02, UPD-03 |
| HU-07 Eliminar con confirmación | DeleteIngredientTests | DEL-01, DEL-02, DEL-03 |

Las historias HU-01, HU-02, HU-08 y HU-09 (web, framework, reporte y entrega) y todos los criterios de aceptación y rechazo están en Jira y en `docs/`.

## Control de versiones
Rama `main`. Cada commit lleva el código de la historia de usuario, por ejemplo `HU-08: pruebas en verde y reporte HTML`.
