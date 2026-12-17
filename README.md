# Hospedaje Pareja Guanacaste

Aplicación web de administración para un hospedaje en Guanacaste, Costa Rica, desarrollada con ASP.NET Core MVC y C#.

## Módulos
- **Clientes:** registro, listado, búsqueda por identificación, edición y eliminación.
- **Habitaciones:** gestión de tipo, tarifa por noche, TV satelital y pendientes de mantenimiento.
- **Reservaciones:** registro con selección de cliente y habitación, cantidad de personas y estado de la reservación.
- **Empleados:** CRUD con categorías y selección dependiente de provincia, cantón y distrito.

## Reglas de negocio
- No se permiten identificaciones, números de habitación ni códigos de reservación duplicados.
- Una habitación no se puede reservar si ya tiene una reservación activa en ese rango de fechas.
- No se puede eliminar un cliente o una habitación con reservaciones registradas.
- Las reservaciones se pueden buscar por código o por identificación del cliente.

## Tecnologías
C#, ASP.NET Core MVC, HTML, CSS y JavaScript. Los datos se guardan en memoria.

## Cómo ejecutarlo
1. Clona el repositorio.
2. Abre `HospedajeParejaGuanacaste.slnx` en Visual Studio.
3. Presiona F5 para ejecutar.

## Próximos pasos
- Guardar los datos en SQL Server con Entity Framework Core.
- Agregar inicio de sesión y roles de usuario.
- Calcular el costo total de cada reservación según las noches y la tarifa.
