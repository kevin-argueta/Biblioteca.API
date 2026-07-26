using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Biblioteca.Entites.Dtos
{
    public class LibroDto
    {
        public int Codigo { get; set; }
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(50, ErrorMessage = "El campo {0} no puede tener mas de {1} caracteres")]
        public string Titulo { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        public int AutorId { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        public int EditorialId { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        public DateTime FechaLanzamiento { get; set; }
    }
}
