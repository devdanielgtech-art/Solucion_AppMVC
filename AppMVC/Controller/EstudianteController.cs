using System.Collections.Generic;
using AppMVC.Model; // Referencia necesaria al Modelo

namespace AppMVC.Controller //
{
    public class EstudianteController
    {
        // Instancia del DAO para comunicarse con la BD
        EstudianteDAO dao = new EstudianteDAO();

        public List<Estudiante> Listar()
        {
            return dao.Listar();
        }

        
        public bool Guardar(string nombre, string edadTexto)
        {
            int edad;

            if (!int.TryParse(edadTexto, out edad))
            {
                return false; // Retorna falso si la edad no es un número válido
            }

            Estudiante est = new Estudiante();
            est.Nombre = nombre;
            est.Edad = edad;

            dao.Insertar(est);

            return true;
        }
    }
}