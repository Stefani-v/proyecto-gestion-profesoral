-- Tabla sin FK 1: TipoDocumento
CREATE TABLE TipoDocumento (
    id INT IDENTITY(1,1) PRIMARY KEY,
    codigo VARCHAR(10) NOT NULL UNIQUE,
    nombre VARCHAR(100) NOT NULL,
    activo BIT NOT NULL DEFAULT 1
);

-- Semillas iniciales
INSERT INTO TipoDocumento (codigo, nombre, activo) VALUES 
('CC', 'Cédula de Ciudadanía', 1),
('CE', 'Cédula de Extranjería', 1),
('PAS', 'Pasaporte', 1);

-- Tabla sin FK 2: NivelAcademico
CREATE TABLE NivelAcademico (
    id INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    activo BIT NOT NULL DEFAULT 1
);

-- Semillas iniciales
INSERT INTO NivelAcademico (nombre, activo) VALUES 
('Pregrado', 1),
('Especialización', 1),
('Maestría', 1),
('Doctorado', 1);
