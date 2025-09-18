-- Crear tabla Usuario
CREATE TABLE Usuario (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    Activo BIT DEFAULT 1
);

-- Insertar datos de prueba
INSERT INTO Usuario (Nombre, Apellido, Email, FechaNacimiento, Activo) VALUES
('Juan', 'Pérez', 'juan.perez@email.com', '1990-05-15', 1),
('María', 'González', 'maria.gonzalez@email.com', '1985-08-22', 1),
('Carlos', 'Rodríguez', 'carlos.rodriguez@email.com', '1992-03-10', 1),
('Ana', 'López', 'ana.lopez@email.com', '1988-11-30', 0),
('Pedro', 'Martín', 'pedro.martin@email.com', '1995-07-18', 1);