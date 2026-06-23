namespace Programacion3_Evaluacion
{
    /// <summary>
    /// Interfaz que define el contrato base para cualquier entidad del sistema.
    /// Garantiza que toda entidad persistible cuente con un identificador único.
    /// </summary>
    public interface IEntidad
    {
        /// <summary>
        /// Obtiene o establece el identificador único de la entidad.
        /// </summary>
        int Id { get; set; }
    }
}
