using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using EF_ChanganaAlexis.Models;

namespace EF_ChanganaAlexis.Controllers
{
    public class DashboardController : Controller
    {
        private MarketContext db = new MarketContext();

        // GET: Dashboard
        public ActionResult Index(int? categoriaId, int? productoId, int? proveedorId)
        {
            var viewModel = new DashboardViewModel
            {
                Categorias = db.Categorias.Select(c => new SelectListItem
                {
                    Value = c.IdCategoria.ToString(),
                    Text = c.NombreCategoria
                }),
                Productos = db.Productos.Select(p => new SelectListItem
                {
                    Value = p.IdProducto.ToString(),
                    Text = p.NombreProducto
                }),
                Proveedores = db.Proveedores.Select(pr => new SelectListItem
                {
                    Value = pr.IdProveedor.ToString(),
                    Text = pr.NombreProveedor
                }),
                SelectedCategoriaId = categoriaId,
                SelectedProductoId = productoId,
                SelectedProveedorId = proveedorId
            };

            if (categoriaId.HasValue)
            {
                viewModel.SelectedCategoria = db.Categorias.Find(categoriaId.Value);
            }

            if (productoId.HasValue)
            {
                viewModel.SelectedProducto = db.Productos.Include(p => p.Categoria).Include(p => p.Proveedor).FirstOrDefault(p => p.IdProducto == productoId.Value);
            }

            if (proveedorId.HasValue)
            {
                viewModel.SelectedProveedor = db.Proveedores.Find(proveedorId.Value);
            }

            return View(viewModel);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
