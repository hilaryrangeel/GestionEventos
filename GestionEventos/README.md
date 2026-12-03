# Gestión de eventos de una universidad — ASP.NET Core MVC + SQL Server

## Puesta en marcha
1. **Base de datos:** abre `01_BaseDeDatos.sql` en SSMS / VS y ejecútalo completo.
   Es idempotente: si ya tienes las 5 tablas del diagrama, solo agrega índices únicos y procedimientos.
   (Si tus columnas de texto son más cortas que las del script, ajusta los `StringLength` de `ViewModels/`.)
2. **Paquetes NuGet** (si no vienen del csproj): `Dapper` y `Microsoft.Data.SqlClient`.
3. **Cadena de conexión:** edita `ConnectionStrings:DefaultConnection` en `appsettings.json`
   (mejor en User Secrets: clic derecho al proyecto → *Manage User Secrets*).
4. Ejecuta (F5). Al arrancar, la app crea al administrador inicial y 3 eventos de ejemplo.

| Cuenta | Correo | Contraseña |
|---|---|---|
| Administrador | administrador@universidad.mx | Admin#2026 (cámbiala en `AdminInicial` de appsettings) |
| Alumno | se crea desde *Crear cuenta* | la que elijas (mínimo 8 caracteres) |

## Cómo cubre el reto
| Requisito del reto | Dónde está |
|---|---|
| Login (correo + contraseña, opción de crear cuenta) | `Account/Login` |
| Registro (nombre, correo, contraseña, confirmación, datos adicionales) | `Account/Register` → `Usuario_Registrar` |
| Menú principal (eventos, publicar/consultar proyectos, mis registros, cerrar sesión) | `_Layout` + tarjetas en `Home/Index` |
| Consulta de eventos (nombre, descripción, fecha/hora, lugar, organizador) desde SQL Server | `Eventos/Index`, `Eventos/Detalle` |
| Publicación de proyectos (nombre, descripción, responsable, carrera, fecha) | `Proyectos/Crear` |
| Consulta de proyectos publicados | `Proyectos/Index`, `Proyectos/Detalle` |
| Registrar interés en eventos + consultar mis registros | `Eventos/Detalle` → `RegistroEvento_Registrar`; `Eventos/MisRegistros` |

## Cómo aplica la documentación (PSD2)
- **MVC + capas:** Controlador → Servicio → Repositorio → SQL Server (`Controllers/`, `Services/`, `Data/`).
- **Toda consulta/escritura en procedimientos almacenados**; los repositorios no tienen SQL suelto.
- **Reglas dentro de la base** con `THROW` y códigos (50001, 50011, 50040–50043…), traducidos a
  `ReglaNegocioException` con mensajes en español; nunca se muestra un error SQL crudo.
- **Seguridad:** cookie firmada de 8 h con renovación deslizante, roles, `PasswordHasher` con re-hash
  transparente, antiforgery global en todo POST, el `UsuarioId` siempre sale de los claims, rol Alumno
  forzado al registrarse.
- **Post-Redirect-Get con TempData** y vistas parciales reutilizables (`_EventoCard`, `_ProyectoCard`).
- **Historial conservado:** cancelar un registro no lo borra; volver a registrarse lo reactiva.
- **Validación en tres niveles:** navegador (Data Annotations), servicio y base de datos.

## Roles
- **Alumno** (tabla `Usuario`): registra interés, publica/edita/retira sus proyectos.
- **Administrador** (tabla `Administrador`): publica, edita y retira eventos; ve el reporte de registros;
  puede retirar cualquier proyecto.

## Fuera de alcance (el diagrama de BD actual no lo soporta)
Calendario con arrastre y bloqueo de traslapes (el evento no tiene duración), imágenes de eventos/proyectos,
códigos de asistencia, rol Organizador separado y reporte de embudo interés → inscripción → asistencia.
Requieren agregar columnas/tablas al esquema.
