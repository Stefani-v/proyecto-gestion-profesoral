-- ============================================================
-- Base de datos del módulo GESTIÓN PROFESORAL — gestion_profesoral
-- Motor: SQL Server 2016 o superior. Es el ÚNICO motor del proyecto.
--
-- Este script SE DERIVA del que entrega el curso
-- (ProyectosDeAula/db_scripts/sqlserver/gestion_profesoral.ss.sql), con
-- los cambios de la v1, todos aquí:
--
--   1. Las 5 tablas sin clave foránea (las de la v1) se alinean a
--      5_data_model.md: tipos y longitudes (NVARCHAR), programa con
--      fecha_inicio/fecha_cierre/cohortes/graduados y CHECK en tipo,
--      red.idr como IDENTITY con url opcional, linea_investigacion con
--      IDENTITY y descripción larga. La spec manda (Artículo 6).   [C1]
--   2. area_conocimiento.id se conserva VARCHAR(6): son los códigos
--      reales del catálogo ('1A01'), clave natural que asigna quien
--      registra (2_spec.md C2). Arrastra a intereses_futuros y a
--      estudio_ac, que la referencian.                             [C2]
--   3. Todas las tablas llevan 'activo BIT NOT NULL DEFAULT 1': el borrado
--      es LÓGICO (Artículo 4).                                     [C3]
--   4. Se corrigen erratas de digitación de la fuente: 'Cienias Naturales'
--      -> 'Ciencias Naturales' (48 filas), 'Bologia' -> 'Biología',
--      'Coputación' -> 'Computación', 'Investicación' -> 'Investigación',
--      'fira' -> 'fibras', 'reporducción' -> 'reproducción', 'proteinas' ->
--      'proteínas', 'encimas' -> 'enzimas', 'Histora' -> 'Historia' y
--      'visules' -> 'visuales'.                                     [C4]
--
-- Las 21 tablas se crean COMPLETAS aunque la v1 solo use 5: la base es
-- infraestructura dada (Artículo 6).
--
-- Datos: area_conocimiento (218 filas) y, desde la v3, la semilla del
-- control de acceso: 15 rutas, 2 roles, 2 usuarios con hash bcrypt y
-- 28 filas de rutarol. programa NO se siembra aunque el Excel tenga 191
-- filas: el Excel no trae las columnas obligatorias de la spec (nivel,
-- tipo, fecha_inicio, ciudad, facultad). Rellenarlas sería inventar
-- datos. La v1 arranca con su tabla vacía, y su smoke test empieza por
-- el 204 del listado vacío.                                       [C5]
-- ============================================================

USE gestion_profesoral;
GO

-- ============================================================
-- LIMPIEZA (en orden inverso al de creación, por las claves foráneas)
-- ============================================================
IF OBJECT_ID('rutarol', 'U') IS NOT NULL DROP TABLE rutarol;
IF OBJECT_ID('ruta', 'U') IS NOT NULL DROP TABLE ruta;
IF OBJECT_ID('rol_usuario', 'U') IS NOT NULL DROP TABLE rol_usuario;
IF OBJECT_ID('usuario', 'U') IS NOT NULL DROP TABLE usuario;
IF OBJECT_ID('rol', 'U') IS NOT NULL DROP TABLE rol;
IF OBJECT_ID('beca', 'U') IS NOT NULL DROP TABLE beca;
IF OBJECT_ID('apoyo_profesoral', 'U') IS NOT NULL DROP TABLE apoyo_profesoral;
IF OBJECT_ID('estudio_ac', 'U') IS NOT NULL DROP TABLE estudio_ac;
IF OBJECT_ID('red_docente', 'U') IS NOT NULL DROP TABLE red_docente;
IF OBJECT_ID('experiecia', 'U') IS NOT NULL DROP TABLE experiecia;
IF OBJECT_ID('reconocimiento', 'U') IS NOT NULL DROP TABLE reconocimiento;
IF OBJECT_ID('evaluacion_docente', 'U') IS NOT NULL DROP TABLE evaluacion_docente;
IF OBJECT_ID('intereses_futuros', 'U') IS NOT NULL DROP TABLE intereses_futuros;
IF OBJECT_ID('docente_departamento', 'U') IS NOT NULL DROP TABLE docente_departamento;
IF OBJECT_ID('estudios_realizados', 'U') IS NOT NULL DROP TABLE estudios_realizados;
IF OBJECT_ID('docente', 'U') IS NOT NULL DROP TABLE docente;
IF OBJECT_ID('red', 'U') IS NOT NULL DROP TABLE red;
IF OBJECT_ID('programa', 'U') IS NOT NULL DROP TABLE programa;
IF OBJECT_ID('linea_investigacion', 'U') IS NOT NULL DROP TABLE linea_investigacion;
IF OBJECT_ID('termino_clave', 'U') IS NOT NULL DROP TABLE termino_clave;
IF OBJECT_ID('area_conocimiento', 'U') IS NOT NULL DROP TABLE area_conocimiento;
GO

-- ============================================================
-- TABLAS
-- ============================================================

