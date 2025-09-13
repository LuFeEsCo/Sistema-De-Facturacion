CREATE DATABASE SistemaFacturacion;

USE SistemaFacturacion;


CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Usuario NVARCHAR(50) NOT NULL UNIQUE,  
    Password NVARCHAR(255) NOT NULL,       
    Rol NVARCHAR(20) NOT NULL              
);

INSERT INTO Usuarios (Usuario, Password, Rol)
VALUES ('admin', '1234', 'Administrador'),
       ('cajero1', '1234', 'Cajero');


 CREATE TABLE Clientes (
  Id INT IDENTITY(1,1) PRIMARY KEY,
  Nombre NVARCHAR(100) NOT NULL,
  Documento NVARCHAR(20) NOT NULL UNIQUE,
  Telefono NVARCHAR(15)
);

INSERT INTO Clientes (Nombre, Documento, Telefono)
VALUES ('Juan Pérez', '100200300', '3004567890'),
       ('Laura Gómez', '200300400', '3129876543');


CREATE TABLE Productos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL CHECK (Precio >= 0),
    Stock INT NOT NULL CHECK (Stock >= 0)
);


INSERT INTO Productos (Nombre, Precio, Stock)
VALUES ('Mouse Inalámbrico', 45000, 10),
       ('Teclado Mecánico', 150000, 5),
       ('Monitor 24"', 850000, 3);


	   INSERT INTO Clientes (Nombre, Documento, Telefono)
VALUES ('Luisa Escobar', '123456789', '3001234567');


