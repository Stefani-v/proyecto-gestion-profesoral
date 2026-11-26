-- ============================================================
-- PROCEDIMIENTOS ALMACENADOS v3 — CONTROL DE ACCESO
-- 18 procedimientos: login, verificación de acceso, /api/yo,
-- catálogo de rutas, CRUD de usuarios, CRUD de roles, asignación
-- de roles y reemplazo de permisos.
--
-- Las dos opciones de sesión son obligatorias: sp_listar_usuarios usa
-- el método XML .value(), que falla si el procedimiento se creó con
-- QUOTED_IDENTIFIER OFF (el default de sqlcmd).
--
-- Reglas de la v3 que se ven aquí:
--   - Todo el SQL de negocio vive en la base (Artículo 2).
--   - El borrado es lógico y reactivable (Artículo 4).
--   - Todos los eslabones del recorrido filtran activo = 1.
--   - La invariante del último administrador se comprueba dentro de
--     la transacción, no en la API.
-- ============================================================

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- ============================================================
-- AUTENTICACIÓN Y ACCESO
-- ============================================================

CREATE OR ALTER PROCEDURE sp_buscar_usuario_para_login
    @username VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    -- Devuelve también los inactivos: el servicio decide el 401 y usa
    -- un hash señuelo para no filtrar por tiempo si el usuario existe.
    SELECT
        id,
        username,
        password,
        email,
        nombre_completo AS nombreCompleto,
        activo
    FROM usuario
    WHERE username = @username;
END
GO

CREATE OR ALTER PROCEDURE sp_verificar_acceso_ruta
    @username VARCHAR(100),
    @claveRuta VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    -- Una sola consulta por petición. Los cuatro estados del contrato:
    --   desconocido  → el usuario no existe
    --   inactivo     → el usuario existe pero está retirado
    --   permitido    → hay un camino usuario → rol → ruta, todo activo
    --   sin_permiso  → cualquier otro caso (incluye ruta inexistente)
    SELECT
        CASE
            WHEN NOT EXISTS (
                SELECT 1 FROM usuario WHERE username = @username
            ) THEN 'desconocido'
            WHEN NOT EXISTS (
                SELECT 1 FROM usuario WHERE username = @username AND activo = 1
            ) THEN 'inactivo'
            WHEN EXISTS (
                SELECT 1
                FROM usuario u
                JOIN rol_usuario ru ON ru.usuario_id = u.id AND ru.activo = 1
                JOIN rol r         ON r.id = ru.rol_id      AND r.activo = 1
                JOIN rutarol rr    ON rr.rol_id = r.id      AND rr.activo = 1
                JOIN ruta rt       ON rt.id = rr.ruta_id    AND rt.activo = 1
                WHERE u.username = @username
                  AND u.activo = 1
                  AND rt.clave = @claveRuta
            ) THEN 'permitido'
            ELSE 'sin_permiso'
        END AS estado;
END
GO

CREATE OR ALTER PROCEDURE sp_listar_permisos_usuario
    @username VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DISTINCT rt.clave
    FROM usuario u
    JOIN rol_usuario ru ON ru.usuario_id = u.id AND ru.activo = 1
    JOIN rol r         ON r.id = ru.rol_id      AND r.activo = 1
    JOIN rutarol rr    ON rr.rol_id = r.id      AND rr.activo = 1
    JOIN ruta rt       ON rt.id = rr.ruta_id    AND rt.activo = 1
    WHERE u.username = @username
      AND u.activo = 1
    ORDER BY rt.clave;
END
GO

CREATE OR ALTER PROCEDURE sp_listar_rutas
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id, clave, descripcion
    FROM ruta
    WHERE activo = 1
    ORDER BY clave;
END
GO

-- ============================================================
-- USUARIOS
-- ============================================================

