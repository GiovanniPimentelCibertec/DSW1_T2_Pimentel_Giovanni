IF DB_ID('BDVEHICULOS2026') IS NULL
    CREATE DATABASE BDVEHICULOS2026;
GO

USE BDVEHICULOS2026;
GO

IF OBJECT_ID('dbo.Vehiculos', 'U') IS NULL
BEGIN
    CREATE TABLE Vehiculos
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Placa VARCHAR(10) NOT NULL,
        Marca VARCHAR(60) NOT NULL,
        Modelo VARCHAR(60) NOT NULL,
        Anio INT NOT NULL,
        Precio DECIMAL(10,2) NOT NULL,
        Estado VARCHAR(20) NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos)
BEGIN
    INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Precio, Estado) VALUES
    ('ABC-123', 'Toyota', 'Corolla', 2022, 18500.00, 'Disponible'),
    ('BCD-234', 'Toyota', 'Hilux', 2023, 35900.00, 'Disponible'),
    ('CDE-345', 'Hyundai', 'Tucson', 2021, 24900.00, 'Reservado'),
    ('DEF-456', 'Kia', 'Rio', 2020, 13500.00, 'Mantenimiento'),
    ('EFG-567', 'Nissan', 'Sentra', 2024, 21000.00, 'Disponible'),
    ('FGH-678', 'Hyundai', 'Accent', 2023, 15900.00, 'Disponible'),
    ('GHI-789', 'Kia', 'Sportage', 2024, 28700.00, 'Disponible'),
    ('HIJ-890', 'Nissan', 'Frontier', 2022, 33400.00, 'Mantenimiento');
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ListarVehiculos
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    ORDER BY Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_RegistrarVehiculo
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = @Placa)
    BEGIN
        SELECT -1 AS NuevoId;
        RETURN;
    END
    INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Precio, Estado)
    VALUES (@Placa, @Marca, @Modelo, @Anio, @Precio, @Estado);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NuevoId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ActualizarVehiculo
    @Id INT,
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = @Placa AND Id <> @Id)
    BEGIN
        SELECT -1 AS FilasAfectadas;
        RETURN;
    END
    UPDATE dbo.Vehiculos
    SET Placa = @Placa,
        Marca = @Marca,
        Modelo = @Modelo,
        Anio = @Anio,
        Precio = @Precio,
        Estado = @Estado
    WHERE Id = @Id;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_EliminarVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Vehiculos WHERE Id = @Id;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BuscarVehiculos
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    WHERE Marca LIKE '%' + @Marca + '%'
      AND Modelo LIKE '%' + @Modelo + '%'
    ORDER BY Marca, Modelo;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ObtenerVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ReservarVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Vehiculos
    SET Estado = 'Reservado'
    WHERE Id = @Id AND Estado = 'Disponible';
    SELECT @@ROWCOUNT AS FilasAfectadas;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_FinalizarReservaVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Vehiculos
    SET Estado = 'Disponible'
    WHERE Id = @Id AND Estado = 'Reservado';
    SELECT @@ROWCOUNT AS FilasAfectadas;
END
GO
