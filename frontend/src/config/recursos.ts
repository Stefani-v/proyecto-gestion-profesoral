import type { DefinicionRecurso } from "../modelos/recurso";

export interface CampoConfig {
  nombre: string;
  etiqueta: string;
  tipo: "text" | "number" | "select";
  relacion?: string;
}

export interface RecursoConfig {
  titulo: string;
  rutaApi: string;
  campos: CampoConfig[];
}

export const recursosConfig: Record<string, RecursoConfig> = {
  docente: {
    titulo: "Gestión de Docentes",
    rutaApi: "docentes",
    campos: [
      { nombre: "cedula", etiqueta: "Cédula", tipo: "number" },
      { nombre: "nombres", etiqueta: "Nombres", tipo: "text" },
      { nombre: "apellidos", etiqueta: "Apellidos", tipo: "text" },
      { nombre: "correo", etiqueta: "Correo", tipo: "text" },
      { nombre: "telefono", etiqueta: "Teléfono", tipo: "text" },
      { nombre: "cargo", etiqueta: "Cargo", tipo: "text" },
      { nombre: "genero", etiqueta: "Género", tipo: "text" },
      { nombre: "escalafon", etiqueta: "Escalafón", tipo: "text" },
      { nombre: "nacionalidad", etiqueta: "Nacionalidad", tipo: "text" },
      { nombre: "fechaNacimiento", etiqueta: "Fecha Nacimiento", tipo: "text" },
      { nombre: "urlCvlac", etiqueta: "URL CVLAC", tipo: "text" },
      { nombre: "perfil", etiqueta: "Perfil", tipo: "text" },
      { nombre: "convMinciencia", etiqueta: "Conv. Minciencia", tipo: "text" },
      { nombre: "catMinciencia", etiqueta: "Cat. Minciencia", tipo: "text" },
      { nombre: "lineaInvestigacionPrincipal", etiqueta: "Línea Inv. Principal", tipo: "number" },
      { nombre: "totalEstudios", etiqueta: "Total Estudios", tipo: "number" },
      { nombre: "activo", etiqueta: "Activo", tipo: "text" }
    ]
  },
  vinculaciones_docente: {
    titulo: "Vinculaciones Docente-Programa",
    rutaApi: "vinculaciones-docente",
    campos: [
      { nombre: "docente", etiqueta: "Docente (Cédula)", tipo: "number" },
      { nombre: "programa", etiqueta: "Programa", tipo: "number" },
      { nombre: "dedicacion", etiqueta: "Dedicación", tipo: "text" },
      { nombre: "modalidad", etiqueta: "Modalidad", tipo: "text" },
      { nombre: "fechaIngreso", etiqueta: "Fecha Ingreso", tipo: "text" },
      { nombre: "fechaSalida", etiqueta: "Fecha Salida", tipo: "text" },
      { nombre: "activo", etiqueta: "Activo", tipo: "text" }
    ]
  },
  intereses_futuros: {
    titulo: "Intereses Futuros",
    rutaApi: "intereses-futuros",
    campos: [
      { nombre: "docente", etiqueta: "Docente (Cédula)", tipo: "number" },
      { nombre: "terminoClave", etiqueta: "Término Clave", tipo: "text" },
      { nombre: "activo", etiqueta: "Activo", tipo: "text" }
    ]
  },
  evaluaciones_docente: {
    titulo: "Evaluaciones Docente",
    rutaApi: "evaluaciones-docente",
    campos: [
      { nombre: "id", etiqueta: "ID", tipo: "number" },
      { nombre: "calificacion", etiqueta: "Calificación", tipo: "number" },
      { nombre: "semestre", etiqueta: "Semestre", tipo: "text" },
      { nombre: "docente", etiqueta: "Docente (Cédula)", tipo: "number" },
      { nombre: "activo", etiqueta: "Activo", tipo: "text" }
    ]
  },
  reconocimientos: {
    titulo: "Reconocimientos",
    rutaApi: "reconocimientos",
    campos: [
      { nombre: "id", etiqueta: "ID", tipo: "number" },
      { nombre: "tipo", etiqueta: "Tipo", tipo: "text" },
      { nombre: "fecha", etiqueta: "Fecha", tipo: "text" },
      { nombre: "institucion", etiqueta: "Institución", tipo: "text" },
      { nombre: "nombre", etiqueta: "Nombre", tipo: "text" },
      { nombre: "ambito", etiqueta: "Ámbito", tipo: "text" },
      { nombre: "docente", etiqueta: "Docente (Cédula)", tipo: "number" },
      { nombre: "activo", etiqueta: "Activo", tipo: "text" }
    ]
  },
  experiencias: {
    titulo: "Experiencias",
    rutaApi: "experiencias",
    campos: [
      { nombre: "id", etiqueta: "ID", tipo: "number" },
      { nombre: "nombreCargo", etiqueta: "Nombre Cargo", tipo: "text" },
      { nombre: "institucion", etiqueta: "Institución", tipo: "text" },
      { nombre: "tipo", etiqueta: "Tipo", tipo: "text" },
      { nombre: "fechaInicio", etiqueta: "Fecha Inicio", tipo: "text" },
      { nombre: "fechaFin", etiqueta: "Fecha Fin", tipo: "text" },
      { nombre: "docente", etiqueta: "Docente (Cédula)", tipo: "number" },
      { nombre: "activo", etiqueta: "Activo", tipo: "text" }
    ]
  },
  redes_docente: {
    titulo: "Redes Docente",
    rutaApi: "redes-docente",
    campos: [
      { nombre: "red", etiqueta: "Red", tipo: "number" },
      { nombre: "docente", etiqueta: "Docente (Cédula)", tipo: "number" },
      { nombre: "fechaInicio", etiqueta: "Fecha Inicio", tipo: "text" },
      { nombre: "fechaFin", etiqueta: "Fecha Fin", tipo: "text" },
      { nombre: "actDestacadas", etiqueta: "Actividades Destacadas", tipo: "text" },
      { nombre: "activo", etiqueta: "Activo", tipo: "text" }
    ]
  }
};

