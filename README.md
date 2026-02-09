# Practica1PrograWebAvanzada

Práctica de ASP.NET Core MVC con arquitectura por capas y persistencia en memoria (sin SQL Server ni EF Core).

## Integrantes
- Sebastian Rojas Vargas
- Wendy Miranda Varela
- Brandon Quiros Madrigal
- Bryan Bogantes Montero

## Link Proyecto

https://github.com/sebastianGrojasV/Practica1PrograWebAvanzada

## Estructura de la solución

La solución se llama exactamente **Practica1PrograWebAvanzada** y está compuesta por:

- **Practica1PrograWebAvanzada.Web**
  - Controladores MVC, Razor Views y ViewModels.
- **Practica1PrograWebAvanzada.BLL**
  - Reglas de negocio y validaciones.
- **Practica1PrograWebAvanzada.DAL**
  - Repositorio en memoria (Singleton).
- **Practica1PrograWebAvanzada.Entities**
  - Entidades `Cliente` y `Telefono`.

## Dependencias por capa

- Web → BLL, Entities
- BLL → DAL, Entities
- DAL → Entities
- Entities → (sin dependencias)

## Persistencia en memoria

El repositorio de clientes usa una colección estática protegida con `lock`, asigna IDs incrementalmente y clona entidades para evitar efectos colaterales por referencia.

## Inyección de dependencias

En `Program.cs`:

- `AddSingleton<IClienteRepository, ClienteRepository>();`
- `AddScoped<IClienteService, ClienteService>();`

Ruta por defecto:

- `{controller=Clientes}/{action=Index}/{id?}`

## Funcionalidad CRUD

El módulo `Clientes` incluye:

- Listado (`Index`)
- Detalle (`Details`)
- Crear (`Create` GET/POST)
- Editar (`Edit` GET/POST)
- Eliminar (`Delete` GET/POST)

En **Create/Edit** se puede manejar una lista dinámica de teléfonos con model binding por índices:

- `Telefonos[i].Id`
- `Telefonos[i].Numero`

## Tecnologías

- ASP.NET Core MVC
- Razor Views
- Bootstrap 5
- jQuery Validation + unobtrusive validation
