USE Master;
GO

IF EXISTS (SELECT * FROM sys.databases WHERE name = 'TalleresDB')
BEGIN
    ALTER DATABASE TalleresDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE TalleresDB;
END
GO

CREATE DATABASE TalleresDB;
GO

USE TalleresDB;
GO

CREATE TABLE dbo.Concesionario (
    IdConcesionario INT IDENTITY(1,1) CONSTRAINT PK_Concesionario PRIMARY KEY,
    Nombre VARCHAR(120) NOT NULL,
    RUC CHAR(11) NOT NULL,
    Direccion VARCHAR(200) NULL,
    Eliminado BIT NOT NULL DEFAULT 0
);
GO

CREATE TABLE dbo.Proveedor (
    IdProveedor INT IDENTITY(1,1) CONSTRAINT PK_Proveedor PRIMARY KEY,
    RUC CHAR(11) NOT NULL,
    RazonSocial VARCHAR(150) NOT NULL,
    Especialidad VARCHAR(100) NULL,
    Eliminado BIT NOT NULL DEFAULT 0
);
GO

CREATE TABLE dbo.Taller (
    IdTaller INT IDENTITY(1,1) CONSTRAINT PK_Taller PRIMARY KEY (IdTaller),
    Nombre VARCHAR(120) NOT NULL,
    Direccion VARCHAR(200) NOT NULL,
    Estado VARCHAR(30) NOT NULL,
    FechaApertura DATE NOT NULL,
    FechaCierre DATE NULL,
    IdConcesionario INT NOT NULL,
    IdProveedor INT NOT NULL,
    Eliminado BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Taller_Concesionario FOREIGN KEY (IdConcesionario) REFERENCES dbo.Concesionario(IdConcesionario),
    CONSTRAINT FK_Taller_Proveedor FOREIGN KEY (IdProveedor) REFERENCES dbo.Proveedor(IdProveedor)
);
GO

INSERT INTO dbo.Concesionario (Nombre, RUC, Direccion, Eliminado) VALUES
('Toyota Perú', '20100011122', 'Av. Javier Prado 123', 0),
('Hyundai Motor', '20200022233', 'Calle Las Begonias 456', 0),
('Kia Motors', '20300033344', 'Av. Arequipa 789', 0),
('Nissan Perú', '20400044455', 'Jr. Puno 101', 0),
('Chevrolet Perú', '20500055566', 'Av. Brasil 202', 0);
GO

INSERT INTO dbo.Proveedor (RUC, RazonSocial, Especialidad, Eliminado) VALUES
('10456789123', 'Repuestos Originales SAC', 'Motor y Transmisión', 0),
('10789456123', 'AutoPartes Global', 'Frenos y Suspensión', 0),
('10874125896', 'Lubricantes del Norte', 'Aceites y Fluidos', 0),
('10963258741', 'Neumáticos Rápidos', 'Llantas y Aros', 0),
('10123456789', 'Eléctricos Automotrices', 'Sistema Eléctrico', 0);
GO
