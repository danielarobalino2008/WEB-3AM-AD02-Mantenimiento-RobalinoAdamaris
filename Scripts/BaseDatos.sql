/* AutoService XYZ — AD02 CRUD de mantenimientos
   Ejecutar este archivo en SQL Server Management Studio (SSMS).
   Crea una base de datos de desarrollo y catálogos de demostración.
*/
USE master;
GO
IF DB_ID(N'AutoServiceXYZ') IS NULL
BEGIN
    CREATE DATABASE AutoServiceXYZ;
END;
GO
USE AutoServiceXYZ;
GO

IF OBJECT_ID(N'dbo.Vehiculos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehiculos
    (
        Id       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Vehiculos PRIMARY KEY,
        Placa    NVARCHAR(10) NOT NULL,
        Marca    NVARCHAR(40) NOT NULL,
        Modelo   NVARCHAR(60) NOT NULL,
        Anio     INT NOT NULL,
        Activo   BIT NOT NULL CONSTRAINT DF_Vehiculos_Activo DEFAULT (1),
        CONSTRAINT UQ_Vehiculos_Placa UNIQUE (Placa),
        CONSTRAINT CK_Vehiculos_Anio CHECK (Anio BETWEEN 1950 AND 2100)
    );
END;
GO

IF OBJECT_ID(N'dbo.TiposMantenimiento', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TiposMantenimiento
    (
        Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TiposMantenimiento PRIMARY KEY,
        Nombre      NVARCHAR(80) NOT NULL,
        Descripcion NVARCHAR(250) NULL,
        Activo      BIT NOT NULL CONSTRAINT DF_TiposMantenimiento_Activo DEFAULT (1),
        CONSTRAINT UQ_TiposMantenimiento_Nombre UNIQUE (Nombre)
    );
END;
GO

IF OBJECT_ID(N'dbo.Mantenimientos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Mantenimientos
    (
        Id                  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Mantenimientos PRIMARY KEY,
        VehiculoId          INT NOT NULL,
        TipoMantenimientoId INT NOT NULL,
        Fecha               DATE NOT NULL,
        Hora                TIME(0) NOT NULL,
        Kilometraje         INT NOT NULL,
        Estado              NVARCHAR(30) NOT NULL CONSTRAINT DF_Mantenimientos_Estado DEFAULT (N'Pendiente'),
        Observaciones       NVARCHAR(500) NOT NULL,
        FechaRegistro       DATETIME2(0) NOT NULL CONSTRAINT DF_Mantenimientos_FechaRegistro DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_Mantenimientos_Vehiculos FOREIGN KEY (VehiculoId) REFERENCES dbo.Vehiculos(Id),
        CONSTRAINT FK_Mantenimientos_TiposMantenimiento FOREIGN KEY (TipoMantenimientoId) REFERENCES dbo.TiposMantenimiento(Id),
        CONSTRAINT CK_Mantenimientos_Kilometraje CHECK (Kilometraje >= 0),
        CONSTRAINT CK_Mantenimientos_Estado CHECK (Estado IN (N'Pendiente', N'En revisión', N'En proceso', N'Cancelado', N'Finalizado'))
    );
    CREATE INDEX IX_Mantenimientos_Fecha ON dbo.Mantenimientos(Fecha DESC, Hora DESC);
    CREATE INDEX IX_Mantenimientos_Vehiculo ON dbo.Mantenimientos(VehiculoId);
END;
GO

/* Datos de demostración: al menos cinco vehículos. */
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'PBA-1234') INSERT dbo.Vehiculos (Placa, Marca, Modelo, Anio) VALUES (N'PBA-1234', N'Toyota', N'Corolla', 2020);
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'PBC-2345') INSERT dbo.Vehiculos (Placa, Marca, Modelo, Anio) VALUES (N'PBC-2345', N'Chevrolet', N'Sail', 2019);
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'PBD-3456') INSERT dbo.Vehiculos (Placa, Marca, Modelo, Anio) VALUES (N'PBD-3456', N'Kia', N'Rio', 2021);
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'PBE-4567') INSERT dbo.Vehiculos (Placa, Marca, Modelo, Anio) VALUES (N'PBE-4567', N'Hyundai', N'Accent', 2018);
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'PBF-5678') INSERT dbo.Vehiculos (Placa, Marca, Modelo, Anio) VALUES (N'PBF-5678', N'Nissan', N'Sentra', 2022);
GO

/* Catálogo de demostración: al menos cinco tipos de mantenimiento. */
IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Cambio de aceite') INSERT dbo.TiposMantenimiento (Nombre, Descripcion) VALUES (N'Cambio de aceite', N'Reemplazo de aceite y revisión de filtro.');
IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Revisión de frenos') INSERT dbo.TiposMantenimiento (Nombre, Descripcion) VALUES (N'Revisión de frenos', N'Inspección de pastillas, discos y sistema de frenado.');
IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Diagnóstico automotriz') INSERT dbo.TiposMantenimiento (Nombre, Descripcion) VALUES (N'Diagnóstico automotriz', N'Revisión de síntomas y señales del vehículo.');
IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Mantenimiento general') INSERT dbo.TiposMantenimiento (Nombre, Descripcion) VALUES (N'Mantenimiento general', N'Inspección preventiva general del vehículo.');
IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Alineación y balanceo') INSERT dbo.TiposMantenimiento (Nombre, Descripcion) VALUES (N'Alineación y balanceo', N'Ajuste de alineación y balanceo de ruedas.');
GO

