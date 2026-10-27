export interface CampoConfig {
    nombre: string;
    etiqueta: string;
    tipo: 'text' | 'number' | 'select';
    relacion?: string; // Para las listas desplegables de llaves foráneas
}

export interface RecursoConfig {
    titulo: string;
    rutaApi: string;
    campos: CampoConfig[];
}

export const recursosConfig: Record<string, RecursoConfig> = {
    docente: {
        titulo: "Gestión de Docentes",
        rutaApi: "docente",
        campos: [
            { nombre: "nombre", etiqueta: "Nombre Completo", tipo: "text" },
            { nombre: "cedula", etiqueta: "Cédula", tipo: "text" },
            { nombre: "email", etiqueta: "Correo Electrónico", tipo: "text" }
        ]
    },
    intereses_futuros: {
        titulo: "Intereses Futuros",
        rutaApi: "intereses_futuros",
        campos: [
            { nombre: "docenteId", etiqueta: "Docente", tipo: "select", relacion: "docente" },
            { nombre: "descripcion", etiqueta: "Descripción del Interés", tipo: "text" }
        ]
    },
    docente_departamento: {
        titulo: "Asignación Docente Departamento",
        rutaApi: "docente_departamento",
        campos: [
            { nombre: "docenteId", etiqueta: "Docente", tipo: "select", relacion: "docente" },
            { nombre: "departamentoId", etiqueta: "ID Departamento", tipo: "number" }
        ]
    }
};