const mapaCampos: Record<string, any[]> = {
  docentes: [
    { nombre: "cedula", etiqueta: "Cédula", tipo: "numero", obligatorio: true },
    { nombre: "nombres", etiqueta: "Nombres", tipo: "texto", obligatorio: true },
    { nombre: "apellidos", etiqueta: "Apellidos", tipo: "texto", obligatorio: true },
    { nombre: "genero", etiqueta: "Género", tipo: "texto", obligatorio: true },
    { nombre: "cargo", etiqueta: "Cargo", tipo: "texto", obligatorio: true },
    { nombre: "fechaNacimiento", etiqueta: "Fecha Nacimiento (YYYY-MM-DD)", tipo: "texto", obligatorio: true },
    { nombre: "correo", etiqueta: "Correo", tipo: "texto", obligatorio: true },
    { nombre: "telefono", etiqueta: "Teléfono", tipo: "texto", obligatorio: true },
    { nombre: "urlCvlac", etiqueta: "URL CVLAC", tipo: "texto", obligatorio: true },
    { nombre: "fechaActualizacion", etiqueta: "Fecha Actualización (YYYY-MM-DD)", tipo: "texto", obligatorio: true },
    { nombre: "escalafon", etiqueta: "Escalafón", tipo: "texto", obligatorio: true },
    { nombre: "perfil", etiqueta: "Perfil", tipo: "texto", obligatorio: true },
    { nombre: "catMinciencia", etiqueta: "Cat. Minciencia", tipo: "texto", obligatorio: false },
    { nombre: "convMinciencia", etiqueta: "Conv. Minciencia", tipo: "texto", obligatorio: true },
    { nombre: "nacionalidad", etiqueta: "Nacionalidad", tipo: "texto", obligatorio: true },
    { nombre: "lineaInvestigacionPrincipal", etiqueta: "Línea Inv. Principal", tipo: "numero", obligatorio: false, relacion: "lineas-investigacion" }
  ],
  "vinculaciones-docente": [
    { nombre: "docente", etiqueta: "Docente", tipo: "numero", obligatorio: true, relacion: "docentes" },
    { nombre: "programa", etiqueta: "Programa", tipo: "numero", obligatorio: true, relacion: "programas" },
    { nombre: "dedicacion", etiqueta: "Dedicación", tipo: "texto", obligatorio: true },
    { nombre: "modalidad", etiqueta: "Modalidad", tipo: "texto", obligatorio: true },
    { nombre: "fechaIngreso", etiqueta: "Fecha Ingreso (YYYY-MM-DD)", tipo: "texto", obligatorio: true },
    { nombre: "fechaSalida", etiqueta: "Fecha Salida (YYYY-MM-DD)", tipo: "texto", obligatorio: false }
  ],
  "intereses-futuros": [
    { nombre: "docente", etiqueta: "Docente", tipo: "numero", obligatorio: true, relacion: "docentes" },
    { nombre: "terminoClave", etiqueta: "Término Clave", tipo: "texto", obligatorio: true, relacion: "terminos-clave" }
  ],
  "evaluaciones-docente": [
    { nombre: "calificacion", etiqueta: "Calificación", tipo: "numero", obligatorio: true },
    { nombre: "semestre", etiqueta: "Semestre", tipo: "texto", obligatorio: true },
    { nombre: "docente", etiqueta: "Docente", tipo: "numero", obligatorio: true, relacion: "docentes" }
  ],
  reconocimientos: [
    { nombre: "tipo", etiqueta: "Tipo", tipo: "texto", obligatorio: true },
    { nombre: "fecha", etiqueta: "Fecha (YYYY-MM-DD)", tipo: "texto", obligatorio: true },
    { nombre: "institucion", etiqueta: "Institución", tipo: "texto", obligatorio: true },
    { nombre: "nombre", etiqueta: "Nombre", tipo: "texto", obligatorio: true },
    { nombre: "ambito", etiqueta: "Ámbito", tipo: "texto", obligatorio: true },
    { nombre: "docente", etiqueta: "Docente", tipo: "numero", obligatorio: true, relacion: "docentes" }
  ],
  experiencias: [
    { nombre: "nombreCargo", etiqueta: "Nombre Cargo", tipo: "texto", obligatorio: true },
    { nombre: "institucion", etiqueta: "Institución", tipo: "texto", obligatorio: true },
    { nombre: "tipo", etiqueta: "Tipo", tipo: "texto", obligatorio: true },
    { nombre: "fechaInicio", etiqueta: "Fecha Inicio (YYYY-MM-DD)", tipo: "texto", obligatorio: true },
    { nombre: "fechaFin", etiqueta: "Fecha Fin (YYYY-MM-DD)", tipo: "texto", obligatorio: false },
    { nombre: "docente", etiqueta: "Docente", tipo: "numero", obligatorio: true, relacion: "docentes" }
  ],
  "redes-docente": [
    { nombre: "red", etiqueta: "Red", tipo: "numero", obligatorio: true, relacion: "redes" },
    { nombre: "docente", etiqueta: "Docente", tipo: "numero", obligatorio: true, relacion: "docentes" },
    { nombre: "fechaInicio", etiqueta: "Fecha Inicio (YYYY-MM-DD)", tipo: "texto", obligatorio: true },
    { nombre: "fechaFin", etiqueta: "Fecha Fin (YYYY-MM-DD)", tipo: "texto", obligatorio: false },
    { nombre: "actDestacadas", etiqueta: "Actividades Destacadas", tipo: "texto", obligatorio: true }
  ]
};

// --- Pestañas de la v1 (regresión completa, 2_spec.md v1 criterio 3) ---
// Los cinco catálogos sin clave foránea conservan su CRUD y sus columnas.
const areas: DefinicionRecurso = {
  ruta: "areas-conocimiento",
  titulo: "Áreas de conocimiento",
  campoClave: "id",
  campos: [
    { nombre: "id", etiqueta: "Id", clave: true },
    { nombre: "granArea", etiqueta: "Gran área" },
    { nombre: "area", etiqueta: "Área" },
    { nombre: "disciplina", etiqueta: "Disciplina" },
  ],
  formCrear: [
    { nombre: "id", etiqueta: "Id", obligatorio: true },
    { nombre: "granArea", etiqueta: "Gran área", obligatorio: true },
    { nombre: "area", etiqueta: "Área", obligatorio: true },
    { nombre: "disciplina", etiqueta: "Disciplina", obligatorio: true },
  ],
  formEditar: [
    { nombre: "id", etiqueta: "Id", clave: true, tipo: "libre" },
    { nombre: "granArea", etiqueta: "Gran área", obligatorio: true },
    { nombre: "area", etiqueta: "Área", obligatorio: true },
    { nombre: "disciplina", etiqueta: "Disciplina", obligatorio: true },
  ],
};

const terminos: DefinicionRecurso = {
  ruta: "terminos-clave",
  titulo: "Términos clave",
  campoClave: "termino",
  campos: [
    { nombre: "termino", etiqueta: "Término", clave: true },
    { nombre: "terminoIngles", etiqueta: "Término en inglés" },
  ],
  formCrear: [
    { nombre: "termino", etiqueta: "Término", obligatorio: true },
    { nombre: "terminoIngles", etiqueta: "Término en inglés", obligatorio: true },
  ],
  formEditar: [
    { nombre: "termino", etiqueta: "Término", clave: true, tipo: "libre" },
    { nombre: "terminoIngles", etiqueta: "Término en inglés", obligatorio: true },
  ],
};

const lineas: DefinicionRecurso = {
  ruta: "lineas-investigacion",
  titulo: "Líneas de investigación",
  campoClave: "id",
  campos: [
    { nombre: "id", etiqueta: "Id", clave: true },
    { nombre: "nombre", etiqueta: "Nombre" },
    { nombre: "descripcion", etiqueta: "Descripción" },
  ],
  formCrear: [
    { nombre: "nombre", etiqueta: "Nombre", obligatorio: true },
    { nombre: "descripcion", etiqueta: "Descripción", obligatorio: true },
  ],
  formEditar: [
    { nombre: "id", etiqueta: "Id", clave: true },
    { nombre: "nombre", etiqueta: "Nombre", obligatorio: true },
    { nombre: "descripcion", etiqueta: "Descripción", obligatorio: true },
  ],
};

const programas: DefinicionRecurso = {
  ruta: "programas",
  titulo: "Programas",
  campoClave: "id",
  campos: [
    { nombre: "id", etiqueta: "Id", clave: true },
    { nombre: "nombre", etiqueta: "Nombre" },
    { nombre: "tipo", etiqueta: "Tipo" },
    { nombre: "nivel", etiqueta: "Nivel" },
    { nombre: "ciudad", etiqueta: "Ciudad" },
  ],
  formCrear: [
    { nombre: "nombre", etiqueta: "Nombre", obligatorio: true },
    {
      nombre: "tipo",
      etiqueta: "Tipo",
      obligatorio: true,
      opciones: ["pregrado", "especializacion", "maestria", "doctorado"],
    },
    { nombre: "nivel", etiqueta: "Nivel", obligatorio: true },
    { nombre: "fechaInicio", etiqueta: "Fecha de inicio", tipo: "fecha", obligatorio: true },
    { nombre: "fechaCierre", etiqueta: "Fecha de cierre", tipo: "fecha" },
    { nombre: "cohortes", etiqueta: "Cohortes", tipo: "numero" },
    { nombre: "graduados", etiqueta: "Graduados", tipo: "numero" },
    { nombre: "ciudad", etiqueta: "Ciudad", obligatorio: true },
    { nombre: "facultad", etiqueta: "Facultad", obligatorio: true },
  ],
  formEditar: [
    { nombre: "id", etiqueta: "Id", clave: true },
    { nombre: "nombre", etiqueta: "Nombre", obligatorio: true },
    { nombre: "tipo", etiqueta: "Tipo", obligatorio: true },
    { nombre: "nivel", etiqueta: "Nivel", obligatorio: true },
    { nombre: "fechaInicio", etiqueta: "Fecha de inicio", tipo: "fecha", obligatorio: true },
    { nombre: "fechaCierre", etiqueta: "Fecha de cierre", tipo: "fecha" },
    { nombre: "cohortes", etiqueta: "Cohortes", tipo: "numero", obligatorio: true },
    { nombre: "graduados", etiqueta: "Graduados", tipo: "numero", obligatorio: true },
    { nombre: "ciudad", etiqueta: "Ciudad", obligatorio: true },
    { nombre: "facultad", etiqueta: "Facultad", obligatorio: true },
  ],
};

const redes: DefinicionRecurso = {
  ruta: "redes",
  titulo: "Redes",
  campoClave: "idr",
  campos: [
    { nombre: "idr", etiqueta: "Id", clave: true },
    { nombre: "nombre", etiqueta: "Nombre" },
    { nombre: "url", etiqueta: "URL" },
    { nombre: "pais", etiqueta: "País" },
  ],
  formCrear: [
    { nombre: "nombre", etiqueta: "Nombre", obligatorio: true },
    { nombre: "url", etiqueta: "URL" },
    { nombre: "pais", etiqueta: "País", obligatorio: true },
  ],
  formEditar: [
    { nombre: "idr", etiqueta: "Id", clave: true },
    { nombre: "nombre", etiqueta: "Nombre", obligatorio: true },
    { nombre: "url", etiqueta: "URL" },
    { nombre: "pais", etiqueta: "País", obligatorio: true },
  ],
};

export const recursos = [
  areas,
  terminos,
  lineas,
  programas,
  redes,
  { ruta: "docentes", titulo: "Docentes", campoClave: "cedula", campos: recursosConfig.docente.campos, formCrear: mapaCampos["docentes"], formEditar: mapaCampos["docentes"].filter((c: any) => c.nombre !== "cedula") },
  { ruta: "vinculaciones-docente", titulo: "Vinculaciones Docente-Programa", campoClave: "docente", campos: recursosConfig.vinculaciones_docente.campos, formCrear: mapaCampos["vinculaciones-docente"], formEditar: mapaCampos["vinculaciones-docente"].filter((c: any) => c.nombre !== "docente" && c.nombre !== "programa") },
  { ruta: "intereses-futuros", titulo: "Intereses Futuros", campoClave: "docente", campos: recursosConfig.intereses_futuros.campos, formCrear: mapaCampos["intereses-futuros"], formEditar: mapaCampos["intereses-futuros"], permiteEditar: false },
  { ruta: "evaluaciones-docente", titulo: "Evaluaciones Docente", campoClave: "id", campos: recursosConfig.evaluaciones_docente.campos, formCrear: mapaCampos["evaluaciones-docente"], formEditar: mapaCampos["evaluaciones-docente"].filter((c: any) => c.nombre !== "id") },
  { ruta: "reconocimientos", titulo: "Reconocimientos", campoClave: "id", campos: recursosConfig.reconocimientos.campos, formCrear: mapaCampos["reconocimientos"], formEditar: mapaCampos["reconocimientos"].filter((c: any) => c.nombre !== "id") },
  { ruta: "experiencias", titulo: "Experiencias", campoClave: "id", campos: recursosConfig.experiencias.campos, formCrear: mapaCampos["experiencias"], formEditar: mapaCampos["experiencias"].filter((c: any) => c.nombre !== "id") },
  { ruta: "redes-docente", titulo: "Redes Docente", campoClave: "red", campos: recursosConfig.redes_docente.campos, formCrear: mapaCampos["redes-docente"], formEditar: mapaCampos["redes-docente"].filter((c: any) => c.nombre !== "red" && c.nombre !== "docente") }
] as any;
