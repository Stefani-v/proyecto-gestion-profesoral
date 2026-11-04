GO

-- ============================================================
-- PROCEDIMIENTOS ALMACENADOS v1 (5 tablas × 5 verbos = 25)
-- ============================================================

-- PROGRAMA
CREATE OR ALTER PROCEDURE sp_listar_programa
    @limite INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;
    SELECT COUNT(*) AS total FROM programa WHERE activo = 1;
    SELECT TOP (@limite) id, nombre, tipo, nivel, fecha_inicio AS fechaInicio, fecha_cierre AS fechaCierre, cohortes, graduados, ciudad, facultad, activo
    FROM programa WHERE activo = 1 ORDER BY id;
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_programa
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre, tipo, nivel, fecha_inicio AS fechaInicio, fecha_cierre AS fechaCierre, cohortes, graduados, ciudad, facultad, activo
    FROM programa WHERE id = @id AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_programa
    @nombre NVARCHAR(200),
    @tipo NVARCHAR(20),
    @nivel NVARCHAR(100),
    @fecha_inicio DATE,
    @fecha_cierre DATE = NULL,
    @cohortes INT = 0,
    @graduados INT = 0,
    @ciudad NVARCHAR(100),
    @facultad NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO programa (nombre, tipo, nivel, fecha_inicio, fecha_cierre, cohortes, graduados, ciudad, facultad, activo)
    VALUES (@nombre, @tipo, @nivel, @fecha_inicio, @fecha_cierre, @cohortes, @graduados, @ciudad, @facultad, 1);
    DECLARE @id INT = SCOPE_IDENTITY();
    SELECT id, nombre, tipo, nivel, fecha_inicio AS fechaInicio, fecha_cierre AS fechaCierre, cohortes, graduados, ciudad, facultad, activo
    FROM programa WHERE id = @id;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_programa
    @id INT,
    @nombre NVARCHAR(200),
    @tipo NVARCHAR(20),
    @nivel NVARCHAR(100),
    @fecha_inicio DATE,
    @fecha_cierre DATE = NULL,
    @cohortes INT = 0,
    @graduados INT = 0,
    @ciudad NVARCHAR(100),
    @facultad NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE programa SET nombre = @nombre, tipo = @tipo, nivel = @nivel, fecha_inicio = @fecha_inicio, fecha_cierre = @fecha_cierre, cohortes = @cohortes, graduados = @graduados, ciudad = @ciudad, facultad = @facultad
    WHERE id = @id AND activo = 1;
    SELECT id, nombre, tipo, nivel, fecha_inicio AS fechaInicio, fecha_cierre AS fechaCierre, cohortes, graduados, ciudad, facultad, activo
    FROM programa WHERE id = @id AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_programa
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM docente_departamento WHERE programa = @id AND activo = 1)
    BEGIN
        ;THROW 50000, 'No se puede retirar el programa porque tiene vinculaciones activas.', 1;
    END

    UPDATE programa SET activo = 0 WHERE id = @id AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO

-- AREA_CONOCIMIENTO
CREATE OR ALTER PROCEDURE sp_listar_area_conocimiento
    @limite INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;
    SELECT COUNT(*) AS total FROM area_conocimiento WHERE activo = 1;
    SELECT TOP (@limite) id, gran_area AS granArea, area, disciplina, activo
    FROM area_conocimiento WHERE activo = 1 ORDER BY id;
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_area_conocimiento
    @id VARCHAR(6)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, gran_area AS granArea, area, disciplina, activo
    FROM area_conocimiento WHERE id = @id AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_area_conocimiento
    @id VARCHAR(6),
    @gran_area NVARCHAR(150),
    @area NVARCHAR(150),
    @disciplina NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO area_conocimiento (id, gran_area, area, disciplina, activo)
    VALUES (@id, @gran_area, @area, @disciplina, 1);
    SELECT id, gran_area AS granArea, area, disciplina, activo
    FROM area_conocimiento WHERE id = @id;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_area_conocimiento
    @id VARCHAR(6),
    @gran_area NVARCHAR(150),
    @area NVARCHAR(150),
    @disciplina NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE area_conocimiento SET gran_area = @gran_area, area = @area, disciplina = @disciplina
    WHERE id = @id AND activo = 1;
    SELECT id, gran_area AS granArea, area, disciplina, activo
    FROM area_conocimiento WHERE id = @id AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_area_conocimiento
    @id VARCHAR(6)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM estudio_ac WHERE area_conocimiento = @id AND activo = 1)
    BEGIN
        ;THROW 50000, 'No se puede retirar el área de conocimiento porque tiene estudios activos asociados.', 1;
    END

    UPDATE area_conocimiento SET activo = 0 WHERE id = @id AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO

