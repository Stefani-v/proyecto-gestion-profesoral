// Modelos de las cuatro tablas de Santiago, con la forma exacta del JSON de
// 6_contracts.md (camelCase). Sirven para tipar las vistas; no llevan lógica.

export interface EstudioRealizado {
  id: number;
  titulo: string;
  universidad: string;
  fecha: string;                 // "YYYY-MM-DD"
  tipo: string;
  ciudad: string;
  docente: number;
  insAcreditada: boolean;
  metodologia: string;
  perfilEgresado: string;
  pais: string;
  activo: boolean;
}

// GET por id y detalle del docente: apoyo y beca siempre vienen, con el
// objeto o con null.
export interface EstudioRealizadoDetalle extends EstudioRealizado {
  apoyoProfesoral: ApoyoProfesoral | null;
  beca: Beca | null;
}

export interface ApoyoProfesoral {
  estudios: number;
  conApoyo: boolean;
  institucion: string;
  tipo: string;
  activo: boolean;
}

export interface Beca {
  estudios: number;
  tipo: string;
  institucion: string;
  fechaInicio: string;
  fechaFin: string | null;
  activo: boolean;
}

// Tabla puente sin atributos: no tiene PUT/PATCH.
export interface EstudioAc {
  estudio: number;
  areaConocimiento: string;
}


// GET /api/docentes/{cedula}: docente + todo su detalle activo.
export interface DocenteDetalle {
  cedula: number;
  nombres: string;
  apellidos: string;
  genero: string;
  cargo: string;
  fechaNacimiento: string;
  correo: string;
  telefono: string;
  urlCvlac: string;
  fechaActualizacion: string;
  escalafon: string;
  perfil: string;
  catMinciencia: string | null;
  convMinciencia: string;
  nacionalidad: string;
  lineaInvestigacionPrincipal: number | null;
  totalEstudios: number;
  activo: boolean;
  estudiosRealizados: EstudioRealizadoDetalle[];
  evaluacionesDocente: EvaluacionDocente[];
  experiencias: Experiencia[];
  reconocimientos: Reconocimiento[];
}

export interface EvaluacionDocente {
  id: number;
  calificacion: number;
  semestre: string;
  docente: number;
  activo: boolean;
}

export interface Experiencia {
  id: number;
  nombreCargo: string;
  institucion: string;
  tipo: string;
  fechaInicio: string;
  fechaFin: string | null;
  docente: number;
  activo: boolean;
}

export interface Reconocimiento {
  id: number;
  tipo: string;
  fecha: string;
  institucion: string;
  nombre: string;
  ambito: string;
  docente: number;
  activo: boolean;
}
