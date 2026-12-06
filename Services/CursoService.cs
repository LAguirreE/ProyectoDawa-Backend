using GestionCursosApi.Models;

namespace GestionCursosApi.Services
{
    public class CursoService
    {
        private readonly List<Curso> cursos = new()
        {
            new Curso { Id = 1, Nombre = "Desarrollo de Aplicaciones Web", Docente = "Ing. Joel Barba", Activo = true },
            new Curso { Id = 2, Nombre = "Fundamentos de Programación", Docente = "Ing. Miguel Molina", Activo = true },
            new Curso { Id = 3, Nombre = "Ingeniería de Software", Docente = "Ing. Tania Peralta", Activo = false }
        };

        // El servicio es compartido: cada operación accede a la lista por turno.
        private readonly object acceso = new();

        public List<Curso> ObtenerTodos()
        {
            lock (acceso)
            {
                return cursos.ToList();
            }
        }

        public Curso? ObtenerPorId(int id)
        {
            lock (acceso)
            {
                return cursos.FirstOrDefault(curso => curso.Id == id);
            }
        }

        public Curso Agregar(Curso nuevoCurso)
        {
            lock (acceso)
            {
                nuevoCurso.Id = cursos.Count == 0 ? 1 : cursos.Max(curso => curso.Id) + 1;
                nuevoCurso.Nombre = nuevoCurso.Nombre.Trim();
                nuevoCurso.Docente = nuevoCurso.Docente.Trim();
                cursos.Add(nuevoCurso);
                return nuevoCurso;
            }
        }

        public Curso? Actualizar(int id, Curso cursoActualizado)
        {
            lock (acceso)
            {
                var posicion = cursos.FindIndex(curso => curso.Id == id);
                if (posicion < 0)
                {
                    return null;
                }

                cursoActualizado.Id = id;
                cursoActualizado.Nombre = cursoActualizado.Nombre.Trim();
                cursoActualizado.Docente = cursoActualizado.Docente.Trim();
                cursos[posicion] = cursoActualizado;
                return cursoActualizado;
            }
        }

        public bool Eliminar(int id)
        {
            lock (acceso)
            {
                var curso = cursos.FirstOrDefault(curso => curso.Id == id);
                return curso != null && cursos.Remove(curso);
            }
        }
    }
}
