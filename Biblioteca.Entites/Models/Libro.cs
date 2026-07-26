using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Biblioteca.Entites.Models
{
    public class Libro
    {
        [Key]
        public int Id { get; set; }
        public required string Titulo { get; set; }
        public  int AutorId { get; set; }
        public  int EditorialId { get; set; }
        public  DateTime FechaLanzamiento { get; set; }
    }
}