CREATE OR ALTER PROCEDURE sp_listar_usuarios
    @limite INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;

    SELECT COUNT(*) AS total
    FROM usuario
    WHERE activo = 1;

    SELECT TOP (@limite)
        u.id,
        u.username,
        u.email,
        u.nombre_completo AS nombreCompleto,
        CONVERT(VARCHAR(10), u.fecha_creacion, 23) AS fechaCreacion,
        ISNULL(
            STUFF((
                SELECT ',' + r.nombre
                FROM rol_usuario ru
                JOIN rol r ON r.id = ru.rol_id
                WHERE ru.usuario_id = u.id
                  AND ru.activo = 1
                  AND r.activo = 1
                ORDER BY r.nombre
                FOR XML PATH(''), TYPE
            ).value('.', 'NVARCHAR(MAX)'), 1, 1, ''),
            ''
        ) AS roles
    FROM usuario u
    WHERE u.activo = 1
    ORDER BY u.id;
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_usuario
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Sin password: nunca sale de la base hacia una respuesta.
    SELECT
        u.id,
        u.username,
        u.email,
        u.nombre_completo AS nombreCompleto,
        CONVERT(VARCHAR(10), u.fecha_creacion, 23) AS fechaCreacion
    FROM usuario u
    WHERE u.id = @id
      AND u.activo = 1;

    SELECT r.id, r.nombre
    FROM rol_usuario ru
    JOIN rol r ON r.id = ru.rol_id
    WHERE ru.usuario_id = @id
      AND ru.activo = 1
      AND r.activo = 1
    ORDER BY r.nombre;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_usuario
    @username VARCHAR(100),
    @password_hash VARCHAR(255),
    @email VARCHAR(150),
    @nombre_completo VARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- El hash llega calculado desde la API: SQL Server no tiene bcrypt.
    INSERT INTO usuario (username, password, email, nombre_completo, activo)
    VALUES (@username, @password_hash, @email, @nombre_completo, 1);

    DECLARE @id INT = CAST(SCOPE_IDENTITY() AS INT);
    EXEC sp_consultar_usuario @id;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_usuario
    @id INT,
    @username VARCHAR(100),
    @email VARCHAR(150),
    @nombre_completo VARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE usuario
    SET username = @username,
        email = @email,
        nombre_completo = @nombre_completo,
        fecha_actualizacion = GETDATE()
    WHERE id = @id
      AND activo = 1;

    EXEC sp_consultar_usuario @id;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_usuario
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Invariante: no se puede retirar al último usuario activo que
    -- conserva interfaz.usuarios por algún rol activo.
    IF EXISTS (
        SELECT 1
        FROM usuario u
        JOIN rol_usuario ru ON ru.usuario_id = u.id AND ru.activo = 1
        JOIN rol r         ON r.id = ru.rol_id      AND r.activo = 1
        JOIN rutarol rr    ON rr.rol_id = r.id      AND rr.activo = 1
        JOIN ruta rt       ON rt.id = rr.ruta_id    AND rt.activo = 1
        WHERE u.id = @id
          AND u.activo = 1
          AND rt.clave = 'interfaz.usuarios'
    )
    AND NOT EXISTS (
        SELECT 1
        FROM usuario u
        JOIN rol_usuario ru ON ru.usuario_id = u.id AND ru.activo = 1
        JOIN rol r         ON r.id = ru.rol_id      AND r.activo = 1
        JOIN rutarol rr    ON rr.rol_id = r.id      AND rr.activo = 1
        JOIN ruta rt       ON rt.id = rr.ruta_id    AND rt.activo = 1
        WHERE u.id <> @id
          AND u.activo = 1
          AND rt.clave = 'interfaz.usuarios'
    )
    BEGIN
        ;THROW 50000, 'Debe quedar al menos un usuario activo con acceso a la administración de usuarios.', 1;
    END

    UPDATE usuario
    SET activo = 0,
        fecha_actualizacion = GETDATE()
    WHERE id = @id
      AND activo = 1;

    SELECT @@ROWCOUNT AS filas;
END
GO

CREATE OR ALTER PROCEDURE sp_cambiar_password_usuario
    @id INT,
    @password_hash VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE usuario
    SET password = @password_hash,
        fecha_actualizacion = GETDATE()
    WHERE id = @id
      AND activo = 1;

    SELECT @@ROWCOUNT AS filas;
END
GO

CREATE OR ALTER PROCEDURE sp_asignar_rol_usuario
    @usuario_id INT,
    @rol_id INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @creado BIT = 0;
    DECLARE @activo BIT;

    BEGIN TRAN;

    -- UPDLOCK + HOLDLOCK serializa dos asignaciones simultáneas de la
    -- misma pareja, para que no se duplique ni se pise la reactivación.
    SELECT @activo = activo
    FROM rol_usuario WITH (UPDLOCK, HOLDLOCK)
    WHERE usuario_id = @usuario_id
      AND rol_id = @rol_id;

    IF @activo = 1
    BEGIN
        ROLLBACK;
        ;THROW 50000, 'El usuario ya tiene ese rol.', 1;
    END

    IF @activo = 0
    BEGIN
        UPDATE rol_usuario
        SET activo = 1
        WHERE usuario_id = @usuario_id
          AND rol_id = @rol_id;

        SET @creado = 0;
    END
    ELSE
    BEGIN
        INSERT INTO rol_usuario (usuario_id, rol_id, activo)
        VALUES (@usuario_id, @rol_id, 1);

        SET @creado = 1;
    END

    COMMIT;

    SELECT @creado AS creado;
END
GO

