using System;

namespace Programacion3_Evaluacion
{
    /// <summary>
    /// Representa un Examen Teórico (opción múltiple).
    /// Calcula la calificación de forma proporcional según las preguntas acertadas.
    /// Demuestra Herencia y Polimorfismo.
    /// </summary>
    public class ExamenTeorico : EvaluacionEscolar
    {
        private int _preguntasAcertadas;
        private int _totalPreguntas;

        /// <summary>
        /// Obtiene o establece el número de preguntas contestadas correctamente.
        /// Valida que no sea menor que cero y no exceda el total de preguntas.
        /// </summary>
        public int PreguntasAcertadas
        {
            get => _preguntasAcertadas;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Las preguntas acertadas no pueden ser negativas.");
                }
                if (_totalPreguntas > 0 && value > _totalPreguntas)
                {
                    throw new ArgumentException("Las preguntas acertadas no pueden superar al total de preguntas.");
                }
                _preguntasAcertadas = value;
            }
        }

        /// <summary>
        /// Obtiene o establece el número total de preguntas del examen.
        /// Valida que sea mayor que cero.
        /// </summary>
        public int TotalPreguntas
        {
            get => _totalPreguntas;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("El total de preguntas del examen debe ser mayor que cero.");
                }
                if (_preguntasAcertadas > value)
                {
                    throw new ArgumentException("El total de preguntas no puede ser menor que las preguntas acertadas actuales.");
                }
                _totalPreguntas = value;
            }
        }

        /// <summary>
        /// Inicializa una nueva instancia de la clase ExamenTeorico.
        /// </summary>
        public ExamenTeorico(int id, string estudiante, string asignatura, int preguntasAcertadas, int totalPreguntas)
            : base(id, estudiante, asignatura)
        {
            // Nota: Es importante establecer primero TotalPreguntas para evitar excepciones de validación cruzada
            TotalPreguntas = totalPreguntas;
            PreguntasAcertadas = preguntasAcertadas;
        }

        /// <summary>
        /// Implementación polimórfica del cálculo de la calificación final.
        /// Calcula la nota basándose en la proporción de respuestas correctas sobre una escala de 0.0 a 10.0.
        /// </summary>
        public override decimal CalcularCalificacionFinal()
        {
            if (TotalPreguntas == 0) return 0.0m;
            return ((decimal)PreguntasAcertadas / TotalPreguntas) * 10.0m;
        }

        /// <summary>
        /// Sobrecarga polimórfica de ToString para incluir métricas de la prueba teórica.
        /// </summary>
        public override string ToString()
        {
            return $"{base.ToString()} | Tipo: Examen Teórico ({PreguntasAcertadas}/{TotalPreguntas} aciertos)";
        }
    }
}
