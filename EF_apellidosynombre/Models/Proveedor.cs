using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EF_apellidosynombre.Models
{
    public class Proveedor
    {
        [Key]
        public int IdProveedor { get; set; }

        [Required(ErrorMessage = "El nombre del proveedor es obligatorio.")]
        [StringLength(100)]
        public string NombreProveedor { get; set; }

        [StringLength(255)]
        public string Direccion { get; set; }

        [StringLength(100)]
        public string Ciudad { get; set; }

        [StringLength(100)]
        public string Pais { get; set; }

        [StringLength(20)]
        public string Telefono { get; set; }

        public virtual ICollection<Producto> Productos { get; set; }
    }
}
