using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EF_apellidosynombre.Models
{
    public class Categoria
    {
        [Key]
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
        [StringLength(100)]
        public string NombreCategoria { get; set; }

        public virtual ICollection<Producto> Productos { get; set; }
    }
}
