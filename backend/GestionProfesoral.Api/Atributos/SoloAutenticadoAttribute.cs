namespace GestionProfesoral.Api.Atributos;

// El endpoint exige sesión válida, pero ningún permiso de interfaz concreto.
// Lo usan /api/yo y /api/opciones.
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class SoloAutenticadoAttribute : Attribute { }
