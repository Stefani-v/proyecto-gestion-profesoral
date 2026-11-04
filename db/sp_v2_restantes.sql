GO

-- ============================================================
-- PROCEDIMIENTOS ALMACENADOS v2 - BLOQUES RESTANTES
-- 7 tablas x 5 verbos = 35 procedimientos.
-- Todas las fechas salen como texto YYYY-MM-DD para que Dapper las mapee
-- directo a las propiedades string de los modelos.
-- ============================================================

-- ============================================================
-- DOCENTE
-- ============================================================
CREATE OR ALTER PROCEDURE sp_listar_docente
    @limite INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;

    SELECT COUNT(*) AS total FROM docente WHERE activo = 1;

    SELECT TOP (@limite)
        cedula, nombres, apellidos, genero, cargo,
        CONVERT(VARCHAR(10), fecha_nacimiento, 23) AS fechaNacimiento,
        correo, telefono, url_cvlac AS urlCvlac,
        CONVERT(VARCHAR(10), fecha_actualizacion, 23) AS fechaActualizacion,
        escalafon, perfil, cat_minciencia AS catMinciencia,
        conv_minciencia AS convMinciencia, nacionalidad,
        linea_investigacion_principal AS lineaInvestigacionPrincipal,
        total_estudios AS totalEstudios, activo
    FROM docente
    WHERE activo = 1
    ORDER BY cedula;
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_docente
    @cedula INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        cedula, nombres, apellidos, genero, cargo,
        CONVERT(VARCHAR(10), fecha_nacimiento, 23) AS fechaNacimiento,
        correo, telefono, url_cvlac AS urlCvlac,
        CONVERT(VARCHAR(10), fecha_actualizacion, 23) AS fechaActualizacion,
        escalafon, perfil, cat_minciencia AS catMinciencia,
        conv_minciencia AS convMinciencia, nacionalidad,
        linea_investigacion_principal AS lineaInvestigacionPrincipal,
        total_estudios AS totalEstudios, activo
    FROM docente
    WHERE cedula = @cedula AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_docente
    @cedula INT,
    @nombres VARCHAR(60),
    @apellidos VARCHAR(60),
    @genero VARCHAR(12),
    @cargo VARCHAR(30),
    @fecha_nacimiento DATE,
    @correo VARCHAR(70),
    @telefono VARCHAR(20),
    @url_cvlac VARCHAR(128),
    @fecha_actualizacion DATE,
    @escalafon VARCHAR(45),
    @perfil VARCHAR(MAX),
    @cat_minciencia VARCHAR(45) = NULL,
    @conv_minciencia VARCHAR(45),
    @nacionalidad VARCHAR(45),
    @linea_investigacion_principal INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @linea_investigacion_principal IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM linea_investigacion WHERE id = @linea_investigacion_principal AND activo = 1)
    BEGIN
        ;THROW 50000, 'La línea de investigación no existe o está retirada.', 1;
    END

    INSERT INTO docente (
        cedula, nombres, apellidos, genero, cargo, fecha_nacimiento, correo,
        telefono, url_cvlac, fecha_actualizacion, escalafon, perfil,
        cat_minciencia, conv_minciencia, nacionalidad,
        linea_investigacion_principal, total_estudios, activo
    )
    VALUES (
        @cedula, @nombres, @apellidos, @genero, @cargo, @fecha_nacimiento,
        @correo, @telefono, @url_cvlac, @fecha_actualizacion, @escalafon,
        @perfil, @cat_minciencia, @conv_minciencia, @nacionalidad,
        @linea_investigacion_principal, 0, 1
    );

    EXEC sp_consultar_docente @cedula;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_docente
    @cedula INT,
    @nombres VARCHAR(60),
    @apellidos VARCHAR(60),
    @genero VARCHAR(12),
    @cargo VARCHAR(30),
    @fecha_nacimiento DATE,
    @correo VARCHAR(70),
    @telefono VARCHAR(20),
    @url_cvlac VARCHAR(128),
    @fecha_actualizacion DATE,
    @escalafon VARCHAR(45),
    @perfil VARCHAR(MAX),
    @cat_minciencia VARCHAR(45) = NULL,
    @conv_minciencia VARCHAR(45),
    @nacionalidad VARCHAR(45),
    @linea_investigacion_principal INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @linea_investigacion_principal IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM linea_investigacion WHERE id = @linea_investigacion_principal AND activo = 1)
    BEGIN
        ;THROW 50000, 'La línea de investigación no existe o está retirada.', 1;
    END

    UPDATE docente
    SET nombres = @nombres,
        apellidos = @apellidos,
        genero = @genero,
        cargo = @cargo,
        fecha_nacimiento = @fecha_nacimiento,
        correo = @correo,
        telefono = @telefono,
        url_cvlac = @url_cvlac,
        fecha_actualizacion = @fecha_actualizacion,
        escalafon = @escalafon,
        perfil = @perfil,
        cat_minciencia = @cat_minciencia,
        conv_minciencia = @conv_minciencia,
        nacionalidad = @nacionalidad,
        linea_investigacion_principal = @linea_investigacion_principal
    WHERE cedula = @cedula AND activo = 1;

    EXEC sp_consultar_docente @cedula;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_docente
    @cedula INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM estudios_realizados WHERE docente = @cedula AND activo = 1)
       OR EXISTS (SELECT 1 FROM evaluacion_docente WHERE docente = @cedula AND activo = 1)
       OR EXISTS (SELECT 1 FROM reconocimiento WHERE docente = @cedula AND activo = 1)
       OR EXISTS (SELECT 1 FROM experiecia WHERE docente = @cedula AND activo = 1)
       OR EXISTS (SELECT 1 FROM docente_departamento WHERE docente = @cedula AND activo = 1)
       OR EXISTS (SELECT 1 FROM intereses_futuros WHERE docente = @cedula AND activo = 1)
       OR EXISTS (SELECT 1 FROM red_docente WHERE docente = @cedula AND activo = 1)
    BEGIN
        ;THROW 50000, 'No se puede retirar el docente porque tiene información activa asociada.', 1;
    END

    UPDATE docente SET activo = 0 WHERE cedula = @cedula AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO

