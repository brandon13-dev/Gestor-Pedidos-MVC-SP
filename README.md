# Gestor de Pedidos - MVC

Sistema de gestión de pedidos desarrollado con **ASP.NET MVC 5** y **Entity Framework 6** y **Stored Procedures** en SQL Server.

---

## Tecnologías

- **Framework:** ASP.NET MVC 5 (.NET Framework 4.8.1)
- **ORM:** Entity Framework 6 (Database First)
- **Base de datos:** SQL Server
- **Stored Procedures:** CRUD completo de Clientes y Pedidos
- **Frontend:** Bootstrap 5, HTML, CSS, JavaScript
- **Lenguaje:** C#

---

## Funcionalidades

- $\checkmark$ CRUD completo de Clientes (con Stored Procedures).
- $\checkmark$ CRUD completo de Pedidos (con Stored Procedures).
- $\checkmark$ Búsqueda de clientes por nombre o ciudad (con Stored Procedures).
- $\checkmark$ Validaciones en capa de negocio.
- $\checkmark$ Reportes de pedidos por rango de fechas (con Stored Procedures).
- $\checkmark$ Interfaz moderna con Bootstrap 5.
- $\checkmark$ Manejo de errores y validaciones.

---

## Instalación

### Requisitos previos

- Visual Studio 2019 o superior.
- SQL Server.
- .NET Framework 4.8.1

### Configuración de la Base de Datos

Antes de iniciar la aplicación, debes crear la base de datos ejecutando el script proporcionado:

1. Abre **SQL Server Management Studio (SSMS)**.
2. Conéctate a tu servidor local de SQL Server.
3. Ve a **File > Open > File...** (o presiona `Ctrl + O`) y selecciona el archivo `GestorPedidos.sql`.
4. Asegúrate de que no haya ningún texto seleccionado.
5. Haz clic en el botón **Execute** en la barra de herramientas (o presiona **F5**).

**El script creará:**

- $\checkmark$ Base de datos `GestionPedidos`.
- $\checkmark$ Tablas `Clientes` y `Pedidos`.
- $\checkmark$ 10 Stored Procedures para CRUD y búsquedas.

### Pasos para ejecutar el proyecto

**1. Clonar el repositorio**

`git clone https://github.com/brandon13-dev/Gestor-Pedidos-MVC-SP.git`

**2. Abrir el proyecto**

Abre el archivo `GestorPedidos.slnx` en Visual Studio.

**3. Configura las credenciales**

El proyecto utiliza Entity Framework con conexion a SQL Server.

**IMPORTANTE:** El archivo `Web.config` contiene credenciales reales y NO está subido al repositorio por seguridad.

Para configurar el entorno:

# Copia la plantilla de configuración

`cp Gestor-Pedidos-SP/Web.config.template Gestor-Pedidos-SP/Web.config`

Luego edita `Gestor-Pedidos-SP/Web.config` y reemplaza los placeholders con tus credenciales dentro de la etiqueta `<connectionStrings>` (data source, initial catalog, user id, password).

**4. Restaurar paquetes NuGet**

Visual Studio restaurará automáticamente los paquetes necesarios. Si no, ejecuta:

`Update-Package -reinstall`

**5. Ejecuta el proyecto**

- Presiona `F5` para ejecutar en modo depuración.
- El proyecto se abrirá en tu navegador predeterminado.

---

## Estructura del proyecto

