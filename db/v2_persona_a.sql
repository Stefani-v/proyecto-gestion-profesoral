-- ============================================================
-- Versión 2: Tablas de la Persona A (Docente, Intereses y Departamento)
-- ============================================================

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='docente' and xtype='U')
CREATE TABLE docente (
    id INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(150) NOT NULL,
    cedula VARCHAR(50) NOT NULL UNIQUE,
    email VARCHAR(150) NOT NULL UNIQUE,
    activo BIT NOT NULL DEFAULT 1
);

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='intereses_futuros' and xtype='U')
CREATE TABLE intereses_futuros (
    id INT IDENTITY(1,1) PRIMARY KEY,
    docente_id INT NOT NULL,
    descripcion VARCHAR(MAX) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Intereses_Docente FOREIGN KEY (docente_id) REFERENCES docente(id)
);

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='docente_departamento' and xtype='U')
CREATE TABLE docente_departamento (
    id INT IDENTITY(1,1) PRIMARY KEY,
    docente_id INT NOT NULL,
    departamento_id INT NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_DocDepto_Docente FOREIGN KEY (docente_id) REFERENCES docente(id)
);
