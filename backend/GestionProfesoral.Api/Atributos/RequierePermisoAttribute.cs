namespace GestionProfesoral.Api.Atributos;

// Declara que el endpoint exige un permiso concreto (clave de `ruta`).
// Sin esta declaración (ni [SoloAutenticado] ni [AllowAnonymous]) la API no
// arranca y la petición responde 403 (deny by default).
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class RequierePermisoAttribute : Attribute
{
    public string Clave { get; }
    public RequierePermisoAttribute(string clave) => Clave = clave;
}