```text
GestorPedidos/
├── Web/
│   └── Gestor-Pedidos-SP/                 # Capa de presentación (MVC)
│       ├── Controllers/                   # Controladores
│       │   ├── PedidosController.cs       # Controlador de Pedidos
│       │   └── ClientesController.cs      # Controlador de Clientes
│       ├── Views/                         # Vistas Razor
│       │   ├── Pedidos/                   # Vistas de Pedidos
│       │   └── Clientes/                  # Vistas de Clientes
│       ├── Content/                       # Archivos CSS (Bootstrap)
│       ├── Scripts/                       # Archivos JavaScript
│       ├── Web.config                     # Configuración local (NO subido a GitHub)
│       └── Web.config.template            # Plantilla de configuración (SÍ subida)
├── Business/
│   └── Business/                          # Capa de negocio (Lógica de validación)
│       ├── BusinessPedidos.cs             # Reglas de negocio para pedidos
│       └── BusinessClientes.cs            # Reglas de negocio para clientes
├── Data/
│   └── Data/                              # Capa de datos (Acceso a BD)
│       ├── DataPedidos.cs                 # Operaciones CRUD de pedidos
│       └── DataClientes.cs                # Operaciones CRUD de clientes
├── Entity/
│   └── Entity/                            # Modelo de datos (Entity Framework)
│       ├── Models/
│       │   └── ModelPedidos.edmx          # Modelo EDMX
│       └── App.config                     # Configuración local (NO subido)
├── packages/                              # Paquetes NuGet
└── README.md                              # Documentación del proyecto
```

---

## 📊 Stored Procedures disponibles

### Clientes

| SP                     | Parámetros                              | Retorna                |
| ---------------------- | --------------------------------------- | ---------------------- |
| obtener_clientes       | -                                       | Todos los clientes     |
| obtener_cliente_por_id | @clientesId                             | Cliente específico     |
| agregar_cliente        | @nombre, @ciudad, @estatus              | ID del nuevo cliente   |
| editar_cliente         | @clientesId, @nombre, @ciudad, @estatus | Filas afectadas        |
| buscar_cliente         | @busqueda                               | Clientes que coinciden |

### Pedidos

| SP                    | Parámetros                                           | Retorna                        |
| --------------------- | ---------------------------------------------------- | ------------------------------ |
| obtener_pedidos       | -                                                    | Todos los pedidos con clientes |
| obtener_pedido_por_id | @PedidoId                                            | Pedido específico              |
| agregar_pedido        | @fecha, @total, @descripcion, @clientesId            | ID del nuevo pedido            |
| editar_pedido         | @PedidoId, @fecha, @total, @descripcion, @clientesId | Filas afectadas                |
| eliminar_pedido       | @PedidoID                                            | Filas afectadas                |
| buscar_pedido         | @busqueda                                            | Pedidos que coinciden          |
| generar_reporte       | @fechaInicial, @fechaFinal                           | Pedidos en rango de fechas     |

---

## Capturas de pantalla

### Pantalla de Pedidos Vacía

![Lista Pedidos Vacía](Gestor-Pedidos-SP/Content/images/Pedidos-Vacia.png)

### Pantalla de Crear Pedido

![Crear Pedido](Gestor-Pedidos-SP/Content/images/Crear-Pedido.png)

### Pantalla de Crear Pedido con error

![Validaciones Crear Pedido](Gestor-Pedidos-SP/Content/images/Crear-Pedido-Validaciones.png)

### Pantalla de Pedido creado correctamente

![Pedido Creado Correctamente](Gestor-Pedidos-SP/Content/images/Crear-Pedido-Correcto.png)

### Pantalla de Lista de Pedidos

![Lista de Pedidos](Gestor-Pedidos-SP/Content/images/Pedidos-Lista.png)

### Pantalla de reporte de Pedidos

![Reporte de Pedidos](Gestor-Pedidos-SP/Content/images/Reporte-Pedidos.png)

### Pantalla de reporte de Pedidos vacía

![Reporte de Pedidos vacía](Gestor-Pedidos-SP/Content/images/Reporte-Vacio.png)

### Pantalla de lista de Clientes

![Lista de Clientes](Gestor-Pedidos-SP/Content/images/Clientes-Lista.png)

### Pantalla de Crear Cliente

![Crear Cliente](Gestor-Pedidos-SP/Content/images/Clientes-Crear.png)

### Pantalla de Editar Cliente

![Editar Cliente](Gestor-Pedidos-SP/Content/images/Clientes-Editar.png)

## Notas adicionales

### Próximas mejoras

- [ ] Generación de reportes en PDF.
- [ ] Exportación a Excel.
- [ ] Autenticación de usuarios.
- [ ] Roles y permisos.
- [ ] Dashboard con estadísticas.
