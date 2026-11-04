// Tipos puros del dominio (sin dependencias de UI ni de red): qué es un
// campo de formulario, qué es una definición de recurso y qué es un registro.
// Vivirán aquí para que componentes, configuraciones y API hablen el mismo
// vocabulario (tipado único, sin duplicar).

// Un campo del recurso, tal como lo expone la API (6_contracts.md).
export interface Campo {
  nombre: string;       // cómo aparece en el JSON
  etiqueta: string;     // cómo se muestra en la UI
  tipo?: "texto" | "numero" | "fecha" | "libre"; // tipo de input
  obligatorio?: boolean;
  clave?: boolean;      // id/termino: no se edita, deleta=retira
  opciones?: string[];  // si es lista cerrada
  relacion?: string;    // recurso de /api/opciones para un desplegable dinámico
}

// Definición de una de las cinco vistas: qué ruta, qué título, qué
// columnas y qué campos llevan los formularios (alta/edición).
export interface DefinicionRecurso {
  ruta: string;         // /api/<ruta>
  titulo: string;
  campoClave: string;   // nombre del campo que identifica el registro
  campos: Campo[];      // columnas del listado (mismo orden del contrato)
  formCrear: Campo[];   // inputs del formulario de alta
  formEditar: Campo[];  // inputs del formulario de edición
  permiteEditar?: boolean; // false en tablas puente sin atributos (405)
}

// Cualquier fila de la API: un objeto plano campo → valor.
export type Registro = Record<string, unknown>;

// Sobre de cualquier listado paginado (6_contracts.md): {total, limite, datos}.
export interface RespuestaPagina<T> {
  total: number;
  limite: number;
  datos: T[];
}

// Ciclo de vida de un listado visto desde la UI. Vive en el dominio para que
// hooks y componentes lo compartan sin depender uno del otro.
export type EstadoListado = "cargando" | "lista" | "error";