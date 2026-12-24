# ALPHANAPSIS-RED

Sistema de banco de sangre desarrollado en ASP.NET MVC.

## Ejecución local

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\start-local.ps1
```

URL local: http://localhost:25177/

## Configuración

El archivo `CLINICA.BancoSangre.Web/Web.config` se mantiene fuera del repositorio porque contiene datos de conexión. Debe configurarse localmente.

La integración RENIEC requiere definir la variable de entorno `FACTILIZA_API_TOKEN`.