-- TERMINO_CLAVE
CREATE OR ALTER PROCEDURE sp_listar_termino_clave
    @limite INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;
    SELECT COUNT(*) AS total FROM termino_clave WHERE activo = 1;
    SELECT TOP (@limite) termino, termino_ingles AS terminoIngles, activo
    FROM termino_clave WHERE activo = 1 ORDER BY termino;
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_termino_clave
    @termino NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT termino, termino_ingles AS terminoIngles, activo
    FROM termino_clave WHERE termino = @termino AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_termino_clave
    @termino NVARCHAR(150),
    @termino_ingles NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO termino_clave (termino, termino_ingles, activo)
    VALUES (@termino, @termino_ingles, 1);
    SELECT termino, termino_ingles AS terminoIngles, activo
    FROM termino_clave WHERE termino = @termino;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_termino_clave
    @termino NVARCHAR(150),
    @termino_ingles NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE termino_clave SET termino_ingles = @termino_ingles WHERE termino = @termino AND activo = 1;
    SELECT termino, termino_ingles AS terminoIngles, activo
    FROM termino_clave WHERE termino = @termino AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_termino_clave
    @termino NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM intereses_futuros WHERE termino_clave = @termino AND activo = 1)
    BEGIN
        ;THROW 50000, 'No se puede retirar el término clave porque tiene intereses activos asociados.', 1;
    END

    UPDATE termino_clave SET activo = 0 WHERE termino = @termino AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO

-- LINEA_INVESTIGACION
CREATE OR ALTER PROCEDURE sp_listar_linea_investigacion
    @limite INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;
    SELECT COUNT(*) AS total FROM linea_investigacion WHERE activo = 1;
    SELECT TOP (@limite) id, nombre, descripcion, activo
    FROM linea_investigacion WHERE activo = 1 ORDER BY id;
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_linea_investigacion
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre, descripcion, activo
    FROM linea_investigacion WHERE id = @id AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_linea_investigacion
    @nombre NVARCHAR(200),
    @descripcion NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO linea_investigacion (nombre, descripcion, activo)
    VALUES (@nombre, @descripcion, 1);
    DECLARE @id INT = SCOPE_IDENTITY();
    SELECT id, nombre, descripcion, activo
    FROM linea_investigacion WHERE id = @id;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_linea_investigacion
    @id INT,
    @nombre NVARCHAR(200),
    @descripcion NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE linea_investigacion SET nombre = @nombre, descripcion = @descripcion WHERE id = @id AND activo = 1;
    SELECT id, nombre, descripcion, activo
    FROM linea_investigacion WHERE id = @id AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_linea_investigacion
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE linea_investigacion SET activo = 0 WHERE id = @id AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO

-- RED
CREATE OR ALTER PROCEDURE sp_listar_red
    @limite INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;
    SELECT COUNT(*) AS total FROM red WHERE activo = 1;
    SELECT TOP (@limite) idr, nombre, url, pais, activo
    FROM red WHERE activo = 1 ORDER BY idr;
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_red
    @idr INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idr, nombre, url, pais, activo
    FROM red WHERE idr = @idr AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_red
    @nombre NVARCHAR(200),
    @url NVARCHAR(300) = NULL,
    @pais NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO red (nombre, url, pais, activo)
    VALUES (@nombre, @url, @pais, 1);
    DECLARE @idr INT = SCOPE_IDENTITY();
    SELECT idr, nombre, url, pais, activo
    FROM red WHERE idr = @idr;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_red
    @idr INT,
    @nombre NVARCHAR(200),
    @url NVARCHAR(300) = NULL,
    @pais NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE red SET nombre = @nombre, url = @url, pais = @pais WHERE idr = @idr AND activo = 1;
    SELECT idr, nombre, url, pais, activo
    FROM red WHERE idr = @idr AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_red
    @idr INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM red_docente WHERE red = @idr AND activo = 1)
    BEGIN
        ;THROW 50000, 'No se puede retirar la red porque tiene docentes activos asociados.', 1;
    END

    UPDATE red SET activo = 0 WHERE idr = @idr AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO

-- DISPARADOR
CREATE OR ALTER TRIGGER trg_estudios_realizados_total
ON estudios_realizados
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- `docente.total_estudios` es una columna nueva del bloque de DDL de
    -- docente (Sofía). Mientras ese bloque no esté consolidado, no hay
    -- contador que recalcular: el disparador queda creado y listo.
    IF COL_LENGTH('docente', 'total_estudios') IS NULL
        RETURN;

    IF OBJECT_ID('tempdb..#afectados') IS NOT NULL DROP TABLE #afectados;
    CREATE TABLE #afectados (cedula INT PRIMARY KEY);
    INSERT INTO #afectados (cedula)
    SELECT DISTINCT docente FROM inserted WHERE docente IS NOT NULL
    UNION
    SELECT DISTINCT docente FROM deleted WHERE docente IS NOT NULL;

    -- SQL dinámico para que el disparador compile aunque `total_estudios`
    -- todavía no exista; cuando el DDL de docente la agregue, empieza a
    -- mantener el contador sin tocar este archivo.
    DECLARE @sql NVARCHAR(MAX) = N'
        UPDATE d
        SET d.total_estudios = (SELECT COUNT(*) FROM estudios_realizados e WHERE e.docente = d.cedula AND e.activo = 1)
        FROM docente d
        INNER JOIN #afectados a ON d.cedula = a.cedula;';
    EXEC sp_executesql @sql;
END
GO