-- ============================================================
-- DOCENTE_DEPARTAMENTO (tabla puente con atributos)
-- ============================================================
CREATE OR ALTER PROCEDURE sp_listar_docente_departamento
    @limite INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;

    SELECT COUNT(*) AS total FROM docente_departamento WHERE activo = 1;

    SELECT TOP (@limite)
        docente, programa, dedicacion, modalidad,
        CONVERT(VARCHAR(10), fecha_ingreso, 23) AS fechaIngreso,
        CONVERT(VARCHAR(10), fecha_salida, 23) AS fechaSalida,
        activo
    FROM docente_departamento
    WHERE activo = 1
    ORDER BY docente, programa;
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_docente_departamento
    @docente INT,
    @programa INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        docente, programa, dedicacion, modalidad,
        CONVERT(VARCHAR(10), fecha_ingreso, 23) AS fechaIngreso,
        CONVERT(VARCHAR(10), fecha_salida, 23) AS fechaSalida,
        activo
    FROM docente_departamento
    WHERE docente = @docente AND programa = @programa AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_docente_departamento
    @docente INT,
    @programa INT,
    @dedicacion VARCHAR(15),
    @modalidad VARCHAR(45),
    @fecha_ingreso DATE,
    @fecha_salida DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM docente WHERE cedula = @docente AND activo = 1)
    BEGIN
        ;THROW 50000, 'El docente no existe o está retirado.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM programa WHERE id = @programa AND activo = 1)
    BEGIN
        ;THROW 50000, 'El programa no existe o está retirado.', 1;
    END

    IF EXISTS (SELECT 1 FROM docente_departamento WHERE docente = @docente AND programa = @programa)
    BEGIN
        ;THROW 50000, 'Ya existe la vinculación entre el docente y el programa.', 1;
    END

    INSERT INTO docente_departamento (docente, programa, dedicacion, modalidad, fecha_ingreso, fecha_salida, activo)
    VALUES (@docente, @programa, @dedicacion, @modalidad, @fecha_ingreso, @fecha_salida, 1);

    EXEC sp_consultar_docente_departamento @docente, @programa;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_docente_departamento
    @docente INT,
    @programa INT,
    @dedicacion VARCHAR(15),
    @modalidad VARCHAR(45),
    @fecha_ingreso DATE,
    @fecha_salida DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM docente WHERE cedula = @docente AND activo = 1)
    BEGIN
        ;THROW 50000, 'El docente no existe o está retirado.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM programa WHERE id = @programa AND activo = 1)
    BEGIN
        ;THROW 50000, 'El programa no existe o está retirado.', 1;
    END

    UPDATE docente_departamento
    SET dedicacion = @dedicacion,
        modalidad = @modalidad,
        fecha_ingreso = @fecha_ingreso,
        fecha_salida = @fecha_salida
    WHERE docente = @docente AND programa = @programa AND activo = 1;

    EXEC sp_consultar_docente_departamento @docente, @programa;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_docente_departamento
    @docente INT,
    @programa INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE docente_departamento SET activo = 0
    WHERE docente = @docente AND programa = @programa AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO

-- ============================================================
-- INTERESES_FUTUROS (tabla puente sin atributos)
-- ============================================================
CREATE OR ALTER PROCEDURE sp_listar_intereses_futuros
    @limite INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;

    SELECT COUNT(*) AS total FROM intereses_futuros WHERE activo = 1;

    SELECT TOP (@limite)
        docente, termino_clave AS terminoClave, activo
    FROM intereses_futuros
    WHERE activo = 1
    ORDER BY docente, termino_clave;
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_intereses_futuros
    @docente INT,
    @termino_clave NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT docente, termino_clave AS terminoClave, activo
    FROM intereses_futuros
    WHERE docente = @docente AND termino_clave = @termino_clave AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_intereses_futuros
    @docente INT,
    @termino_clave NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM docente WHERE cedula = @docente AND activo = 1)
    BEGIN
        ;THROW 50000, 'El docente no existe o está retirado.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM termino_clave WHERE termino = @termino_clave AND activo = 1)
    BEGIN
        ;THROW 50000, 'El término clave no existe o está retirado.', 1;
    END

    IF EXISTS (SELECT 1 FROM intereses_futuros WHERE docente = @docente AND termino_clave = @termino_clave)
    BEGIN
        ;THROW 50000, 'Ya existe la asociación entre el docente y el término clave.', 1;
    END

    INSERT INTO intereses_futuros (docente, termino_clave, activo)
    VALUES (@docente, @termino_clave, 1);

    EXEC sp_consultar_intereses_futuros @docente, @termino_clave;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_intereses_futuros
    @docente INT,
    @termino_clave NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    -- La pareja no tiene atributos editables: se devuelve la fila activa.
    EXEC sp_consultar_intereses_futuros @docente, @termino_clave;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_intereses_futuros
    @docente INT,
    @termino_clave NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE intereses_futuros SET activo = 0
    WHERE docente = @docente AND termino_clave = @termino_clave AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO

-- ============================================================
-- EVALUACION_DOCENTE
-- ============================================================
CREATE OR ALTER PROCEDURE sp_listar_evaluacion_docente
    @limite INT = 20,
    @docente INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;

    SELECT COUNT(*) AS total
    FROM evaluacion_docente
    WHERE activo = 1 AND (@docente IS NULL OR docente = @docente);

    SELECT TOP (@limite)
        id, CAST(calificacion AS FLOAT) AS calificacion, semestre, docente, activo
    FROM evaluacion_docente
    WHERE activo = 1 AND (@docente IS NULL OR docente = @docente)
    ORDER BY id;
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_evaluacion_docente
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, CAST(calificacion AS FLOAT) AS calificacion, semestre, docente, activo
    FROM evaluacion_docente
    WHERE id = @id AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_evaluacion_docente
    @calificacion REAL,
    @semestre VARCHAR(45),
    @docente INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM docente WHERE cedula = @docente AND activo = 1)
    BEGIN
        ;THROW 50000, 'El docente no existe o está retirado.', 1;
    END

    INSERT INTO evaluacion_docente (calificacion, semestre, docente, activo)
    VALUES (@calificacion, @semestre, @docente, 1);

    DECLARE @id INT = SCOPE_IDENTITY();
    EXEC sp_consultar_evaluacion_docente @id;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_evaluacion_docente
    @id INT,
    @calificacion REAL,
    @semestre VARCHAR(45),
    @docente INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM docente WHERE cedula = @docente AND activo = 1)
    BEGIN
        ;THROW 50000, 'El docente no existe o está retirado.', 1;
    END

    UPDATE evaluacion_docente
    SET calificacion = @calificacion, semestre = @semestre, docente = @docente
    WHERE id = @id AND activo = 1;

    EXEC sp_consultar_evaluacion_docente @id;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_evaluacion_docente
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE evaluacion_docente SET activo = 0 WHERE id = @id AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO

-- ============================================================
-- RECONOCIMIENTO
-- ============================================================
CREATE OR ALTER PROCEDURE sp_listar_reconocimiento
    @limite INT = 20,
    @docente INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;

    SELECT COUNT(*) AS total
    FROM reconocimiento
    WHERE activo = 1 AND (@docente IS NULL OR docente = @docente);

    SELECT TOP (@limite)
        id, tipo, CONVERT(VARCHAR(10), fecha, 23) AS fecha, institucion,
        nombre, ambito, docente, activo
    FROM reconocimiento
    WHERE activo = 1 AND (@docente IS NULL OR docente = @docente)
    ORDER BY id;
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_reconocimiento
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, tipo, CONVERT(VARCHAR(10), fecha, 23) AS fecha, institucion,
           nombre, ambito, docente, activo
    FROM reconocimiento
    WHERE id = @id AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_reconocimiento
    @tipo VARCHAR(45),
    @fecha DATE,
    @institucion VARCHAR(45),
    @nombre VARCHAR(45),
    @ambito VARCHAR(45),
    @docente INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM docente WHERE cedula = @docente AND activo = 1)
    BEGIN
        ;THROW 50000, 'El docente no existe o está retirado.', 1;
    END

    INSERT INTO reconocimiento (tipo, fecha, institucion, nombre, ambito, docente, activo)
    VALUES (@tipo, @fecha, @institucion, @nombre, @ambito, @docente, 1);

    DECLARE @id INT = SCOPE_IDENTITY();
    EXEC sp_consultar_reconocimiento @id;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_reconocimiento
    @id INT,
    @tipo VARCHAR(45),
    @fecha DATE,
    @institucion VARCHAR(45),
    @nombre VARCHAR(45),
    @ambito VARCHAR(45),
    @docente INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM docente WHERE cedula = @docente AND activo = 1)
    BEGIN
        ;THROW 50000, 'El docente no existe o está retirado.', 1;
    END

    UPDATE reconocimiento
    SET tipo = @tipo, fecha = @fecha, institucion = @institucion,
        nombre = @nombre, ambito = @ambito, docente = @docente
    WHERE id = @id AND activo = 1;

    EXEC sp_consultar_reconocimiento @id;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_reconocimiento
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE reconocimiento SET activo = 0 WHERE id = @id AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO

-- ============================================================
-- EXPERIECIA
-- ============================================================
CREATE OR ALTER PROCEDURE sp_listar_experiecia
    @limite INT = 20,
    @docente INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;

    SELECT COUNT(*) AS total
    FROM experiecia
    WHERE activo = 1 AND (@docente IS NULL OR docente = @docente);

    SELECT TOP (@limite)
        id, nombre_cargo AS nombreCargo, institucion, tipo,
        CONVERT(VARCHAR(10), fecha_inicio, 23) AS fechaInicio,
        CONVERT(VARCHAR(10), fecha_fin, 23) AS fechaFin,
        docente, activo
    FROM experiecia
    WHERE activo = 1 AND (@docente IS NULL OR docente = @docente)
    ORDER BY id;
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_experiecia
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre_cargo AS nombreCargo, institucion, tipo,
           CONVERT(VARCHAR(10), fecha_inicio, 23) AS fechaInicio,
           CONVERT(VARCHAR(10), fecha_fin, 23) AS fechaFin,
           docente, activo
    FROM experiecia
    WHERE id = @id AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_experiecia
    @nombre_cargo VARCHAR(45),
    @institucion VARCHAR(45),
    @tipo VARCHAR(45),
    @fecha_inicio DATE,
    @fecha_fin DATE = NULL,
    @docente INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM docente WHERE cedula = @docente AND activo = 1)
    BEGIN
        ;THROW 50000, 'El docente no existe o está retirado.', 1;
    END

    INSERT INTO experiecia (nombre_cargo, institucion, tipo, fecha_inicio, fecha_fin, docente, activo)
    VALUES (@nombre_cargo, @institucion, @tipo, @fecha_inicio, @fecha_fin, @docente, 1);

    DECLARE @id INT = SCOPE_IDENTITY();
    EXEC sp_consultar_experiecia @id;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_experiecia
    @id INT,
    @nombre_cargo VARCHAR(45),
    @institucion VARCHAR(45),
    @tipo VARCHAR(45),
    @fecha_inicio DATE,
    @fecha_fin DATE = NULL,
    @docente INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM docente WHERE cedula = @docente AND activo = 1)
    BEGIN
        ;THROW 50000, 'El docente no existe o está retirado.', 1;
    END

    UPDATE experiecia
    SET nombre_cargo = @nombre_cargo, institucion = @institucion, tipo = @tipo,
        fecha_inicio = @fecha_inicio, fecha_fin = @fecha_fin, docente = @docente
    WHERE id = @id AND activo = 1;

    EXEC sp_consultar_experiecia @id;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_experiecia
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE experiecia SET activo = 0 WHERE id = @id AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO

-- ============================================================
-- RED_DOCENTE (tabla puente con atributos)
-- ============================================================
CREATE OR ALTER PROCEDURE sp_listar_red_docente
    @limite INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;

    SELECT COUNT(*) AS total FROM red_docente WHERE activo = 1;

    SELECT TOP (@limite)
        red, docente,
        CONVERT(VARCHAR(10), fecha_inicio, 23) AS fechaInicio,
        CONVERT(VARCHAR(10), fecha_fin, 23) AS fechaFin,
        act_destacadas AS actDestacadas, activo
    FROM red_docente
    WHERE activo = 1
    ORDER BY red, docente;
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_red_docente
    @red INT,
    @docente INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT red, docente,
           CONVERT(VARCHAR(10), fecha_inicio, 23) AS fechaInicio,
           CONVERT(VARCHAR(10), fecha_fin, 23) AS fechaFin,
           act_destacadas AS actDestacadas, activo
    FROM red_docente
    WHERE red = @red AND docente = @docente AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_red_docente
    @red INT,
    @docente INT,
    @fecha_inicio DATE,
    @fecha_fin DATE = NULL,
    @act_destacadas VARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM red WHERE idr = @red AND activo = 1)
    BEGIN
        ;THROW 50000, 'La red no existe o está retirada.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM docente WHERE cedula = @docente AND activo = 1)
    BEGIN
        ;THROW 50000, 'El docente no existe o está retirado.', 1;
    END

    IF EXISTS (SELECT 1 FROM red_docente WHERE red = @red AND docente = @docente)
    BEGIN
        ;THROW 50000, 'Ya existe la relación entre la red y el docente.', 1;
    END

    INSERT INTO red_docente (red, docente, fecha_inicio, fecha_fin, act_destacadas, activo)
    VALUES (@red, @docente, @fecha_inicio, @fecha_fin, @act_destacadas, 1);

    EXEC sp_consultar_red_docente @red, @docente;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_red_docente
    @red INT,
    @docente INT,
    @fecha_inicio DATE,
    @fecha_fin DATE = NULL,
    @act_destacadas VARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM red WHERE idr = @red AND activo = 1)
    BEGIN
        ;THROW 50000, 'La red no existe o está retirada.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM docente WHERE cedula = @docente AND activo = 1)
    BEGIN
        ;THROW 50000, 'El docente no existe o está retirado.', 1;
    END

    UPDATE red_docente
    SET fecha_inicio = @fecha_inicio,
        fecha_fin = @fecha_fin,
        act_destacadas = @act_destacadas
    WHERE red = @red AND docente = @docente AND activo = 1;

    EXEC sp_consultar_red_docente @red, @docente;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_red_docente
    @red INT,
    @docente INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE red_docente SET activo = 0
    WHERE red = @red AND docente = @docente AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO
