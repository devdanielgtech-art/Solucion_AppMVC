using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;

namespace AppMVC.Model
{
    public class EstudianteDAO
    {
        // Cadena de conexión use  . o directo la ruta de sqlserver
        string conexion = @"Server=(localdb)\MSSQLLocalDB;Database=Colegio;Trusted_Connection=True;TrustServerCertificate=True;";

         
        // Método para listar estudiantes desde la BD
        public List<Estudiante> Listar()
        {
            List<Estudiante> lista = new List<Estudiante>();

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT Id, Nombre, Edad FROM Estudiante";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        Estudiante est = new Estudiante();
                        est.Id = Convert.ToInt32(dr["Id"]);
                        est.Nombre = dr["Nombre"].ToString();
                        est.Edad = Convert.ToInt32(dr["Edad"]);
                        lista.Add(est);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar: " + ex.Message);
                }
            }
            return lista;
        }

        // Método para insertar un nuevo registro
        public void Insertar(Estudiante est)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();
                string query = "INSERT INTO Estudiante (Nombre, Edad) VALUES (@Nombre, @Edad)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Nombre", est.Nombre);
                cmd.Parameters.AddWithValue("@Edad", est.Edad);

                cmd.ExecuteNonQuery();
            }
        }
    }
}