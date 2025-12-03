using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF_apellidosynombre.Models
{
    public class Producto
    {
        [Key]
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(100)]
        public string NombreProducto { get; set; }

        public int? IdProveedor { get; set; }

        public int? IdCategoria { get; set; }

        [StringLength(50)]
        public string CantidadPorUnidad { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? PrecioUnidad { get; set; }

        public int? UnidadesEnExistencia { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaVenc { get; set; }

        [ForeignKey("IdProveedor")]
        public virtual Proveedor Proveedor { get; set; }

        [ForeignKey("IdCategoria")]
        public virtual Categoria Categoria { get; set; }
    }
}
