-- Crear la base de datos
CREATE DATABASE MARKET;
GO

-- Usar la base de datos MARKET
USE MARKET;
GO

-- Crear la tabla Categoria
CREATE TABLE Categoria (
    IdCategoria INT PRIMARY KEY IDENTITY(1,1),
    NombreCategoria NVARCHAR(100) NOT NULL
);
GO

-- Crear la tabla Proveedor
CREATE TABLE Proveedor (
    IdProveedor INT PRIMARY KEY IDENTITY(1,1),
    NombreProveedor NVARCHAR(100) NOT NULL,
    Direccion NVARCHAR(255),
    Ciudad NVARCHAR(100),
    Pais NVARCHAR(100),
    Telefono NVARCHAR(20)
);
GO

-- Crear la tabla Producto
CREATE TABLE Producto (
    IdProducto INT PRIMARY KEY IDENTITY(1,1),
    NombreProducto NVARCHAR(100) NOT NULL,
    IdProveedor INT,
    IdCategoria INT,
    CantidadPorUnidad NVARCHAR(50),
    PrecioUnidad DECIMAL(10, 2),
    UnidadesEnExistencia INT,
    FechaVenc DATE,
    CONSTRAINT FK_Producto_Proveedor FOREIGN KEY (IdProveedor) REFERENCES Proveedor(IdProveedor),
    CONSTRAINT FK_Producto_Categoria FOREIGN KEY (IdCategoria) REFERENCES Categoria(IdCategoria)
);
GO