CREATE OR ALTER PROCEDURE sp_retirar_rol_usuario
    @usuario_id INT,
    @rol_id INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Solo se comprueba la invariante si la pareja que se retira es la
    -- que sostiene el acceso de administración del último usuario.
    IF EXISTS (
        SELECT 1
        FROM rol_usuario
        WHERE usuario_id = @usuario_id
          AND rol_id = @rol_id
          AND activo = 1
    )
    AND EXISTS (
        SELECT 1
        FROM rol_usuario ru
        JOIN rol r      ON r.id = ru.rol_id   AND r.activo = 1
        JOIN rutarol rr ON rr.rol_id = r.id   AND rr.activo = 1
        JOIN ruta rt    ON rt.id = rr.ruta_id AND rt.activo = 1
        WHERE ru.usuario_id = @usuario_id
          AND ru.rol_id = @rol_id
          AND ru.activo = 1
          AND rt.clave = 'interfaz.usuarios'
    )
    AND NOT EXISTS (
        SELECT 1
        FROM usuario u
        JOIN rol_usuario ru ON ru.usuario_id = u.id AND ru.activo = 1
        JOIN rol r         ON r.id = ru.rol_id      AND r.activo = 1
        JOIN rutarol rr    ON rr.rol_id = r.id      AND rr.activo = 1
        JOIN ruta rt       ON rt.id = rr.ruta_id    AND rt.activo = 1
        WHERE u.activo = 1
          AND rt.clave = 'interfaz.usuarios'
          AND NOT (ru.usuario_id = @usuario_id AND ru.rol_id = @rol_id)
    )
    BEGIN
        ;THROW 50000, 'Debe quedar al menos un usuario activo con acceso a la administración de usuarios.', 1;
    END

    UPDATE rol_usuario
    SET activo = 0
    WHERE usuario_id = @usuario_id
      AND rol_id = @rol_id
      AND activo = 1;

    SELECT @@ROWCOUNT AS filas;
END
GO

-- ============================================================
-- ROLES
-- ============================================================

CREATE OR ALTER PROCEDURE sp_listar_roles
    @limite INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    IF @limite IS NULL SET @limite = 20;

    SELECT COUNT(*) AS total
    FROM rol
    WHERE activo = 1;

    SELECT TOP (@limite)
        r.id,
        r.nombre,
        r.descripcion,
        CONVERT(VARCHAR(10), r.fecha_creacion, 23) AS fechaCreacion,
        (
            SELECT COUNT(DISTINCT ru.usuario_id)
            FROM rol_usuario ru
            JOIN usuario u ON u.id = ru.usuario_id
            WHERE ru.rol_id = r.id
              AND ru.activo = 1
              AND u.activo = 1
        ) AS usuariosActivos
    FROM rol r
    WHERE r.activo = 1
    ORDER BY r.nombre;
END
GO

CREATE OR ALTER PROCEDURE sp_consultar_rol
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.id,
        r.nombre,
        r.descripcion,
        CONVERT(VARCHAR(10), r.fecha_creacion, 23) AS fechaCreacion,
        (
            SELECT COUNT(DISTINCT ru.usuario_id)
            FROM rol_usuario ru
            JOIN usuario u ON u.id = ru.usuario_id
            WHERE ru.rol_id = r.id
              AND ru.activo = 1
              AND u.activo = 1
        ) AS usuariosActivos
    FROM rol r
    WHERE r.id = @id
      AND r.activo = 1;

    SELECT rt.clave, rt.descripcion
    FROM rutarol rr
    JOIN ruta rt ON rt.id = rr.ruta_id
    WHERE rr.rol_id = @id
      AND rr.activo = 1
      AND rt.activo = 1
    ORDER BY rt.clave;
END
GO

CREATE OR ALTER PROCEDURE sp_crear_rol
    @nombre VARCHAR(100),
    @descripcion VARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Un rol nace sin permisos: se configuran con sp_reemplazar_permisos_rol.
    INSERT INTO rol (nombre, descripcion, activo)
    VALUES (@nombre, @descripcion, 1);

    DECLARE @id INT = CAST(SCOPE_IDENTITY() AS INT);
    EXEC sp_consultar_rol @id;
END
GO

CREATE OR ALTER PROCEDURE sp_actualizar_rol
    @id INT,
    @nombre VARCHAR(100),
    @descripcion VARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE rol
    SET nombre = @nombre,
        descripcion = @descripcion
    WHERE id = @id
      AND activo = 1;

    EXEC sp_consultar_rol @id;
END
GO

