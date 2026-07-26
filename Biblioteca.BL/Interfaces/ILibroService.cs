using Biblioteca.Entites.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.BL.Interfaces
{
    public interface ILibroService
    {
        public Task<List<LibroDto>> GetLibrosAsync();
        public Task<LibroDto?> GetLibroByIdAsync(int id);
        public Task<int> InsertLibroAsync(LibroDto libroDto);
        public Task<LibroDto?> UpdateLibroAsync(LibroDto libroDto);
        public Task<bool> DeleteLibroAsync(int id);

    }
}
