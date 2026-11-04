GO

-- ============================================================
-- PROCEDIMIENTOS ALMACENADOS v2 - SANTIAGO (4 tablas x 5 verbos = 20)
-- ============================================================

-- ESTUDIOS_REALIZADOS
CREATE OR ALTER PROCEDURE sp_listar_estudios_realizados
    @limite INT = 20,
    @docente INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;
    IF @docente IS NULL
    BEGIN
        SELECT COUNT(*) AS total FROM estudios_realizados WHERE activo = 1;
        SELECT TOP (@limite) id, titulo, universidad, fecha, tipo, ciudad, docente, ins_acreditada AS insAcreditada, metodologia, perfil_egresado AS perfilEgresado, pais, activo
        FROM estudios_realizados WHERE activo = 1 ORDER BY id;
    END
    ELSE
    BEGIN
        SELECT COUNT(*) AS total FROM estudios_realizados WHERE activo = 1 AND docente = @docente;
        SELECT TOP (@limite) id, titulo, universidad, fecha, tipo, ciudad, docente, ins_acreditada AS insAcreditada, metodologia, perfil_egresado AS perfilEgresado, pais, activo
        FROM estudios_realizados WHERE activo = 1 AND docente = @docente ORDER BY id;
    END
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_estudios_realizados
    @id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, titulo, universidad, fecha, tipo, ciudad, docente, ins_acreditada AS insAcreditada, metodologia, perfil_egresado AS perfilEgresado, pais, activo
    FROM estudios_realizados WHERE id = @id AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_estudios_realizados
    @titulo VARCHAR(45),
    @universidad VARCHAR(50),
    @fecha DATE,
    @tipo VARCHAR(45),
    @ciudad VARCHAR(45),
    @docente INT,
    @ins_acreditada TINYINT,
    @metodologia VARCHAR(45),
    @perfil_egresado VARCHAR(MAX),
    @pais VARCHAR(45)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM docente WHERE cedula = @docente AND activo = 1)
    BEGIN
        ;THROW 50000, 'El docente no existe o está retirado.', 1;
    END

    INSERT INTO estudios_realizados (titulo, universidad, fecha, tipo, ciudad, docente, ins_acreditada, metodologia, perfil_egresado, pais, activo)
    VALUES (@titulo, @universidad, @fecha, @tipo, @ciudad, @docente, @ins_acreditada, @metodologia, @perfil_egresado, @pais, 1);
    DECLARE @id INT = SCOPE_IDENTITY();
    SELECT id, titulo, universidad, fecha, tipo, ciudad, docente, ins_acreditada AS insAcreditada, metodologia, perfil_egresado AS perfilEgresado, pais, activo
    FROM estudios_realizados WHERE id = @id;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_estudios_realizados
    @id INT,
    @titulo VARCHAR(45),
    @universidad VARCHAR(50),
    @fecha DATE,
    @tipo VARCHAR(45),
    @ciudad VARCHAR(45),
    @docente INT,
    @ins_acreditada TINYINT,
    @metodologia VARCHAR(45),
    @perfil_egresado VARCHAR(MAX),
    @pais VARCHAR(45)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM docente WHERE cedula = @docente AND activo = 1)
    BEGIN
        ;THROW 50000, 'El docente no existe o está retirado.', 1;
    END

    UPDATE estudios_realizados SET titulo = @titulo, universidad = @universidad, fecha = @fecha, tipo = @tipo, ciudad = @ciudad, docente = @docente, ins_acreditada = @ins_acreditada, metodologia = @metodologia, perfil_egresado = @perfil_egresado, pais = @pais
    WHERE id = @id AND activo = 1;
    SELECT id, titulo, universidad, fecha, tipo, ciudad, docente, ins_acreditada AS insAcreditada, metodologia, perfil_egresado AS perfilEgresado, pais, activo
    FROM estudios_realizados WHERE id = @id AND activo = 1;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_estudios_realizados
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM apoyo_profesoral WHERE estudios = @id AND activo = 1)
       OR EXISTS (SELECT 1 FROM beca WHERE estudios = @id AND activo = 1)
       OR EXISTS (SELECT 1 FROM estudio_ac WHERE estudio = @id AND activo = 1)
    BEGIN
        ;THROW 50000, 'No se puede retirar el estudio porque tiene información activa asociada.', 1;
    END

    UPDATE estudios_realizados SET activo = 0 WHERE id = @id AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO

