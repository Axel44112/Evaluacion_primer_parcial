using System;

namespace Programacion3_Evaluacion
{
    /// <summary>
    /// Representa un Examen Práctico (desarrollo de proyecto o código).
    /// Calcula la calificación final ponderando la nota de código (70%) y la sustentación (30%).
    /// Demuestra Herencia y Polimorfismo.
    /// </summary>
    public class ExamenPractico : EvaluacionEscolar
    {
        private decimal _notaCodigo;
        private decimal _notaSustentacion;

        /// <summary>
        /// Obtiene o establece la nota del código desarrollado (escala 0.0 - 10.0).
        /// </summary>
        public decimal NotaCodigo
        {
            get => _notaCodigo;
            set
            {
                if (value < 0.0m || value > 10.0m)
                {
                    throw new ArgumentException("La nota de código debe estar en el rango de 0.0 a 10.0.");
                }
                _notaCodigo = value;
            }
        }

        /// <summary>
        /// Obtiene o establece la nota de la defensa oral/sustentación del código (escala 0.0 - 10.0).
        /// </summary>
        public decimal NotaSustentacion
        {
            get => _notaSustentacion;
            set
            {
                if (value < 0.0m || value > 10.0m)
                {
                    throw new ArgumentException("La nota de sustentación debe estar en el rango de 0.0 a 10.0.");
                }
                _notaSustentacion = value;
            }
        }

        /// <summary>
        /// Inicializa una nueva instancia de la clase ExamenPractico.
        /// </summary>
        public ExamenPractico(int id, string estudiante, string asignatura, decimal notaCodigo, decimal notaSustentacion)
            : base(id, estudiante, asignatura)
        {
            NotaCodigo = notaCodigo;
            NotaSustentacion = notaSustentacion;
        }

        /// <summary>
        /// Implementación polimórfica del cálculo de la calificación final.
        /// Aplica una ponderación del 70% a la nota de código y 30% a la nota de sustentación oral.
        /// </summary>
        public override decimal CalcularCalificacionFinal()
        {
            return (NotaCodigo * 0.70m) + (NotaSustentacion * 0.30m);
        }

        /// <summary>
        /// Sobrecarga polimórfica de ToString para incluir métricas de la prueba práctica.
        /// </summary>
        public override string ToString()
        {
            return $"{base.ToString()} | Tipo: Examen Práctico (Código: {NotaCodigo:F1}, Sustentación: {NotaSustentacion:F1})";
        }
    }
}
