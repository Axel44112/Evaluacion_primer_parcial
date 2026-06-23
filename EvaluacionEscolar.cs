using System;

namespace Programacion3_Evaluacion
{
    /// <summary>
    /// Clase base abstracta que representa una Evaluación Escolar.
    /// Implementa la interfaz IEntidad y demuestra los pilares de Abstracción y Encapsulamiento.
    /// </summary>
    public abstract class EvaluacionEscolar : IEntidad
    {
        // Campos privados para garantizar el encapsulamiento
        private int _id;
        private string _estudiante;
        private string _asignatura;

        /// <summary>
        /// Obtiene o establece el identificador único de la evaluación.
        /// </summary>
        public int Id
        {
            get => _id;
            set => _id = value;
        }

        /// <summary>
        /// Obtiene o establece el nombre del estudiante con validación.
        /// </summary>
        public string Estudiante
        {
            get => _estudiante;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El nombre del estudiante no puede estar vacío.");
                }
                _estudiante = value;
            }
        }

        /// <summary>
        /// Obtiene o establece la asignatura (materia) con validación.
        /// </summary>
        public string Asignatura
        {
            get => _asignatura;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El nombre de la asignatura no puede estar vacío.");
                }
                _asignatura = value;
            }
        }

        /// <summary>
        /// Constructor base para inicializar una evaluación escolar.
        /// </summary>
        /// <param name="id">ID de la evaluación.</param>
        /// <param name="estudiante">Nombre del alumno.</param>
        /// <param name="asignatura">Nombre de la materia.</param>
        protected EvaluacionEscolar(int id, string estudiante, string asignatura)
        {
            Id = id;
            Estudiante = estudiante;
            Asignatura = asignatura;
        }

        /// <summary>
        /// Método abstracto para calcular la calificación final de la evaluación.
        /// Cada tipo de examen (Teórico o Práctico) define su propio cálculo polimórfico.
        /// </summary>
        /// <returns>La calificación calculada en escala de 0.0 a 10.0.</returns>
        public abstract decimal CalcularCalificacionFinal();

        /// <summary>
        /// Método auxiliar para determinar si la calificación final es aprobatoria (mínimo 6.0).
        /// </summary>
        /// <returns>Verdadero si el estudiante aprobó.</returns>
        public bool EstaAprobado()
        {
            return CalcularCalificacionFinal() >= 6.0m;
        }

        /// <summary>
        /// Sobrecarga del método ToString para representar la información básica del estudiante y la materia.
        /// </summary>
        /// <returns>Una cadena de texto con la información de la evaluación.</returns>
        public override string ToString()
        {
            string estado = EstaAprobado() ? "APROBADO" : "REPROBADO";
            return $"[ID: {Id}] Estudiante: {Estudiante} | Materia: {Asignatura} | Nota Final: {CalcularCalificacionFinal():F2} ({estado})";
        }
    }
}
