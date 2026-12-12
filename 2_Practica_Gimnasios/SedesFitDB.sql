USE Master;
GO

IF EXISTS (SELECT * FROM sys.databases WHERE name = 'SedesFitDB')
BEGIN
    ALTER DATABASE SedesFitDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SedesFitDB;
END
GO

CREATE DATABASE SedesFitDB;
GO

USE SedesFitDB;
GO

CREATE TABLE dbo.Franquicia (
    IdFranquicia INT IDENTITY(1,1) CONSTRAINT PK_Franquicia PRIMARY KEY,
    Nombre VARCHAR(120) NOT NULL,
    RUC CHAR(11) NOT NULL,
    PaisOrigen VARCHAR(60) NULL,
    Eliminado BIT NOT NULL DEFAULT 0
);
GO

CREATE TABLE dbo.Distribuidor (
    IdDistribuidor INT IDENTITY(1,1) CONSTRAINT PK_Distribuidor PRIMARY KEY,
    RUC CHAR(11) NOT NULL,
    RazonSocial VARCHAR(150) NOT NULL,
    Rubro VARCHAR(100) NULL,
    Eliminado BIT NOT NULL DEFAULT 0
);
GO

CREATE TABLE dbo.Sede (
    IdSede INT IDENTITY(1,1) CONSTRAINT PK_Sede PRIMARY KEY (IdSede),
    Nombre VARCHAR(120) NOT NULL,
    Direccion VARCHAR(200) NOT NULL,
    Estado VARCHAR(30) NOT NULL,
    FechaInauguracion DATE NOT NULL,
    FechaClausura DATE NULL,
    IdFranquicia INT NOT NULL,
    IdDistribuidor INT NOT NULL,
    Eliminado BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Sede_Franquicia FOREIGN KEY (IdFranquicia) REFERENCES dbo.Franquicia(IdFranquicia),
    CONSTRAINT FK_Sede_Distribuidor FOREIGN KEY (IdDistribuidor) REFERENCES dbo.Distribuidor(IdDistribuidor)
);
GO

INSERT INTO dbo.Franquicia (Nombre, RUC, PaisOrigen, Eliminado) VALUES
('Smart Fit', '20111122233', 'Brasil', 0),
('Bodytech', '20222233344', 'Colombia', 0),
('Sport Life', '20333344455', 'Chile', 0),
('Gold Gym', '20444455566', 'Estados Unidos', 0),
('Mega Fitness', '20555566677', 'Perú', 1);
GO

INSERT INTO dbo.Distribuidor (RUC, RazonSocial, Rubro, Eliminado) VALUES
('10111222333', 'Equipos Fitness Perú SAC', 'Máquinas de cardio', 0),
('10222333444', 'Pesas y Discos SRL', 'Pesas libres', 0),
('10333444555', 'Suplementos Andinos', 'Nutrición deportiva', 0),
('10444555666', 'Pisos Deportivos EIRL', 'Pisos y colchonetas', 0),
('10555666777', 'Audio Gym Total', 'Sonido e iluminación', 1);
GO
