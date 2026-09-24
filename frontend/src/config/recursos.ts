// Configuración de las cinco pestañas (6_contracts.md, §1..§5).
// Solo DATOS: cada tabla traduce el contrato a campos de UI. Ninguna lógica.

import type { DefinicionRecurso } from "../modelos/recurso";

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

// Orden de las pestañas del frontend.
export const recursos: DefinicionRecurso[] = [
  areas,
  terminos,
  lineas,
  programas,
  redes,
];