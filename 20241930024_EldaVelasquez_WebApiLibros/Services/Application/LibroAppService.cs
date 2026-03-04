using _20241930024_EldaVelasquez_WebApiLibros.Models;
using _20241930024_EldaVelasquez_WebApiLibros.Services.Domain;

namespace _20241930024_EldaVelasquez_WebApiLibros.Services.Application
{
    public class LibroAppService
    {
        private static List<Libro> _libros = new List<Libro>
        {
            new Libro { Id = 1, Titulo = "Imitación de Cristo", Autor = "Tomás de Kempis" },
            new Libro { Id = 2, Titulo = "Las Moradas", Autor = "Santa Teresa de Jesús" },
            new Libro { Id = 3, Titulo = "Confesiones", Autor = "San Agustín" },
            new Libro { Id = 4, Titulo = "Suma Teológica", Autor = "Santo Tomás de Aquino" },
            new Libro { Id = 5, Titulo = "Historia de un Alma", Autor = "Santa Teresita del Niño Jesús" }
        };

        private readonly LibroDomainService _domainService;

        public LibroAppService(LibroDomainService domainService)
        {
            _domainService = domainService;
        }

        public List<Libro> GetLibros() => _libros;

        public Libro? GetLibro(int id) => _libros.FirstOrDefault(x => x.Id == id);

        public bool AddLibro(Libro libro)
        {
            if (!_domainService.ValidarLibro(libro)) return false;
            _libros.Add(libro);
            return true;
        }

        public bool UpdateLibro(Libro libroActualizado)
        {
            var index = _libros.FindIndex(x => x.Id == libroActualizado.Id);
            if (index == -1 || !_domainService.ValidarLibro(libroActualizado)) return false;
            _libros[index] = libroActualizado;
            return true;
        }

        public bool DeleteLibro(int id)
        {
            var libro = GetLibro(id);
            if (libro == null) return false;
            _libros.Remove(libro);
            return true;
        }
    }
}