using _20241930024_EldaVelasquez_WebApiLibros.Models;

namespace _20241930024_EldaVelasquez_WebApiLibros.Services.Domain
{
    public class LibroDomainService
    {
        public bool ValidarLibro(Libro libro)
        {
            return !string.IsNullOrEmpty(libro.Titulo) && !string.IsNullOrEmpty(libro.Autor);
        }
    }
}