CREATE OR ALTER PROCEDURE sp_eliminar_rol
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM rol_usuario ru
        JOIN usuario u ON u.id = ru.usuario_id
        WHERE ru.rol_id = @id
          AND ru.activo = 1
          AND u.activo = 1
    )
    BEGIN
        ;THROW 50000, 'No se puede retirar un rol que tiene usuarios activos.', 1;
    END

    -- Con la comprobación anterior este rol no concede nada a nadie; la
    -- invariante se repite para que viva en todos los caminos que retiran
    -- acceso y no dependa de un razonamiento externo.
    IF NOT EXISTS (
        SELECT 1
        FROM usuario u
        JOIN rol_usuario ru ON ru.usuario_id = u.id AND ru.activo = 1
        JOIN rol r         ON r.id = ru.rol_id      AND r.activo = 1
        JOIN rutarol rr    ON rr.rol_id = r.id      AND rr.activo = 1
        JOIN ruta rt       ON rt.id = rr.ruta_id    AND rt.activo = 1
        WHERE u.activo = 1
          AND rt.clave = 'interfaz.usuarios'
    )
    BEGIN
        ;THROW 50000, 'Debe quedar al menos un usuario activo con acceso a la administración de usuarios.', 1;
    END

    UPDATE rol
    SET activo = 0
    WHERE id = @id
      AND activo = 1;

    SELECT @@ROWCOUNT AS filas;
END
GO

CREATE OR ALTER PROCEDURE sp_reemplazar_permisos_rol
    @rol_id INT,
    @claves VARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- 1) Validar todas las claves antes de tocar nada.
    DECLARE @claveMala VARCHAR(100);

    SELECT TOP (1) @claveMala = LTRIM(RTRIM(s.value))
    FROM STRING_SPLIT(@claves, ',') s
    WHERE LTRIM(RTRIM(s.value)) <> ''
      AND NOT EXISTS (
          SELECT 1
          FROM ruta rt
          WHERE rt.clave = LTRIM(RTRIM(s.value))
            AND rt.activo = 1
      );

    IF @claveMala IS NOT NULL
    BEGIN
        DECLARE @mensaje VARCHAR(300) =
            'La ruta ' + @claveMala + ' no existe o no está activa.';
        ;THROW 50000, @mensaje, 1;
    END

    BEGIN TRY
        BEGIN TRAN;

        -- 2) Retirar las que ya no están pedidas.
        UPDATE rr
        SET rr.activo = 0
        FROM rutarol rr
        JOIN ruta rt ON rt.id = rr.ruta_id
        WHERE rr.rol_id = @rol_id
          AND rr.activo = 1
          AND rt.clave NOT IN (
              SELECT LTRIM(RTRIM(s.value))
              FROM STRING_SPLIT(@claves, ',') s
              WHERE LTRIM(RTRIM(s.value)) <> ''
          );

        -- 3) Reactivar las pedidas que estaban retiradas.
        UPDATE rr
        SET rr.activo = 1
        FROM rutarol rr
        JOIN ruta rt ON rt.id = rr.ruta_id
        WHERE rr.rol_id = @rol_id
          AND rr.activo = 0
          AND rt.clave IN (
              SELECT LTRIM(RTRIM(s.value))
              FROM STRING_SPLIT(@claves, ',') s
              WHERE LTRIM(RTRIM(s.value)) <> ''
          );

        -- 4) Insertar las que faltan (las repetidas no duplican: PK).
        INSERT INTO rutarol (rol_id, ruta_id, activo)
        SELECT @rol_id, rt.id, 1
        FROM ruta rt
        WHERE rt.activo = 1
          AND rt.clave IN (
              SELECT LTRIM(RTRIM(s.value))
              FROM STRING_SPLIT(@claves, ',') s
              WHERE LTRIM(RTRIM(s.value)) <> ''
          )
          AND NOT EXISTS (
              SELECT 1
              FROM rutarol rr
              WHERE rr.rol_id = @rol_id
                AND rr.ruta_id = rt.id
          );

        -- 5) Invariante del último administrador, ya con el cambio aplicado.
        IF NOT EXISTS (
            SELECT 1
            FROM usuario u
            JOIN rol_usuario ru ON ru.usuario_id = u.id AND ru.activo = 1
            JOIN rol r         ON r.id = ru.rol_id      AND r.activo = 1
            JOIN rutarol rr    ON rr.rol_id = r.id      AND rr.activo = 1
            JOIN ruta rt       ON rt.id = rr.ruta_id    AND rt.activo = 1
            WHERE u.activo = 1
              AND rt.clave = 'interfaz.usuarios'
        )
        BEGIN
            ;THROW 50000, 'Debe quedar al menos un usuario activo con acceso a la administración de usuarios.', 1;
        END

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH

    -- 6) Devolver las claves activas resultantes.
    SELECT rt.clave, rt.descripcion
    FROM rutarol rr
    JOIN ruta rt ON rt.id = rr.ruta_id
    WHERE rr.rol_id = @rol_id
      AND rr.activo = 1
      AND rt.activo = 1
    ORDER BY rt.clave;
END
GO