-- APOYO_PROFESORAL
CREATE OR ALTER PROCEDURE sp_listar_apoyo_profesoral
    @limite INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;
    SELECT COUNT(*) AS total FROM apoyo_profesoral WHERE activo = 1;
    SELECT TOP (@limite) estudios, con_apoyo AS conApoyo, institucion, tipo, activo
    FROM apoyo_profesoral WHERE activo = 1 ORDER BY estudios;
END
GO
CREATE OR ALTER PROCEDURE sp_consultar_apoyo_profesoral
    @estudios INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT estudios, con_apoyo AS conApoyo, institucion, tipo, activo
    FROM apoyo_profesoral WHERE estudios = @estudios AND activo = 1;
END
GO
CREATE OR ALTER PROCEDURE sp_crear_apoyo_profesoral
    @estudios INT,
    @con_apoyo TINYINT,
    @institucion VARCHAR(45),
    @tipo VARCHAR(45)
AS
BEGIN
    SET NOCOUNT ON;

    -- Ya hay una fila ACTIVA para ese estudio: la API responde 409.
    IF EXISTS (SELECT 1 FROM apoyo_profesoral WHERE estudios = @estudios AND activo = 1)
    BEGIN
        SELECT 'existente' AS resultado;
        RETURN;
    END

    -- Había una fila RETIRADA: se reactiva y la API responde 200.
    IF EXISTS (SELECT 1 FROM apoyo_profesoral WHERE estudios = @estudios AND activo = 0)
    BEGIN
        UPDATE apoyo_profesoral
        SET con_apoyo = @con_apoyo, institucion = @institucion, tipo = @tipo, activo = 1
        WHERE estudios = @estudios AND activo = 0;

        SELECT 'reactivada' AS resultado;
        SELECT estudios, con_apoyo AS conApoyo, institucion, tipo, activo
        FROM apoyo_profesoral WHERE estudios = @estudios;
        RETURN;
    END

    -- No existía: fila nueva; la API responde 201.
    INSERT INTO apoyo_profesoral (estudios, con_apoyo, institucion, tipo, activo)
    VALUES (@estudios, @con_apoyo, @institucion, @tipo, 1);

    SELECT 'nueva' AS resultado;
    SELECT estudios, con_apoyo AS conApoyo, institucion, tipo, activo
    FROM apoyo_profesoral WHERE estudios = @estudios;
END
GO
CREATE OR ALTER PROCEDURE sp_actualizar_apoyo_profesoral
    @estudios INT,
    @con_apoyo TINYINT,
    @institucion VARCHAR(45),
    @tipo VARCHAR(45)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE apoyo_profesoral SET con_apoyo = @con_apoyo, institucion = @institucion, tipo = @tipo WHERE estudios = @estudios AND activo = 1;
    SELECT estudios, con_apoyo AS conApoyo, institucion, tipo, activo FROM apoyo_profesoral WHERE estudios = @estudios AND activo = 1;
END
GO
CREATE OR ALTER PROCEDURE sp_eliminar_apoyo_profesoral
    @estudios INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE apoyo_profesoral SET activo = 0 WHERE estudios = @estudios AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO

-- BECA
CREATE OR ALTER PROCEDURE sp_listar_beca
    @limite INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;
    SELECT COUNT(*) AS total FROM beca WHERE activo = 1;
    SELECT TOP (@limite) estudios, tipo, institucion, fecha_inicio AS fechaInicio, fecha_fin AS fechaFin, activo
    FROM beca WHERE activo = 1 ORDER BY estudios;
END
GO
CREATE OR ALTER PROCEDURE sp_consultar_beca
    @estudios INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT estudios, tipo, institucion, fecha_inicio AS fechaInicio, fecha_fin AS fechaFin, activo FROM beca WHERE estudios = @estudios AND activo = 1;
END
GO
CREATE OR ALTER PROCEDURE sp_crear_beca
    @estudios INT,
    @tipo VARCHAR(45),
    @institucion VARCHAR(80),
    @fecha_inicio DATE,
    @fecha_fin DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Ya hay una beca ACTIVA para ese estudio: la API responde 409.
    IF EXISTS (SELECT 1 FROM beca WHERE estudios = @estudios AND activo = 1)
    BEGIN
        SELECT 'existente' AS resultado;
        RETURN;
    END

    -- Había una beca RETIRADA: se reactiva y la API responde 200.
    IF EXISTS (SELECT 1 FROM beca WHERE estudios = @estudios AND activo = 0)
    BEGIN
        UPDATE beca
        SET tipo = @tipo, institucion = @institucion, fecha_inicio = @fecha_inicio,
            fecha_fin = @fecha_fin, activo = 1
        WHERE estudios = @estudios AND activo = 0;

        SELECT 'reactivada' AS resultado;
        SELECT estudios, tipo, institucion, fecha_inicio AS fechaInicio, fecha_fin AS fechaFin, activo
        FROM beca WHERE estudios = @estudios;
        RETURN;
    END

    -- No existía: fila nueva; la API responde 201.
    INSERT INTO beca (estudios, tipo, institucion, fecha_inicio, fecha_fin, activo)
    VALUES (@estudios, @tipo, @institucion, @fecha_inicio, @fecha_fin, 1);

    SELECT 'nueva' AS resultado;
    SELECT estudios, tipo, institucion, fecha_inicio AS fechaInicio, fecha_fin AS fechaFin, activo
    FROM beca WHERE estudios = @estudios;
