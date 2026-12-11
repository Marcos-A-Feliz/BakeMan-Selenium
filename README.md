# BakeMan - Proyecto Final (Release 1)

Sistema de gestión de inventario para una panadería. Web ASP.NET Core MVC con SQLite y pruebas automatizadas con
Selenium WebDriver + NUnit (C#), sin Selenium IDE. Proyecto Final de Programación III (ITLA).

## Release 1 (Sprint 1)
| Historia | Funcionalidad | Pruebas |
|---|---|---|
| HU-01 | Gestionar proveedores | PRV-01, PRV-02 |
| HU-02 | Registrar entradas de ingredientes | ENT-01, ENT-02 |
| HU-03 | Registrar salidas de ingredientes | SAL-01, SAL-02 |
| HU-04 | Alerta de stock bajo | ALR-01, ALR-02 |
| HU-05 | Reporte de inventario valorizado | REP-01, REP-02 |
| HU-06 | Panel de indicadores (dashboard) | DSH-01, DSH-02 |

La base del sistema incluye inicio de sesión y gestión de ingredientes. Las historias, los criterios de aceptación y rechazo
y los puntos de historia están en Jira y en `docs/`.

## Estructura
- `src/BakeMan.Web`: aplicación web (controladores, modelos, vistas). La base SQLite `bakeman_release1.db` no se versiona: la aplicación la crea con datos semilla al iniciar.
- `tests/BakeMan.Tests`: pruebas con Page Object Model (`Pages/`), pruebas (`Tests/`) y soporte (`Support/`).
- `reports/`: `ReporteSelenium.html` y `screenshots/`, generados al ejecutar las pruebas.
- `docs/`: backlog de Jira (CSV) y Excel de apoyo.

## Requisitos
.NET 9 SDK y Microsoft Edge. Si solo tienes el runtime 10 de ASP.NET Core, en PowerShell ejecuta antes
`$env:DOTNET_ROLL_FORWARD="LatestMajor"`.

Se realizó un Hotfix debido a errores con chrome, ahora los test se ejecutan con Edge.
Selenium 4.27 no puede descargar `msedgedriver` por su cuenta (el dominio que usa, `msedgedriver.azureedge.net`, ya no
existe). Descarga la versión igual a la de tu Edge desde `https://msedgedriver.microsoft.com/<versión>/edgedriver_win64.zip`,
descomprímela y agrega su carpeta al PATH antes de ejecutar las pruebas:
```
$env:PATH = "$env:LOCALAPPDATA\msedgedriver\<versión>;$env:PATH"
```

## Cómo ejecutar
```
dotnet build BakeManSelenium.slnx
```
Terminal 1 (web en http://localhost:5080, usuario `admin` / `Admin123!`):
```
dotnet run --project src/BakeMan.Web
```
Terminal 2 (pruebas; agrega `HEADLESS=1` para correr sin ventana):
```
dotnet test tests/BakeMan.Tests
```
El reporte queda en `reports/ReporteSelenium.html`.
