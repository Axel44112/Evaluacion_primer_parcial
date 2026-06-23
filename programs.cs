// ========================================================
// UNIVERSIDAD UNIMEX - INGENIERÍA EN SISTEMAS COMPUTACIONALES
// EVALUACIÓN DEL PRIMER PARCIAL - PROGRAMACIÓN 3
// ALUMNO: Yahir Santana
// ARCHIVO: Program.cs
// ========================================================
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace Programacion3_Evaluacion
{
    /// <summary>
    /// Clase base abstracta de la que heredan los programas de la evaluación.
    /// Demuestra el principio de Abstracción.
    /// </summary>
    public abstract class Evaluacion
    {
        /// <summary>
        /// Método abstracto que define el punto de ejecución del programa.
        /// </summary>
        public abstract void Ejecutar();
    }

    /// <summary>
    /// Programa principal de la evaluación que hereda de Evaluacion.
    /// Implementa el menú de control de calificaciones escolares.
    /// </summary>
    public class Programa_01 : Evaluacion
    {
        private DatabaseHelper _dbHelper;

        /// <summary>
        /// Método de ejecución principal para Programa_01 que inicia el menú escolar.
        /// </summary>
        public override void Ejecutar()
        {
            // Configurar codificación para mostrar acentos correctamente en consola
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            try
            {
                _dbHelper = new DatabaseHelper();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error crítico al inicializar la base de datos: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("Presione cualquier tecla para salir...");
                Console.ReadKey();
                return;
            }

            bool salir = false;
            while (!salir)
            {
                MostrarCabeceraMenu();
                Console.WriteLine(" 1. Registrar Nueva Evaluación Escolar");
                Console.WriteLine(" 2. Listar Calificaciones Registradas (Polimorfismo)");
                Console.WriteLine(" 3. Actualizar Notas de Evaluación");
                Console.WriteLine(" 4. Eliminar Evaluación");
                Console.WriteLine(" 5. Mostrar Estadísticas Generales");
                Console.WriteLine(" 6. Salir de la Aplicación");
                Console.WriteLine("=================================================");
                Console.Write(" Seleccione una opción (1-6): ");

                string opcionInput = Console.ReadLine();
                Console.WriteLine();

                switch (opcionInput)
                {
                    case "1":
                        RegistrarEvaluacionMenu();
                        break;
                    case "2":
                        ListarEvaluaciones();
                        break;
                    case "3":
                        ActualizarEvaluacionMenu();
                        break;
                    case "4":
                        EliminarEvaluacionMenu();
                        break;
                    case "5":
                        MostrarEstadisticas();
                        break;
                    case "6":
                        salir = true;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("¡Gracias por utilizar el Sistema de Calificaciones UNIMEX!");
                        Console.ResetColor();
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[ERROR] Opción inválida. Seleccione un número de opción entre 1 y 6.");
                        Console.ResetColor();
                        PresionarTeclaParaContinuar();
                        break;
                }
            }
        }

        /// <summary>
        /// Método de entrada estándar de la aplicación de consola.
        /// </summary>
        /// <param name="args">Argumentos de la línea de comandos.</param>
        public static void Main(string[] args)
        {
            Evaluacion evaluacion = new Programa_01();
            evaluacion.Ejecutar();
        }

        private void MostrarCabeceraMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=================================================");
            Console.WriteLine("     SISTEMA DE CALIFICACIONES ESCOLARES         ");
            Console.WriteLine("             UNIMEX - PROGRAMACIÓN 3             ");
            Console.WriteLine(" Alumno: Yahir Santana                           ");
            Console.WriteLine("=================================================");
            Console.ResetColor();
        }

        private void PresionarTeclaParaContinuar()
        {
            Console.WriteLine();
            Console.WriteLine("Presione cualquier tecla para regresar al menú principal...");
            Console.ReadKey();
        }

        /// <summary>
        /// Menú interactivo para capturar datos y registrar un nuevo examen/proyecto.
        /// Demuestra control de errores con bloques try-catch diferenciados y validación.
        /// </summary>
        private void RegistrarEvaluacionMenu()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(">>> REGISTRAR NUEVA EVALUACIÓN <<<");
            Console.ResetColor();

            try
            {
                Console.Write("Ingrese el nombre del estudiante: ");
                string estudiante = Console.ReadLine();

                Console.Write("Ingrese el nombre de la asignatura (materia): ");
                string asignatura = Console.ReadLine();

                Console.Write("¿Es evaluación Teórica o Práctica? (T/P): ");
                string tipoInput = Console.ReadLine()?.Trim().ToUpper();

                EvaluacionEscolar nuevaEvaluacion;

                if (tipoInput == "T")
                {
                    Console.Write("Ingrese la cantidad de preguntas correctas/acertadas: ");
                    int acertadas = int.Parse(Console.ReadLine());

                    Console.Write("Ingrese el número total de preguntas del examen: ");
                    int total = int.Parse(Console.ReadLine());

                    // Instanciación polimórfica (Examen Teórico)
                    nuevaEvaluacion = new ExamenTeorico(0, estudiante, asignatura, acertadas, total);
                }
                else if (tipoInput == "P")
                {
                    Console.Write("Ingrese la nota obtenida en el código (escala 0.0 - 10.0): ");
                    decimal notaCodigo = decimal.Parse(Console.ReadLine());

                    Console.Write("Ingrese la nota obtenida en la sustentación oral (escala 0.0 - 10.0): ");
                    decimal notaSustentacion = decimal.Parse(Console.ReadLine());

                    // Instanciación polimórfica (Examen Práctico)
                    nuevaEvaluacion = new ExamenPractico(0, estudiante, asignatura, notaCodigo, notaSustentacion);
                }
                else
                {
                    throw new ArgumentException("Tipo de examen no válido. Debe ingresar 'T' (Teórico) o 'P' (Práctico).");
                }

                // Guardar en la base de datos local SQLite
                _dbHelper.RegistrarEvaluacion(nuevaEvaluacion);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n[ÉXITO] Evaluación registrada. ID de registro asignado: {nuevaEvaluacion.Id}");
                Console.WriteLine($"Calificación calculada: {nuevaEvaluacion.CalcularCalificacionFinal():F2}");
                Console.ResetColor();
            }
            // Bloque try-catch diferenciado 1: Errores de parseo de números o formatos
            catch (FormatException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR DE FORMATO] Entrada numérica inválida: {ex.Message}");
                Console.ResetColor();
            }
            // Bloque try-catch diferenciado 2: Error en las validaciones de negocio en clases
            catch (ArgumentException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR DE NEGOCIO] Validación denegada: {ex.Message}");
                Console.ResetColor();
            }
            // Bloque try-catch diferenciado 3: Excepciones de base de datos
            catch (SqliteException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR PERSISTENCIA] Error al insertar en SQLite: {ex.Message}");
                Console.ResetColor();
            }
            // Bloque try-catch diferenciado 4: Cualquier otra excepción
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR INESPERADO] {ex.Message}");
                Console.ResetColor();
            }

            PresionarTeclaParaContinuar();
        }

        /// <summary>
        /// Consulta todas las evaluaciones persistidas y demuestra polimorfismo al llamarlas.
        /// </summary>
        private void ListarEvaluaciones()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(">>> CALIFICACIONES EN EL SISTEMA <<<");
            Console.ResetColor();

            List<EvaluacionEscolar> evaluaciones = _dbHelper.ObtenerTodasLasEvaluaciones();

            if (evaluaciones.Count == 0)
            {
                Console.WriteLine("No se encontraron calificaciones registradas.");
            }
            else
            {
                foreach (EvaluacionEscolar eval in evaluaciones)
                {
                    // Llama de forma polimórfica al método ToString() modificado de cada tipo de evaluación
                    Console.WriteLine(eval.ToString());
                }
            }

            PresionarTeclaParaContinuar();
        }

        /// <summary>
        /// Permite actualizar las calificaciones de un estudiante por su ID.
        /// </summary>
        private void ActualizarEvaluacionMenu()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(">>> ACTUALIZAR CALIFICACIONES <<<");
            Console.ResetColor();

            try
            {
                Console.Write("Ingrese el ID del registro que desea actualizar: ");
                int id = int.Parse(Console.ReadLine());

                List<EvaluacionEscolar> evaluaciones = _dbHelper.ObtenerTodasLasEvaluaciones();
                EvaluacionEscolar existente = evaluaciones.Find(e => e.Id == id);

                if (existente == null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[ERROR] Registro no encontrado con ID: {id}");
                    Console.ResetColor();
                    PresionarTeclaParaContinuar();
                    return;
                }

                Console.WriteLine($"\nRegistro encontrado: Estudiante {existente.Estudiante} | Materia: {existente.Asignatura}");
                
                Console.Write("Ingrese el nombre del estudiante (deje vacío para no modificar): ");
                string nuevoEstudiante = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoEstudiante))
                {
                    existente.Estudiante = nuevoEstudiante;
                }

                Console.Write("Ingrese la asignatura (deje vacío para no modificar): ");
                string nuevaAsignatura = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevaAsignatura))
                {
                    existente.Asignatura = nuevaAsignatura;
                }

                if (existente is ExamenTeorico et)
                {
                    Console.Write($"Ingrese cantidad de preguntas acertadas (actual: {et.PreguntasAcertadas}, o -1 para no modificar): ");
                    int nuevasAcertadas = int.Parse(Console.ReadLine());
                    if (nuevasAcertadas != -1)
                    {
                        et.PreguntasAcertadas = nuevasAcertadas;
                    }

                    Console.Write($"Ingrese total de preguntas del examen (actual: {et.TotalPreguntas}, o -1 para no modificar): ");
                    int nuevoTotal = int.Parse(Console.ReadLine());
                    if (nuevoTotal != -1)
                    {
                        et.TotalPreguntas = nuevoTotal;
                    }
                }
                else if (existente is ExamenPractico ep)
                {
                    Console.Write($"Ingrese la nueva nota de código (actual: {ep.NotaCodigo}, o -1 para no modificar): ");
                    decimal nuevaNotaCodigo = decimal.Parse(Console.ReadLine());
                    if (nuevaNotaCodigo != -1)
                    {
                        ep.NotaCodigo = nuevaNotaCodigo;
                    }

                    Console.Write($"Ingrese la nueva nota de sustentación (actual: {ep.NotaSustentacion}, o -1 para no modificar): ");
                    decimal nuevaNotaSust = decimal.Parse(Console.ReadLine());
                    if (nuevaNotaSust != -1)
                    {
                        ep.NotaSustentacion = nuevaNotaSust;
                    }
                }

                // Guardar la actualización en base de datos
                _dbHelper.ActualizarEvaluacion(existente);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n[ÉXITO] Registro escolar actualizado en la base de datos.");
                Console.ResetColor();
            }
            catch (FormatException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[ERROR DE FORMATO] El dato numérico ingresado es incorrecto.");
                Console.ResetColor();
            }
            catch (ArgumentException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR DE NEGOCIO] Violación de límites: {ex.Message}");
                Console.ResetColor();
            }
            catch (KeyNotFoundException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR] {ex.Message}");
                Console.ResetColor();
            }
            catch (SqliteException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR PERSISTENCIA] Error al guardar en base de datos: {ex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR INESPERADO] {ex.Message}");
                Console.ResetColor();
            }

            PresionarTeclaParaContinuar();
        }

        /// <summary>
        /// Elimina un registro de calificación de la base de datos por su ID.
        /// </summary>
        private void EliminarEvaluacionMenu()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(">>> ELIMINAR REGISTRO DE EVALUACIÓN <<<");
            Console.ResetColor();

            try
            {
                Console.Write("Ingrese el ID de la evaluación que desea borrar: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write($"¿Confirmar eliminación definitiva del registro con ID {id}? (S/N): ");
                string confirmacion = Console.ReadLine()?.Trim().ToUpper();

                if (confirmacion == "S")
                {
                    _dbHelper.EliminarEvaluacion(id);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n[ÉXITO] Registro escolar borrado exitosamente.");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\nOperación cancelada.");
                }
            }
            catch (FormatException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[ERROR DE FORMATO] El ID debe ser un número entero.");
                Console.ResetColor();
            }
            catch (KeyNotFoundException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR] {ex.Message}");
                Console.ResetColor();
            }
            catch (SqliteException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR PERSISTENCIA] Error al eliminar en SQLite: {ex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR INESPERADO] {ex.Message}");
                Console.ResetColor();
            }

            PresionarTeclaParaContinuar();
        }

        /// <summary>
        /// Muestra estadísticas agregadas del sistema (promedios, tasa de aprobación, estudiante estrella).
        /// Demuestra polimorfismo y manipulación de colecciones.
        /// </summary>
        private void MostrarEstadisticas()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(">>> ESTADÍSTICAS GENERALES DE EVALUACIONES <<<");
            Console.ResetColor();

            List<EvaluacionEscolar> evaluaciones = _dbHelper.ObtenerTodasLasEvaluaciones();

            if (evaluaciones.Count == 0)
            {
                Console.WriteLine("No existen registros escolares suficientes para computar estadísticas.");
                PresionarTeclaParaContinuar();
                return;
            }

            int totalExamenes = evaluaciones.Count;
            int aprobados = 0;
            int reprobados = 0;
            decimal sumaCalificaciones = 0;
            int teoricos = 0;
            int practicos = 0;

            EvaluacionEscolar mejorEvaluacion = evaluaciones[0];

            foreach (EvaluacionEscolar eval in evaluaciones)
            {
                // Llamado polimórfico a CalcularCalificacionFinal()
                decimal notaFinal = eval.CalcularCalificacionFinal();
                sumaCalificaciones += notaFinal;

                if (eval.EstaAprobado())
                {
                    aprobados++;
                }
                else
                {
                    reprobados++;
                }

                if (eval is ExamenTeorico)
                {
                    teoricos++;
                }
                else if (eval is ExamenPractico)
                {
                    practicos++;
                }

                if (notaFinal > mejorEvaluacion.CalcularCalificacionFinal())
                {
                    mejorEvaluacion = eval;
                }
            }

            decimal promedioGeneral = sumaCalificaciones / totalExamenes;
            decimal tasaAprobacion = ((decimal)aprobados / totalExamenes) * 100.0m;

            Console.WriteLine($"Total de evaluaciones registradas:  {totalExamenes}");
            Console.WriteLine($"Exámenes Teóricos cargados:        {teoricos}");
            Console.WriteLine($"Exámenes Prácticos cargados:       {practicos}");
            Console.WriteLine($"Alumnos Aprobados:                 {aprobados}");
            Console.WriteLine($"Alumnos Reprobados:                {reprobados}");
            Console.WriteLine($"Tasa de Aprobación:                {tasaAprobacion:F1}%");
            Console.WriteLine($"Calificación Promedio General:      {promedioGeneral:F2}/10.00");
            Console.WriteLine("-------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Estudiante con Mayor Nota:");
            Console.WriteLine($" => {mejorEvaluacion.Estudiante} (Materia: {mejorEvaluacion.Asignatura})");
            Console.WriteLine($" => Nota: {mejorEvaluacion.CalcularCalificacionFinal():F2}/10.00 ({mejorEvaluacion.GetType().Name})");
            Console.ResetColor();

            PresionarTeclaParaContinuar();
        }
    }
}