END
GO
CREATE OR ALTER PROCEDURE sp_actualizar_beca
    @estudios INT,
    @tipo VARCHAR(45),
    @institucion VARCHAR(80),
    @fecha_inicio DATE,
    @fecha_fin DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE beca SET tipo = @tipo, institucion = @institucion, fecha_inicio = @fecha_inicio, fecha_fin = @fecha_fin WHERE estudios = @estudios AND activo = 1;
    SELECT estudios, tipo, institucion, fecha_inicio AS fechaInicio, fecha_fin AS fechaFin, activo FROM beca WHERE estudios = @estudios AND activo = 1;
END
GO
CREATE OR ALTER PROCEDURE sp_eliminar_beca
    @estudios INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE beca SET activo = 0 WHERE estudios = @estudios AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO

-- ESTUDIO_AC
CREATE OR ALTER PROCEDURE sp_listar_estudio_ac
    @limite INT = 20,
    @estudio INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;

    IF @estudio IS NULL
    BEGIN
        SELECT COUNT(*) AS total FROM estudio_ac WHERE activo = 1;
        SELECT TOP (@limite) estudio, area_conocimiento AS areaConocimiento, activo
        FROM estudio_ac WHERE activo = 1 ORDER BY estudio, area_conocimiento;
    END
    ELSE
    BEGIN
        SELECT COUNT(*) AS total FROM estudio_ac WHERE activo = 1 AND estudio = @estudio;
        SELECT TOP (@limite) estudio, area_conocimiento AS areaConocimiento, activo
        FROM estudio_ac WHERE activo = 1 AND estudio = @estudio ORDER BY area_conocimiento;
    END
END
GO
CREATE OR ALTER PROCEDURE sp_consultar_estudio_ac
    @estudio INT,
    @area_conocimiento VARCHAR(6)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT estudio, area_conocimiento AS areaConocimiento, activo FROM estudio_ac WHERE estudio = @estudio AND area_conocimiento = @area_conocimiento AND activo = 1;
END
GO
CREATE OR ALTER PROCEDURE sp_crear_estudio_ac
    @estudio INT,
    @area_conocimiento VARCHAR(6)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM estudios_realizados WHERE id = @estudio AND activo = 1)
    BEGIN
        ;THROW 50000, 'El estudio no existe o está retirado.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM area_conocimiento WHERE id = @area_conocimiento AND activo = 1)
    BEGIN
        ;THROW 50000, 'El área de conocimiento no existe o está retirada.', 1;
    END

    -- La pareja ya existe, ACTIVA o RETIRADA: la clave natural sigue ocupada
    -- (misma regla que las tablas puente de la v1: crear → retirar → crear = 409).
    IF EXISTS (SELECT 1 FROM estudio_ac WHERE estudio = @estudio AND area_conocimiento = @area_conocimiento)
    BEGIN
        SELECT 'existente' AS resultado;
        RETURN;
    END

    INSERT INTO estudio_ac (estudio, area_conocimiento, activo)
    VALUES (@estudio, @area_conocimiento, 1);

    SELECT 'nueva' AS resultado;
    SELECT estudio, area_conocimiento AS areaConocimiento, activo
    FROM estudio_ac WHERE estudio = @estudio AND area_conocimiento = @area_conocimiento;
END
GO
CREATE OR ALTER PROCEDURE sp_actualizar_estudio_ac
    @estudio INT,
    @area_conocimiento VARCHAR(6)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 'NO_UPDATE' AS resultado;
END
GO
CREATE OR ALTER PROCEDURE sp_eliminar_estudio_ac
    @estudio INT,
    @area_conocimiento VARCHAR(6)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE estudio_ac SET activo = 0 WHERE estudio = @estudio AND area_conocimiento = @area_conocimiento AND activo = 1;
    SELECT @@ROWCOUNT AS filas;
END
GO
