# Practica 1 Programacion Web Avanzada - GRUPO G
## Integrantes
* Sebastian Rojas Vargas

## Enlace repositorio
https://github.com/sebastianGrojasV/Practica1PrograWebAvanzada

## Especificaciones
**Solution Name**: PrograWebAvanzada1

Proyectos/capas:
- **Practica1PrograWebAvanzada.Web**
  - Controllers, Views, ViewModels (ASP.NET MVC)
- **Practica1PrograWebAvanzada.BLL**
  - Lógica de negocio, validaciones, servicios
- **Practica1PrograWebAvanzada.DAL**
  - Acceso a datos simulado (repositorio en memoria)
- **Practica1PrograWebAvanzada.Entities**
  - Entidades (Cliente, Telefono)

Flujo de dependencias:
- Web → BLL, DAL, Entities
- BLL → DAL, Entities
- DAL → Entities
- Entities → (sin dependencias)

## Tecnologías utilizadas
- .NET (ASP.NET Core MVC)
- Razor Views
- Inyección de dependencias (DI)
- Patrón Repository (en memoria)
