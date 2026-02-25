Create database db_Api_Asignacion_3

Use db_Api_Asignacion_3

CREATE TABLE Usuario (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Correo NVARCHAR(100) NOT NULL UNIQUE,
    Clave NVARCHAR(255) NOT NULL,
    Estatus BIT
);

CREATE TABLE Paises (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Gentilicio NVARCHAR(50),
    Capital NVARCHAR(50),
    Estatus BIT
);
