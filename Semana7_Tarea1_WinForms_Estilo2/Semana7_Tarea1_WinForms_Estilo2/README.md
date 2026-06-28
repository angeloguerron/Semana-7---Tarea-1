# Clima Puyo - Consola de operaciones

Aplicacion WinForms para administrar una plataforma de monitoreo de temperatura y humedad en Puyo.

## Contenido

- Inicio de sesion con roles Admin, Operador y Consulta.
- Navegacion horizontal adaptada al rol autenticado.
- CRUD de usuarios, dispositivos y mediciones.
- Autorizacion centralizada mediante `IAuthorizationService`.
- Registro de accesos denegados.
- Conexion MySQL para MAMP.
- Script SQL y datos de demostracion.
- Sketch Arduino para un sensor DHT11.

## Requisitos

1. Visual Studio 2022 o posterior.
2. Carga de trabajo Desarrollo de escritorio de .NET.
3. MySQL iniciado desde MAMP en el puerto 3306.

## Ejecucion

1. Inicie MySQL desde MAMP.
2. Abra `Clima Puyo Operaciones.slnx`.
3. Revise `MonitoreoAmbiental.WinForms/appsettings.json`.
4. Presione `Ctrl+F5`.

La base utilizada por esta variante es `clima_puyo_operaciones`. La aplicacion crea el esquema al iniciar. El mismo esquema se encuentra en `scripts/database.sql`.

## Accesos

| Usuario | Contrasena | Rol |
|---|---|---|
| `admin` | `Admin123*` | Admin |
| `operador` | `Opera123*` | Operador |
| `consulta` | `Consulta123*` | Consulta |

## Permisos

| Funcion | Admin | Operador | Consulta |
|---|:---:|:---:|:---:|
| Usuarios CRUD | Si | No | No |
| Consultar dispositivos | Si | Si | Si |
| Modificar dispositivos | Si | Si | No |
| Consultar mediciones | Si | Si | Si |
| Crear y editar mediciones | Si | Si | No |
| Eliminar mediciones | Si | No | No |
| Auditoria | Si | No | No |

Las capturas se encuentran en `evidencias/`.