-- Tabla: area_conocimiento
CREATE TABLE area_conocimiento (
    id VARCHAR(6) NOT NULL,
    gran_area NVARCHAR(150) NOT NULL,
    area NVARCHAR(150) NOT NULL,
    disciplina NVARCHAR(150) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (id)
);

-- Tabla: termino_clave
CREATE TABLE termino_clave (
    termino NVARCHAR(150) NOT NULL,
    termino_ingles NVARCHAR(150) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (termino)
);

-- Tabla: linea_investigacion
CREATE TABLE linea_investigacion (
    id INT IDENTITY(1,1) NOT NULL,
    nombre NVARCHAR(200) NOT NULL,
    descripcion NVARCHAR(MAX) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (id)
);

-- Tabla: programa
CREATE TABLE programa (
    id INT IDENTITY(1,1) NOT NULL,
    nombre NVARCHAR(200) NOT NULL,
    tipo NVARCHAR(20) NOT NULL CHECK (tipo IN ('pregrado','especializacion','maestria','doctorado')),
    nivel NVARCHAR(100) NOT NULL,
    fecha_inicio DATE NOT NULL,
    fecha_cierre DATE NULL,
    cohortes INT NOT NULL DEFAULT 0,
    graduados INT NOT NULL DEFAULT 0,
    ciudad NVARCHAR(100) NOT NULL,
    facultad NVARCHAR(150) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (id)
);

-- Tabla: red
CREATE TABLE red (
    idr INT IDENTITY(1,1) NOT NULL,
    nombre NVARCHAR(200) NOT NULL,
    url NVARCHAR(300) NULL,
    pais NVARCHAR(100) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (idr)
);

-- Tabla: docente
CREATE TABLE docente (
    cedula INT NOT NULL,
    nombres VARCHAR(60) NOT NULL,
    apellidos VARCHAR(60) NOT NULL,
    genero VARCHAR(12) NOT NULL,
    cargo VARCHAR(30) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    correo VARCHAR(70) NOT NULL,
    telefono VARCHAR(20) NOT NULL,
    url_cvlac VARCHAR(128) NOT NULL,
    fecha_actualizacion DATE NOT NULL,
    escalafon VARCHAR(45) NOT NULL,
    perfil VARCHAR(MAX) NOT NULL,
    cat_minciencia VARCHAR(45),
    conv_minciencia VARCHAR(45) NOT NULL,
    nacionalidad VARCHAR(45) NOT NULL,
    linea_investigacion_principal INT,
    total_estudios INT NOT NULL DEFAULT 0,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (cedula),
    FOREIGN KEY (linea_investigacion_principal) REFERENCES linea_investigacion(id)
);

-- Tabla: estudios_realizados
CREATE TABLE estudios_realizados (
    id INT IDENTITY(1,1) NOT NULL,
    titulo VARCHAR(45) NOT NULL,
    universidad VARCHAR(50) NOT NULL,
    fecha DATE NOT NULL,
    tipo VARCHAR(45) NOT NULL,
    ciudad VARCHAR(45) NOT NULL,
    docente INT NOT NULL,
    ins_acreditada TINYINT NOT NULL,
    metodologia VARCHAR(45) NOT NULL,
    perfil_egresado VARCHAR(MAX) NOT NULL,
    pais VARCHAR(45) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    FOREIGN KEY (docente) REFERENCES docente(cedula)
);

-- Tabla: docente_departamento
CREATE TABLE docente_departamento (
    docente INT NOT NULL,
    programa INT NOT NULL,
    dedicacion VARCHAR(15) NOT NULL,
    modalidad VARCHAR(45) NOT NULL,
    fecha_ingreso DATE NOT NULL,
    fecha_salida DATE,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (docente, programa),
    FOREIGN KEY (docente) REFERENCES docente(cedula),
    FOREIGN KEY (programa) REFERENCES programa(id)
);

-- Tabla: intereses_futuros
CREATE TABLE intereses_futuros (
    docente INT NOT NULL,
    termino_clave NVARCHAR(150) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (docente, termino_clave),
    FOREIGN KEY (docente) REFERENCES docente(cedula),
    FOREIGN KEY (termino_clave) REFERENCES termino_clave(termino)
);

-- Tabla: evaluacion_docente
CREATE TABLE evaluacion_docente (
    id INT IDENTITY(1,1) NOT NULL,
    calificacion REAL NOT NULL,
    semestre VARCHAR(45) NOT NULL,
    docente INT NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    FOREIGN KEY (docente) REFERENCES docente(cedula)
);

-- Tabla: reconocimiento
CREATE TABLE reconocimiento (
    id INT IDENTITY(1,1) NOT NULL,
    tipo VARCHAR(45) NOT NULL,
    fecha DATE NOT NULL,
    institucion VARCHAR(45) NOT NULL,
    nombre VARCHAR(45) NOT NULL,
    ambito VARCHAR(45) NOT NULL,
    docente INT NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    FOREIGN KEY (docente) REFERENCES docente(cedula)
);

-- Tabla: experiecia
CREATE TABLE experiecia (
    id INT IDENTITY(1,1) NOT NULL,
    nombre_cargo VARCHAR(45) NOT NULL,
    institucion VARCHAR(45) NOT NULL,
    tipo VARCHAR(45) NOT NULL,
    fecha_inicio DATE NOT NULL,
    fecha_fin DATE,
    docente INT NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    FOREIGN KEY (docente) REFERENCES docente(cedula)
);

