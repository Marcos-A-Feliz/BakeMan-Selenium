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
existe). Hay que descargarlo una vez, con la misma versión de tu Edge (se ve en `edge://settings/help`). Para Edge
158.0.4370.61:
```
$v = "158.0.4370.61"
$dir = "$env:LOCALAPPDATA\msedgedriver\$v"
New-Item -ItemType Directory -Force $dir | Out-Null
Invoke-WebRequest "https://msedgedriver.microsoft.com/$v/edgedriver_win64.zip" -OutFile "$dir\edgedriver.zip"
Expand-Archive "$dir\edgedriver.zip" -DestinationPath $dir -Force
```

## Cómo ejecutar
```
dotnet build BakeManSelenium.slnx
```
Terminal 1 (web en http://localhost:5080, usuario `admin` / `Admin123!`):
```
dotnet run --project src/BakeMan.Web
```
Terminal 2 (pruebas). La primera línea es obligatoria en cada terminal nueva: pone `msedgedriver` en el PATH. Para correr
sin ventana agrega `$env:HEADLESS="1"`.
```
$env:PATH = "$env:LOCALAPPDATA\msedgedriver\158.0.4370.61;$env:PATH"
dotnet test tests/BakeMan.Tests
```
El reporte queda en `reports/ReporteSelenium.html`.
