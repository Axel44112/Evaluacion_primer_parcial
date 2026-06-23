using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace Programacion3_Evaluacion
{
    /// <summary>
    /// Ayudante de persistencia de datos en una base de datos local SQLite para el sistema de calificaciones.
    /// Administra la conexión y el CRUD completo con control riguroso de recursos.
    /// </summary>
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        /// <summary>
        /// Inicializa el ayudante de base de datos escolar.
        /// </summary>
        /// <param name="dbPath">Ruta del archivo de base de datos local.</param>
        public DatabaseHelper(string dbPath = "calificaciones.db")
        {
            _connectionString = $"Data Source={dbPath}";
            InicializarBaseDeDatos();
        }

        /// <summary>
        /// Crea la tabla de evaluaciones si no existe en la base de datos local.
        /// </summary>
        private void InicializarBaseDeDatos()
        {
            SqliteConnection connection = null;
            SqliteCommand command = null;

            try
            {
                // 1. Instanciación (Ciclo de vida: Creado)
                connection = new SqliteConnection(_connectionString);
                
                // 2. Apertura (Ciclo de vida: Open)
                connection.Open();

                // 3. Crear comando para estructurar la tabla
                string sql = @"
                    CREATE TABLE IF NOT EXISTS Evaluaciones (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Estudiante TEXT NOT NULL,
                        Asignatura TEXT NOT NULL,
                        Tipo TEXT NOT NULL,
                        PreguntasAcertadas INTEGER NULL,
                        TotalPreguntas INTEGER NULL,
                        NotaCodigo REAL NULL,
                        NotaSustentacion REAL NULL
                    );";

                command = new SqliteCommand(sql, connection);
                
                // 4. Ejecución (Ciclo de vida: Query)
                command.ExecuteNonQuery();
            }
            catch (SqliteException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERROR PERSISTENCIA] Error al estructurar base de datos: {ex.Message}");
                Console.ResetColor();
                throw;
            }
            finally
            {
                // 5. Cierre garantizado de recursos (Ciclo de vida: Close / Dispose)
                if (command != null)
                {
                    command.Dispose();
                }
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        /// <summary>
        /// Registra una nueva evaluación en la base de datos usando Prepared Statements.
        /// </summary>
        /// <param name="evaluacion">Instancia de la evaluación a guardar.</param>
        public void RegistrarEvaluacion(EvaluacionEscolar evaluacion)
        {
            SqliteConnection connection = null;
            SqliteCommand command = null;

            try
            {
                connection = new SqliteConnection(_connectionString);
                connection.Open();

                string sql = @"
                    INSERT INTO Evaluaciones (Estudiante, Asignatura, Tipo, PreguntasAcertadas, TotalPreguntas, NotaCodigo, NotaSustentacion)
                    VALUES ($estudiante, $asignatura, $tipo, $preguntasAcertadas, $totalPreguntas, $notaCodigo, $notaSustentacion);
                    SELECT last_insert_rowid();";

                command = new SqliteCommand(sql, connection);
                
                // Parámetros preparados para prevención de SQL Injection
                command.Parameters.AddWithValue("$estudiante", evaluacion.Estudiante);
                command.Parameters.AddWithValue("$asignatura", evaluacion.Asignatura);

                if (evaluacion is ExamenTeorico et)
                {
                    command.Parameters.AddWithValue("$tipo", "Teorico");
                    command.Parameters.AddWithValue("$preguntasAcertadas", et.PreguntasAcertadas);
                    command.Parameters.AddWithValue("$totalPreguntas", et.TotalPreguntas);
                    command.Parameters.AddWithValue("$notaCodigo", DBNull.Value);
                    command.Parameters.AddWithValue("$notaSustentacion", DBNull.Value);
                }
                else if (evaluacion is ExamenPractico ep)
                {
                    command.Parameters.AddWithValue("$tipo", "Practico");
                    command.Parameters.AddWithValue("$preguntasAcertadas", DBNull.Value);
                    command.Parameters.AddWithValue("$totalPreguntas", DBNull.Value);
                    command.Parameters.AddWithValue("$notaCodigo", ep.NotaCodigo);
                    command.Parameters.AddWithValue("$notaSustentacion", ep.NotaSustentacion);
                }
                else
                {
                    throw new ArgumentException("Tipo de evaluación escolar no reconocido.");
                }

                long insertId = (long)command.ExecuteScalar();
                evaluacion.Id = (int)insertId;
            }
            catch (SqliteException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERROR BD] Fallo de base de datos al registrar evaluación: {ex.Message}");
                Console.ResetColor();
                throw;
            }
            finally
            {
                if (command != null) command.Dispose();
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        /// <summary>
        /// Recupera y mapea polimórficamente todas las evaluaciones escolares persistidas.
        /// </summary>
        /// <returns>Lista de evaluaciones.</returns>
        public List<EvaluacionEscolar> ObtenerTodasLasEvaluaciones()
        {
            List<EvaluacionEscolar> lista = new List<EvaluacionEscolar>();
            SqliteConnection connection = null;
            SqliteCommand command = null;
            SqliteDataReader reader = null;

            try
            {
                connection = new SqliteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT Id, Estudiante, Asignatura, Tipo, PreguntasAcertadas, TotalPreguntas, NotaCodigo, NotaSustentacion FROM Evaluaciones;";
                command = new SqliteCommand(sql, connection);
                
                // Mapear resultados iterando el Reader (Ciclo de vida: Fetch)
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["Id"]);
                    string estudiante = Convert.ToString(reader["Estudiante"]);
                    string asignatura = Convert.ToString(reader["Asignatura"]);
                    string tipo = Convert.ToString(reader["Tipo"]);

                    if (tipo == "Teorico")
                    {
                        int acertadas = Convert.ToInt32(reader["PreguntasAcertadas"]);
                        int total = Convert.ToInt32(reader["TotalPreguntas"]);
                        lista.Add(new ExamenTeorico(id, estudiante, asignatura, acertadas, total));
                    }
                    else if (tipo == "Practico")
                    {
                        decimal notaCodigo = Convert.ToDecimal(reader["NotaCodigo"]);
                        decimal notaSustentacion = Convert.ToDecimal(reader["NotaSustentacion"]);
                        lista.Add(new ExamenPractico(id, estudiante, asignatura, notaCodigo, notaSustentacion));
                    }
                }
            }
            catch (SqliteException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERROR BD] Fallo al consultar base de datos: {ex.Message}");
                Console.ResetColor();
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }
                if (command != null) command.Dispose();
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }

            return lista;
        }

        /// <summary>
        /// Modifica las notas de una evaluación registrada.
        /// </summary>
        /// <param name="evaluacion">Instancia modificada con su ID correspondiente.</param>
        public void ActualizarEvaluacion(EvaluacionEscolar evaluacion)
        {
            SqliteConnection connection = null;
            SqliteCommand command = null;

            try
            {
                connection = new SqliteConnection(_connectionString);
                connection.Open();

                string sql = @"
                    UPDATE Evaluaciones
                    SET Estudiante = $estudiante,
                        Asignatura = $asignatura,
                        PreguntasAcertadas = $preguntasAcertadas,
                        TotalPreguntas = $totalPreguntas,
                        NotaCodigo = $notaCodigo,
                        NotaSustentacion = $notaSustentacion
                    WHERE Id = $id;";

                command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("$id", evaluacion.Id);
                command.Parameters.AddWithValue("$estudiante", evaluacion.Estudiante);
                command.Parameters.AddWithValue("$asignatura", evaluacion.Asignatura);

                if (evaluacion is ExamenTeorico et)
                {
                    command.Parameters.AddWithValue("$preguntasAcertadas", et.PreguntasAcertadas);
                    command.Parameters.AddWithValue("$totalPreguntas", et.TotalPreguntas);
                    command.Parameters.AddWithValue("$notaCodigo", DBNull.Value);
                    command.Parameters.AddWithValue("$notaSustentacion", DBNull.Value);
                }
                else if (evaluacion is ExamenPractico ep)
                {
                    command.Parameters.AddWithValue("$preguntasAcertadas", DBNull.Value);
                    command.Parameters.AddWithValue("$totalPreguntas", DBNull.Value);
                    command.Parameters.AddWithValue("$notaCodigo", ep.NotaCodigo);
                    command.Parameters.AddWithValue("$notaSustentacion", ep.NotaSustentacion);
                }

                int filasAfectadas = command.ExecuteNonQuery();
                if (filasAfectadas == 0)
                {
                    throw new KeyNotFoundException($"No se localizó evaluación con ID {evaluacion.Id}.");
                }
            }
            catch (SqliteException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERROR BD] Fallo al actualizar evaluación: {ex.Message}");
                Console.ResetColor();
                throw;
            }
            finally
            {
                if (command != null) command.Dispose();
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        /// <summary>
        /// Elimina físicamente un registro de evaluación por su ID.
        /// </summary>
        /// <param name="id">ID de la evaluación a eliminar.</param>
        public void EliminarEvaluacion(int id)
        {
            SqliteConnection connection = null;
            SqliteCommand command = null;

            try
            {
                connection = new SqliteConnection(_connectionString);
                connection.Open();

                string sql = "DELETE FROM Evaluaciones WHERE Id = $id;";
                command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("$id", id);

                int filasAfectadas = command.ExecuteNonQuery();
                if (filasAfectadas == 0)
                {
                    throw new KeyNotFoundException($"No se localizó evaluación con ID {id}.");
                }
            }
            catch (SqliteException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERROR BD] Fallo al eliminar evaluación: {ex.Message}");
                Console.ResetColor();
                throw;
            }
            finally
            {
                if (command != null) command.Dispose();
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
    }
}