-- Tabla: red_docente
CREATE TABLE red_docente (
    red INT NOT NULL,
    docente INT NOT NULL,
    fecha_inicio DATE NOT NULL,
    fecha_fin DATE,
    act_destacadas VARCHAR(MAX) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (red, docente),
    FOREIGN KEY (red) REFERENCES red(idr),
    FOREIGN KEY (docente) REFERENCES docente(cedula)
);

-- Tabla: estudio_ac
CREATE TABLE estudio_ac (
    estudio INT NOT NULL,
    area_conocimiento VARCHAR(6) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (estudio, area_conocimiento),
    FOREIGN KEY (estudio) REFERENCES estudios_realizados(id),
    FOREIGN KEY (area_conocimiento) REFERENCES area_conocimiento(id)
);

-- Tabla: apoyo_profesoral
CREATE TABLE apoyo_profesoral (
    estudios INT NOT NULL,
    con_apoyo TINYINT NOT NULL,
    institucion VARCHAR(45) NOT NULL,
    tipo VARCHAR(45) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (estudios),
    FOREIGN KEY (estudios) REFERENCES estudios_realizados(id)
);

-- Tabla: beca
CREATE TABLE beca (
    estudios INT NOT NULL,
    tipo VARCHAR(45) NOT NULL,
    institucion VARCHAR(80) NOT NULL,
    fecha_inicio DATE NOT NULL,
    fecha_fin DATE,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (estudios),
    FOREIGN KEY (estudios) REFERENCES estudios_realizados(id)
);

-- Tabla: rol
CREATE TABLE rol (
    id INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    descripcion VARCHAR(MAX),
    activo BIT DEFAULT 1,
    fecha_creacion DATETIME DEFAULT GETDATE()
);

-- Tabla: ruta (v3)
-- Catálogo de interfaces protegibles. Es el permiso: 'interfaz.docentes'.
-- Se siembra por script y solo se lee por API (2_spec.md C12).
CREATE TABLE ruta (
    id INT IDENTITY(1,1) NOT NULL,
    clave VARCHAR(100) NOT NULL UNIQUE,
    descripcion VARCHAR(200) NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (id)
);

-- Tabla: usuario
CREATE TABLE usuario (
    id INT IDENTITY(1,1) PRIMARY KEY,
    username VARCHAR(100) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    nombre_completo VARCHAR(200),
    activo BIT DEFAULT 1,
    fecha_creacion DATETIME DEFAULT GETDATE(),
    fecha_actualizacion DATETIME DEFAULT GETDATE()
);

-- Tabla: rol_usuario
-- 'activo' entra en la v3: quitar un rol es lógico y reasignarlo lo
-- reactiva (2_spec.md C8).
CREATE TABLE rol_usuario (
    usuario_id INT NOT NULL,
    rol_id INT NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (usuario_id, rol_id),
    FOREIGN KEY (usuario_id) REFERENCES usuario(id) ON DELETE CASCADE,
    FOREIGN KEY (rol_id) REFERENCES rol(id) ON DELETE CASCADE
);

-- Tabla: rutarol (v3)
-- Puente rol ↔ permiso, también con borrado lógico. Sin ON DELETE CASCADE:
-- la v3 no borra filas físicamente (Artículo 4).
CREATE TABLE rutarol (
    rol_id INT NOT NULL,
    ruta_id INT NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (rol_id, ruta_id),
    FOREIGN KEY (rol_id) REFERENCES rol(id),
    FOREIGN KEY (ruta_id) REFERENCES ruta(id)
);
GO

-- ============================================================
-- DATOS DE REFERENCIA
-- ============================================================

-- area_conocimiento: 218 filas del catálogo institucional
INSERT INTO area_conocimiento (id, gran_area, area, disciplina) VALUES
    ('1A01', 'Ciencias Naturales', 'Matemáticas', 'Matemáticas puras'),
    ('1A02', 'Ciencias Naturales', 'Matemáticas', 'Matemáticas aplicadas'),
    ('1A03', 'Ciencias Naturales', 'Matemáticas', 'Estadística y probabilidades (investigación en metodologías)'),
    ('1B01', 'Ciencias Naturales', 'Computación y ciencias de la información', 'Ciencias de la Computación'),
    ('1B02', 'Ciencias Naturales', 'Computación y ciencias de la información', 'Ciencias de la Información y bioinformática (hardware en 2.B y aspectos sociales en 5.8)'),
    ('1C01', 'Ciencias Naturales', 'Ciencias físicas', 'Física Atómica, molecular y química'),
    ('1C02', 'Ciencias Naturales', 'Ciencias físicas', 'Física de la materia'),
    ('1C03', 'Ciencias Naturales', 'Ciencias físicas', 'Física de partículas y campos'),
    ('1C04', 'Ciencias Naturales', 'Ciencias físicas', 'Física nuclear'),
    ('1C05', 'Ciencias Naturales', 'Ciencias físicas', 'Física de plasmas y fluidos'),
    ('1C06', 'Ciencias Naturales', 'Ciencias físicas', 'Óptica'),
    ('1C07', 'Ciencias Naturales', 'Ciencias físicas', 'Acústica'),
    ('1C08', 'Ciencias Naturales', 'Ciencias físicas', 'Astronomía'),
    ('1D01', 'Ciencias Naturales', 'Ciencias químicas', 'Química orgánica'),
    ('1D02', 'Ciencias Naturales', 'Ciencias químicas', 'Química inorgánica y nuclear'),
    ('1D03', 'Ciencias Naturales', 'Ciencias químicas', 'Química física'),
    ('1D04', 'Ciencias Naturales', 'Ciencias químicas', 'Ciencia de los polímeros'),
    ('1D05', 'Ciencias Naturales', 'Ciencias químicas', 'Electroquímica'),
    ('1D06', 'Ciencias Naturales', 'Ciencias químicas', 'Química de los coloides'),
    ('1D07', 'Ciencias Naturales', 'Ciencias químicas', 'Química analítica'),
    ('1E01', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Geociencias (multidisciplinario)'),
    ('1E02', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Mineralogía'),
    ('1E03', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Paleontología'),
    ('1E04', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Geoquímica y geofísica'),
    ('1E05', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Geografía Física'),
    ('1E06', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Geología'),
    ('1E07', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Vulcanología'),
    ('1E08', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Ciencias del medio ambiente (aspectos sociales en 5.G)'),
    ('1E09', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Meteorología y ciencias atmosféricas'),
    ('1E10', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Investigación del clima.'),
    ('1E11', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Oceanografía, hidrología y recursos del agua'),
    ('1F01', 'Ciencias Naturales', 'Ciencias biológicas', 'Biología celular y microbiología'),
    ('1F02', 'Ciencias Naturales', 'Ciencias biológicas', 'Virología'),
    ('1F03', 'Ciencias Naturales', 'Ciencias biológicas', 'Bioquímica y biología molecular'),
    ('1F04', 'Ciencias Naturales', 'Ciencias biológicas', 'Métodos de investigación en bioquímica'),
    ('1F05', 'Ciencias Naturales', 'Ciencias biológicas', 'Micología'),
    ('1F06', 'Ciencias Naturales', 'Ciencias biológicas', 'Biofísica'),
    ('1F07', 'Ciencias Naturales', 'Ciencias biológicas', 'Genética y herencia (aspectos médicos en 3)'),
    ('1F08', 'Ciencias Naturales', 'Ciencias biológicas', 'Biología reproductiva (aspectos médicos en 3)'),
    ('1F09', 'Ciencias Naturales', 'Ciencias biológicas', 'Biología del desarrollo'),
    ('1F10', 'Ciencias Naturales', 'Ciencias biológicas', 'Botánica y ciencias de las plantas'),
    ('1F11', 'Ciencias Naturales', 'Ciencias biológicas', 'Zoología, Ornitología, Entomología, ciencias biológicas del comportamiento'),
    ('1F12', 'Ciencias Naturales', 'Ciencias biológicas', 'Biología marina del agua'),
    ('1F13', 'Ciencias Naturales', 'Ciencias biológicas', 'Ecología'),
    ('1F14', 'Ciencias Naturales', 'Ciencias biológicas', 'Conservación de la biodiversidad'),
    ('1F15', 'Ciencias Naturales', 'Ciencias biológicas', 'Biología (Teórica, matemática, criobiología, evolutiva…)'),
    ('1F16', 'Ciencias Naturales', 'Ciencias biológicas', 'Otras Biologías'),
    ('1G01', 'Ciencias Naturales', 'Otras ciencias naturales', 'Otras ciencias naturales'),
    ('2A01', 'Ingeniería y Tecnología', 'Ingeniería civil', 'Ingeniería civil'),
    ('2A02', 'Ingeniería y Tecnología', 'Ingeniería civil', 'Ingeniería arquitectónica'),
    ('2A03', 'Ingeniería y Tecnología', 'Ingeniería civil', 'Ingeniería de la construcción'),
    ('2A04', 'Ingeniería y Tecnología', 'Ingeniería civil', 'Ingeniería estructural y municipal'),
    ('2A05', 'Ingeniería y Tecnología', 'Ingeniería civil', 'Ingeniería del transporte'),
    ('2B01', 'Ingeniería y Tecnología', 'Ingenierías Eléctrica, Electrónica e Informática', 'Ingeniería eléctrica y electrónica'),
    ('2B02', 'Ingeniería y Tecnología', 'Ingenierías Eléctrica, Electrónica e Informática', 'Robótica y control automático'),
    ('2B03', 'Ingeniería y Tecnología', 'Ingenierías Eléctrica, Electrónica e Informática', 'Automatización y sistemas de control'),
    ('2B04', 'Ingeniería y Tecnología', 'Ingenierías Eléctrica, Electrónica e Informática', 'Ingeniería de sistemas y comunicaciones'),
    ('2B05', 'Ingeniería y Tecnología', 'Ingenierías Eléctrica, Electrónica e Informática', 'Telecomunicaciones'),
    ('2B06', 'Ingeniería y Tecnología', 'Ingenierías Eléctrica, Electrónica e Informática', 'Hardware y arquitectura de computadores'),
    ('2C01', 'Ingeniería y Tecnología', 'Ingeniería Mecánica', 'Ingeniería mecánica'),
    ('2C02', 'Ingeniería y Tecnología', 'Ingeniería Mecánica', 'Mecánica aplicada'),
    ('2C03', 'Ingeniería y Tecnología', 'Ingeniería Mecánica', 'Termodinámica'),
    ('2C04', 'Ingeniería y Tecnología', 'Ingeniería Mecánica', 'Ingeniería aeroespacial'),
    ('2C05', 'Ingeniería y Tecnología', 'Ingeniería Mecánica', 'Ingeniería nuclear (física nuclear en 1.C)'),
    ('2C06', 'Ingeniería y Tecnología', 'Ingeniería Mecánica', 'Ingeniería de audio'),
    ('2D01', 'Ingeniería y Tecnología', 'Ingeniería Química', 'Ingeniería química (plantas y productos)'),
    ('2D02', 'Ingeniería y Tecnología', 'Ingeniería Química', 'Ingeniería de procesos'),
    ('2E01', 'Ingeniería y Tecnología', 'Ingeniería de los Materiales', 'Ingeniería mecánica'),
    ('2E02', 'Ingeniería y Tecnología', 'Ingeniería de los Materiales', 'Cerámicos'),
    ('2E03', 'Ingeniería y Tecnología', 'Ingeniería de los Materiales', 'Recubrimientos y películas'),
    ('2E04', 'Ingeniería y Tecnología', 'Ingeniería de los Materiales', 'Compuestos (laminados, plásticos reforzados, fibras sintéticas y naturales, e ECA.)'),
    ('2E05', 'Ingeniería y Tecnología', 'Ingeniería de los Materiales', 'Papel y madera'),
    ('2E06', 'Ingeniería y Tecnología', 'Ingeniería de los Materiales', 'Textiles (Nanomateriales en 2.J y biomateriales en 2.I)'),
    ('2F01', 'Ingeniería y Tecnología', 'Ingeniería Médica', 'Ingeniería médica'),
    ('2F02', 'Ingeniería y Tecnología', 'Ingeniería Médica', 'Tecnología médica de laboratorio (análisis de muestras, tecnologías para el diagnóstico)'),
    ('2G01', 'Ingeniería y Tecnología', 'Ingeniería Ambiental', 'Ingeniería ambiental y geológica'),
    ('2G02', 'Ingeniería y Tecnología', 'Ingeniería Ambiental', 'Geotécnicas'),
    ('2G03', 'Ingeniería y Tecnología', 'Ingeniería Ambiental', 'Ingeniería del petróleo (combustibles, aceites), energía y combustibles'),
    ('2G04', 'Ingeniería y Tecnología', 'Ingeniería Ambiental', 'Sensores remotos'),
    ('2G05', 'Ingeniería y Tecnología', 'Ingeniería Ambiental', 'Mineria y procesamiento de minerales'),
    ('2G06', 'Ingeniería y Tecnología', 'Ingeniería Ambiental', 'Ingeniería marina, naves'),
    ('2G07', 'Ingeniería y Tecnología', 'Ingeniería Ambiental', 'Ingeniería oceanográfica'),
    ('2H01', 'Ingeniería y Tecnología', 'Biotecnología Ambiental', 'Biotecnología industrial'),
    ('2H02', 'Ingeniería y Tecnología', 'Biotecnología Ambiental', 'Bioremediación, biotecnología para el diagnóstico (Chips ADN y biosensores) en manejo ambiental'),
    ('2H03', 'Ingeniería y Tecnología', 'Biotecnología Ambiental', 'Ética relacionada con biotecnología ambiental'),
    ('2I01', 'Ingeniería y Tecnología', 'Biotecnología Industrial', 'Biotecnología industrial'),
    ('2I02', 'Ingeniería y Tecnología', 'Biotecnología Industrial', 'Tecnologías de bioprocesamiento, biocatálisis, fermentación'),
    ('2I03', 'Ingeniería y Tecnología', 'Biotecnología Industrial', 'Bioproductos (productos que se manufacturan usando biotecnología)'),
    ('2J01', 'Ingeniería y Tecnología', 'Nanotecnología', 'Nanomateriales (producción y propiedades)'),
    ('2J02', 'Ingeniería y Tecnología', 'Nanotecnología', 'Nanoprocesos (aplicaciones a nanoescala) (biomateriales en 2.I)'),
    ('2K01', 'Ingeniería y Tecnología', 'Otras Ingenierías y tecnologías', 'Alimentos y bebidas'),
    ('2K02', 'Ingeniería y Tecnología', 'Otras Ingenierías y tecnologías', 'Otras ingenierías y tecnologías'),
    ('2K03', 'Ingeniería y Tecnología', 'Otras Ingenierías y tecnologías', 'Ingeniería de producción'),
    ('2K04', 'Ingeniería y Tecnología', 'Otras Ingenierías y tecnologías', 'Ingeniería Industrial'),
    ('3A01', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Anatomía y morfología (ciencias vegetales en 1.F)'),
    ('3A02', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Genética humana'),
    ('3A03', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Inmunología'),
    ('3A04', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Neurociencias'),
    ('3A05', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Farmacología y farmacia'),
    ('3A06', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Medicina química'),
    ('3A07', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Toxicología'),
    ('3A08', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Fisiología (incluye citología)'),
    ('3A09', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Patología'),
    ('3B01', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Andrología'),
    ('3B02', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Obstetricia y ginecología'),
    ('3B03', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Pediatría'),
    ('3B04', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Cardiovascular'),
    ('3B05', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Vascular periférico'),
    ('3B06', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Hematología'),
    ('3B07', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Respiratoria'),
    ('3B08', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Cuidado crítico y de emergencia'),
    ('3B09', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Anestesiología'),
    ('3B10', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Ortopédica'),
    ('3B11', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Cirugía'),
    ('3B12', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Radiología, medicina nuclear y de imágenes'),
    ('3B13', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Trasplantes'),
    ('3B14', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Odontología, cirugía oral y medicina oral'),
    ('3B15', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Dermatología y enfermedades venéreas'),
    ('3B16', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Alergias'),
    ('3B17', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Reumatología'),
    ('3B18', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Endocrinología y metabolismo (incluye diabetes y trastornos hormonales)'),
    ('3B19', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Gastroenterología y hepatología'),
    ('3B20', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Urología y nefrología'),
    ('3B21', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Oncología'),
    ('3B22', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Oftalmología'),
    ('3B23', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Otorrinolaringología'),
    ('3B24', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Psiquiatría'),
    ('3B25', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Neurología clínica'),
    ('3B26', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Geriatría'),
    ('3B27', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Medicina general e interna'),
    ('3B28', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Otros temas de medicina clínica'),
    ('3B29', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Medicina complementaria (sistemas alternativos)'),
    ('3C01', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Ciencias del cuidado de la salud y servicios (administración de hospitales y financiamiento)'),
    ('3C02', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Políticas de salud y servicios'),
    ('3C03', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Enfermería'),
    ('3C04', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Nutrición y dietas'),
    ('3C05', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Salud pública'),
    ('3C06', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Medicina tropical'),
    ('3C07', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Parasitología'),
    ('3C08', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'enfermedades infecciosas'),
    ('3C09', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Epidemiología'),
    ('3C10', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Salud ocupacional'),
    ('3C11', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Ciencias del deporte'),
    ('3C12', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Ciencias socio biomédicas (planificación familiar, salud sexual, efectos políticos y sociales de la investigación biomédica)'),
    ('3C13', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Ética'),
    ('3C14', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Abuso de sustancias'),
    ('3D01', 'Ciencias Médicas y de la Salud', 'Biotecnología en Salud', 'Biotecnología relacionada con la salud'),
    ('3D02', 'Ciencias Médicas y de la Salud', 'Biotecnología en Salud', 'Tecnologías para la manipulación de células, tejidos, órganos o el organismo (reproducción asistida)'),
    ('3D03', 'Ciencias Médicas y de la Salud', 'Biotecnología en Salud', 'Tecnología para la identificación y funcionamiento del ADN, proteínas y enzimas y cómo influencian la enfermedad'),
    ('3D04', 'Ciencias Médicas y de la Salud', 'Biotecnología en Salud', 'Biomateriales (relacionados con implantes, dispositivos, sensores)'),
    ('3D05', 'Ciencias Médicas y de la Salud', 'Biotecnología en Salud', 'Ética relacionada con la biomedicina.'),
    ('3E01', 'Ciencias Médicas y de la Salud', 'Otras Ciencias Médicas', 'Forénsicas'),
    ('3E02', 'Ciencias Médicas y de la Salud', 'Otras Ciencias Médicas', 'Otras ciencias médicas'),
    ('3E03', 'Ciencias Médicas y de la Salud', 'Otras Ciencias Médicas', 'Fonoaudiología'),
    ('4A01', 'Ciencias Agrícolas', 'Agricultura, Silvicultura y Pesca', 'Agricultura'),
    ('4A02', 'Ciencias Agrícolas', 'Agricultura, Silvicultura y Pesca', 'Forestal'),
    ('4A03', 'Ciencias Agrícolas', 'Agricultura, Silvicultura y Pesca', 'Pesca'),
    ('4A04', 'Ciencias Agrícolas', 'Agricultura, Silvicultura y Pesca', 'Ciencias del suelo'),
    ('4A05', 'Ciencias Agrícolas', 'Agricultura, Silvicultura y Pesca', 'Horticultura y viticultura'),
    ('4A06', 'Ciencias Agrícolas', 'Agricultura, Silvicultura y Pesca', 'Agronomía'),
    ('4A07', 'Ciencias Agrícolas', 'Agricultura, Silvicultura y Pesca', 'Protección y nutrición de las plantas'),
    ('4B01', 'Ciencias Agrícolas', 'Ciencias animales y lechería', 'Ciencias animales y lechería'),
    ('4B02', 'Ciencias Agrícolas', 'Ciencias animales y lechería', 'Crías y mascotas'),
    ('4C01', 'Ciencias Agrícolas', 'Ciencias Veterinarias', 'Ciencias Veterinarias'),
    ('4D01', 'Ciencias Agrícolas', 'Biotecnología Agrícola', 'Biotecnología agrícola y de alimentos'),
    ('4D02', 'Ciencias Agrícolas', 'Biotecnología Agrícola', 'Tecnología MG, clonamiento de ganado, selección asistida, diagnóstico'),
    ('4D03', 'Ciencias Agrícolas', 'Biotecnología Agrícola', 'Ética relacionada a la biotecnología agrícola'),
    ('4E01', 'Ciencias Agrícolas', 'Otras Ciencias Agrícolas', 'Otras ciencias Agrícolas'),
    ('5A01', 'Ciencias Sociales', 'Psicología', 'Psicología (incluye relaciones hombre-máquina)'),
    ('5A02', 'Ciencias Sociales', 'Psicología', 'Psicología (incluye terapias de aprendizaje, habla, visual y otras discapacidades físicas y mentales'),
    ('5B01', 'Ciencias Sociales', 'Economía y Negocios', 'Economía'),
    ('5B02', 'Ciencias Sociales', 'Economía y Negocios', 'Econometría'),
    ('5B03', 'Ciencias Sociales', 'Economía y Negocios', 'Relaciones Industriales'),
    ('5B04', 'Ciencias Sociales', 'Economía y Negocios', 'Negocios y Management'),
    ('5C01', 'Ciencias Sociales', 'Ciencias de la Educación', 'Educación general (incluye capacitación, pedagogía)'),
    ('5C02', 'Ciencias Sociales', 'Ciencias de la Educación', 'Educación especial (para estudios dotados y aquellos con dificultades del aprendizaje)'),
    ('5D01', 'Ciencias Sociales', 'Sociología', 'Sociología'),
    ('5D02', 'Ciencias Sociales', 'Sociología', 'Demografía'),
    ('5D03', 'Ciencias Sociales', 'Sociología', 'Antropología'),
    ('5D04', 'Ciencias Sociales', 'Sociología', 'Etnografía'),
    ('5D05', 'Ciencias Sociales', 'Sociología', 'Temas especiales (Estudios de género, Temas sociales, Estudios de la familia, Trabajo social)'),
    ('5E01', 'Ciencias Sociales', 'Derecho', 'Derecho'),
    ('5E02', 'Ciencias Sociales', 'Derecho', 'Penal'),
    ('5F01', 'Ciencias Sociales', 'Ciencias Políticas', 'Ciencias Políticas'),
    ('5F02', 'Ciencias Sociales', 'Ciencias Políticas', 'Administración Pública'),
    ('5F03', 'Ciencias Sociales', 'Ciencias Políticas', 'teoría organizacional'),
    ('5G01', 'Ciencias Sociales', 'Geografía Social y Económica', 'Ciencias ambientales'),
    ('5G02', 'Ciencias Sociales', 'Geografía Social y Económica', 'Geografía económica y cultural'),
    ('5G03', 'Ciencias Sociales', 'Geografía Social y Económica', 'Estudios urbanos (planificación y desarrollo)'),
    ('5G04', 'Ciencias Sociales', 'Geografía Social y Económica', 'Planificación del transporte y aspectos sociales del transporte'),
    ('5H01', 'Ciencias Sociales', 'Periodismo y Comunicaciones', 'Periodismo'),
    ('5H02', 'Ciencias Sociales', 'Periodismo y Comunicaciones', 'Ciencias de la Información (aspectos sociales)'),
    ('5H03', 'Ciencias Sociales', 'Periodismo y Comunicaciones', 'Bibliotecología'),
    ('5H04', 'Ciencias Sociales', 'Periodismo y Comunicaciones', 'Medios y comunicación social'),
    ('5I01', 'Ciencias Sociales', 'Otras Ciencias Sociales', 'Ciencias Sociales, interdisciplinaria'),
    ('5I02', 'Ciencias Sociales', 'Otras Ciencias Sociales', 'Otras Ciencias Sociales'),
    ('6A01', 'Humanidades', 'Historia y Arqueología', 'Historia (historia de la ciencia y tecnología en 6C)'),
    ('6A02', 'Humanidades', 'Historia y Arqueología', 'Arqueología'),
    ('6A03', 'Humanidades', 'Historia y Arqueología', 'Historia de Colombia'),
    ('6B01', 'Humanidades', 'Idiomas y Literatura', 'Estudios generales del lenguaje'),
    ('6B02', 'Humanidades', 'Idiomas y Literatura', 'Idiomas específicos'),
    ('6B03', 'Humanidades', 'Idiomas y Literatura', 'Estudios literarios'),
    ('6B04', 'Humanidades', 'Idiomas y Literatura', 'Teoría literaria'),
    ('6B05', 'Humanidades', 'Idiomas y Literatura', 'Literatura específica'),
    ('6B06', 'Humanidades', 'Idiomas y Literatura', 'Lingüística'),
    ('6C01', 'Humanidades', 'Otras historias', 'Historia de la Ciencia y la Tecnología'),
    ('6C02', 'Humanidades', 'Otras historias', 'Otras historias especializadas (Se incluye Historia del Arte)'),
    ('6D01', 'Humanidades', 'Arte', 'Artes plásticas y visuales'),
    ('6D02', 'Humanidades', 'Arte', 'Música y musicología'),
    ('6D03', 'Humanidades', 'Arte', 'Danza o Artes danzarías'),
    ('6D04', 'Humanidades', 'Arte', 'Teatro, dramaturgia o Artes escénicas'),
    ('6D05', 'Humanidades', 'Arte', 'Otras artes'),
    ('6D06', 'Humanidades', 'Arte', 'Artes audiovisuales'),
    ('6D07', 'Humanidades', 'Arte', 'Arquitectura y urbanismo'),
    ('6D08', 'Humanidades', 'Arte', 'Diseño'),
    ('6E01', 'Humanidades', 'Otras Humanidades', 'Otras humanidades (Se incluye Estudios del folclor)'),
    ('6E02', 'Humanidades', 'Otras Humanidades', 'Filosofía'),
    ('6E03', 'Humanidades', 'Otras Humanidades', 'Teología');
GO

-- TODO: reemplazar por la carga completa del Excel institucional
-- (D-v1-7): aquí iría el INSERT real de las 191 filas de `programa`
-- del catálogo institucional (Mapa_conocimiento/), que no fue provisto
-- en este ejercicio. La v1 arranca con `programa` vacía de propósito.

-- ============================================================
-- SEMILLA DE CONTROL DE ACCESO (v3)
-- ============================================================
-- Los hashes son bcrypt (costo 11) de las claves de demostración:
--   admin  / Admin123!
--   gestor / Gestor123!
-- Los hashes son distintos aunque las claves fueran iguales: el salt es
-- por fila. Las claves en claro no existen en la base (2_spec.md C3).

INSERT INTO rol (nombre, descripcion, activo) VALUES
    ('administrador', 'Acceso completo al sistema', 1),
    ('gestor', 'Gestión académica sin administración de acceso', 1);

INSERT INTO ruta (clave, descripcion, activo) VALUES
    ('interfaz.areas-conocimiento', 'Catálogo de áreas de conocimiento', 1),
    ('interfaz.terminos-clave', 'Catálogo de términos clave', 1),
    ('interfaz.lineas-investigacion', 'Catálogo de líneas de investigación', 1),
    ('interfaz.programas', 'Catálogo de programas académicos', 1),
    ('interfaz.redes', 'Catálogo de redes académicas', 1),
    ('interfaz.docentes', 'Docentes y su detalle', 1),
    ('interfaz.vinculaciones-docente', 'Vinculaciones docente-programa', 1),
    ('interfaz.intereses-futuros', 'Intereses futuros del docente', 1),
    ('interfaz.evaluaciones-docente', 'Evaluaciones del docente', 1),
    ('interfaz.reconocimientos', 'Reconocimientos del docente', 1),
    ('interfaz.experiencias', 'Experiencias del docente', 1),
    ('interfaz.redes-docente', 'Redes del docente', 1),
    ('interfaz.estudios-realizados', 'Estudios, apoyos, becas y áreas del estudio', 1),
    ('interfaz.usuarios', 'Administración de usuarios y sus roles', 1),
    ('interfaz.roles', 'Administración de roles y sus permisos', 1);

INSERT INTO usuario (username, password, email, nombre_completo, activo) VALUES
    ('admin',
     '$2b$11$1NlhiE.XGOxQuP3pcNrKxuHjwPCYTMuSHOBXx/z7IqBHzRv9ztApa',
     'admin@universidad.edu.co', 'Administrador del sistema', 1),
    ('gestor',
     '$2b$11$UYoJgtIAGki45OAcHzn4zeSxRappoQq.R/BsGjWQA5eJ8RdnlA6JO',
     'gestor@universidad.edu.co', 'Gestor académico', 1);

INSERT INTO rol_usuario (usuario_id, rol_id, activo)
SELECT u.id, r.id, 1
FROM (VALUES ('admin', 'administrador'), ('gestor', 'gestor')) AS v(username, rol)
JOIN usuario u ON u.username = v.username
JOIN rol r ON r.nombre = v.rol;

-- administrador: las 15 rutas
INSERT INTO rutarol (rol_id, ruta_id, activo)
SELECT r.id, rt.id, 1
FROM rol r
CROSS JOIN ruta rt
WHERE r.nombre = 'administrador';

-- gestor: 13 rutas (todas menos usuarios y roles) → 15 + 13 = 28 filas
INSERT INTO rutarol (rol_id, ruta_id, activo)
SELECT r.id, rt.id, 1
FROM rol r
CROSS JOIN ruta rt
WHERE r.nombre = 'gestor'
  AND rt.clave NOT IN ('interfaz.usuarios', 'interfaz.roles');
GO

-- ============================================================
-- Conteos esperados:
--   area_conocimiento          218 filas
--   programa                     0 filas (la v1 arranca con la tabla vacía)
--   ruta                        15 filas
--   rol                          2 filas
--   usuario                      2 filas
--   rol_usuario                  2 filas
--   rutarol                     28 filas
--   todas las demás              0 filas
-- ============================================================
