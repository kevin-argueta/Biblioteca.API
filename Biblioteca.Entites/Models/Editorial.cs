using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Entites.Models
{
    public class Editorial
    {
        [Key]
        public int Id { get; set; }
        public required string Nombre { get; set; }
    }
}
