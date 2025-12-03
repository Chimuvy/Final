using System.Collections.Generic;
using System.Web.Mvc;

namespace EF_ChanganaAlexis.Models
{
    public class DashboardViewModel
    {
        // Properties to hold the selected IDs
        public int? SelectedCategoriaId { get; set; }
        public int? SelectedProductoId { get; set; }
        public int? SelectedProveedorId { get; set; }

        // Properties to hold the lists for the dropdowns
        public IEnumerable<SelectListItem> Categorias { get; set; }
        public IEnumerable<SelectListItem> Productos { get; set; }
        public IEnumerable<SelectListItem> Proveedores { get; set; }

        // Properties to hold the details of the selected items
        public Categoria SelectedCategoria { get; set; }
        public Producto SelectedProducto { get; set; }
        public Proveedor SelectedProveedor { get; set; }
    }
}
