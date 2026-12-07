# DSW1_T2_Pimentel_Giovanni

Proyecto del curso Desarrollo de Servicios Web I (Cibertec).

Es una aplicación web para llevar el control de los vehículos de una empresa.

## Lo que usé

- ASP.NET Core MVC con .NET 8
- SQL Server
- ADO.NET con procedimientos almacenados

## Cómo correrlo

1. Ejecutar el archivo `BDVEHICULOS2026.sql` en SQL Server. Crea la base de datos, la tabla, unos datos de prueba y los procedimientos.
2. Revisar la cadena de conexión en `appsettings.json`. Está puesta para `localhost\SQLEXPRESS` con autenticación de Windows.
3. Abrir el proyecto en Visual Studio y ejecutarlo.

## Qué tiene

- Listado de vehículos
- Registrar, editar y eliminar
- Valida que no falten datos, que el año y el precio sean correctos y que el estado sea Disponible, Reservado o Mantenimiento
- No deja repetir la placa
- Buscar por marca y modelo
- Ver el detalle de un vehículo
- Reservar un vehículo si está Disponible
- Finalizar la reserva cuando lo devuelven

## Pendiente

- Paginación del listado

## Autor

Giovanni Pimentel Lugo
