// Configuración de las cuatro tablas de Santiago (reparto_equipo.md §1.1).
// Solo DATOS: qué ruta, qué columnas y qué campos editables tiene cada tabla.
// La vista (`VistaEstudios`) y el detalle (`DetalleEstudio`) consumen esta
// configuración; así no se duplican etiquetas ni rutas en los componentes.

export type TipoCampoEstudios = "texto" | "numero" | "fecha" | "booleano";

export interface CampoEstudios {
  nombre: string;              // nombre exacto del JSON de la API
  etiqueta: string;            // texto que ve el usuario
  tipo: TipoCampoEstudios;
  obligatorio?: boolean;
  opciones?: string[];         // lista cerrada (se pinta como select)
  relacion?: string;           // recurso de /api/opciones para un select dinámico
}

export interface RecursoEstudios {
  clave: string;               // identificador interno de la pestaña
  titulo: string;
  ruta: string;                // sin /api; la arma el servicio HTTP
  campoClave: string;          // columna que identifica la fila
  campos: CampoEstudios[];     // columnas del listado
  formulario: CampoEstudios[]; // campos del alta/edición (sin la clave)
  permiteEditar: boolean;      // estudio_ac no tiene PUT/PATCH (405)
}

const tiposDeEstudio = ["pregrado", "especializacion", "maestria", "doctorado"];

export const recursosSantiago: RecursoEstudios[] = [
  {
    clave: "estudios",
    titulo: "Estudios realizados",
    ruta: "estudios-realizados",
    campoClave: "id",
    campos: [
      { nombre: "id", etiqueta: "Id", tipo: "numero" },
      { nombre: "titulo", etiqueta: "Título", tipo: "texto" },
      { nombre: "universidad", etiqueta: "Universidad", tipo: "texto" },
      { nombre: "fecha", etiqueta: "Fecha", tipo: "fecha" },
      { nombre: "tipo", etiqueta: "Tipo", tipo: "texto" },
      { nombre: "docente", etiqueta: "Docente", tipo: "numero" },
    ],
    formulario: [
      { nombre: "titulo", etiqueta: "Título", tipo: "texto", obligatorio: true },
      { nombre: "universidad", etiqueta: "Universidad", tipo: "texto", obligatorio: true },
      { nombre: "fecha", etiqueta: "Fecha", tipo: "fecha", obligatorio: true },
      { nombre: "tipo", etiqueta: "Tipo", tipo: "texto", obligatorio: true, opciones: tiposDeEstudio },
      { nombre: "ciudad", etiqueta: "Ciudad", tipo: "texto", obligatorio: true },
      { nombre: "docente", etiqueta: "Docente", tipo: "numero", obligatorio: true, relacion: "docentes" },
      { nombre: "insAcreditada", etiqueta: "Institución acreditada", tipo: "booleano", obligatorio: true },
      { nombre: "metodologia", etiqueta: "Metodología", tipo: "texto", obligatorio: true },
      { nombre: "perfilEgresado", etiqueta: "Perfil del egresado", tipo: "texto", obligatorio: true },
      { nombre: "pais", etiqueta: "País", tipo: "texto", obligatorio: true },
    ],
    permiteEditar: true,
  },
  {
    clave: "apoyos",
    titulo: "Apoyos profesionales",
    ruta: "apoyos-profesorales",
    campoClave: "estudios",
    campos: [
      { nombre: "estudios", etiqueta: "Estudio", tipo: "numero" },
      { nombre: "conApoyo", etiqueta: "Con apoyo", tipo: "booleano" },
      { nombre: "institucion", etiqueta: "Institución", tipo: "texto" },
      { nombre: "tipo", etiqueta: "Tipo", tipo: "texto" },
    ],
    formulario: [
      { nombre: "estudios", etiqueta: "Estudio", tipo: "numero", obligatorio: true, relacion: "estudios-realizados" },
      { nombre: "conApoyo", etiqueta: "Con apoyo", tipo: "booleano", obligatorio: true },
      { nombre: "institucion", etiqueta: "Institución", tipo: "texto", obligatorio: true },
      { nombre: "tipo", etiqueta: "Tipo", tipo: "texto", obligatorio: true },
    ],
    permiteEditar: true,
  },
  {
    clave: "becas",
    titulo: "Becas",
    ruta: "becas",
    campoClave: "estudios",
    campos: [
      { nombre: "estudios", etiqueta: "Estudio", tipo: "numero" },
      { nombre: "tipo", etiqueta: "Tipo", tipo: "texto" },
      { nombre: "institucion", etiqueta: "Institución", tipo: "texto" },
      { nombre: "fechaInicio", etiqueta: "Inicio", tipo: "fecha" },
      { nombre: "fechaFin", etiqueta: "Fin", tipo: "fecha" },
    ],
    formulario: [
      { nombre: "estudios", etiqueta: "Estudio", tipo: "numero", obligatorio: true, relacion: "estudios-realizados" },
      { nombre: "tipo", etiqueta: "Tipo", tipo: "texto", obligatorio: true },
      { nombre: "institucion", etiqueta: "Institución", tipo: "texto", obligatorio: true },
      { nombre: "fechaInicio", etiqueta: "Fecha de inicio", tipo: "fecha", obligatorio: true },
      { nombre: "fechaFin", etiqueta: "Fecha de fin", tipo: "fecha" },
    ],
    permiteEditar: true,
  },
  {
    clave: "areas",
    titulo: "Áreas del estudio",
    ruta: "estudios-area",
    campoClave: "estudio",
    campos: [
      { nombre: "estudio", etiqueta: "Estudio", tipo: "numero" },
      { nombre: "areaConocimiento", etiqueta: "Área de conocimiento", tipo: "texto" },
    ],
    formulario: [
      { nombre: "estudio", etiqueta: "Estudio", tipo: "numero", obligatorio: true, relacion: "estudios-realizados" },
      { nombre: "areaConocimiento", etiqueta: "Área de conocimiento", tipo: "texto", obligatorio: true, relacion: "areas-conocimiento" },
    ],
    permiteEditar: false,
  },
];

// Campos del detalle uno a uno. No incluyen `estudios`: el id sale del estudio
// abierto y se agrega al cuerpo al enviar.
export const camposApoyo: CampoEstudios[] = [
  { nombre: "conApoyo", etiqueta: "Con apoyo", tipo: "booleano", obligatorio: true },
  { nombre: "institucion", etiqueta: "Institución", tipo: "texto", obligatorio: true },
  { nombre: "tipo", etiqueta: "Tipo", tipo: "texto", obligatorio: true },
];

export const camposBeca: CampoEstudios[] = [
  { nombre: "tipo", etiqueta: "Tipo", tipo: "texto", obligatorio: true },
  { nombre: "institucion", etiqueta: "Institución", tipo: "texto", obligatorio: true },
  { nombre: "fechaInicio", etiqueta: "Fecha de inicio", tipo: "fecha", obligatorio: true },
  { nombre: "fechaFin", etiqueta: "Fecha de fin", tipo: "fecha" },
];

// Campos del detalle del docente para el alta en lote de las otras tres
// colecciones. No incluyen `docente`: la cédula sale de la URL.
export const camposEvaluacion: CampoEstudios[] = [
  { nombre: "calificacion", etiqueta: "Calificación", tipo: "numero", obligatorio: true },
  { nombre: "semestre", etiqueta: "Semestre", tipo: "texto", obligatorio: true },
];

export const camposExperiencia: CampoEstudios[] = [
  { nombre: "nombreCargo", etiqueta: "Nombre del cargo", tipo: "texto", obligatorio: true },
  { nombre: "institucion", etiqueta: "Institución", tipo: "texto", obligatorio: true },
  { nombre: "tipo", etiqueta: "Tipo", tipo: "texto", obligatorio: true },
  { nombre: "fechaInicio", etiqueta: "Fecha de inicio", tipo: "fecha", obligatorio: true },
  { nombre: "fechaFin", etiqueta: "Fecha de fin", tipo: "fecha" },
];

export const camposReconocimiento: CampoEstudios[] = [
  { nombre: "tipo", etiqueta: "Tipo", tipo: "texto", obligatorio: true },
  { nombre: "fecha", etiqueta: "Fecha", tipo: "fecha", obligatorio: true },
  { nombre: "institucion", etiqueta: "Institución", tipo: "texto", obligatorio: true },
  { nombre: "nombre", etiqueta: "Nombre", tipo: "texto", obligatorio: true },
  { nombre: "ambito", etiqueta: "Ámbito", tipo: "texto", obligatorio: true },
];
