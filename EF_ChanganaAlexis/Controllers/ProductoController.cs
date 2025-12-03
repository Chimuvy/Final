using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using EF_ChanganaAlexis.Models;

namespace EF_ChanganaAlexis.Controllers
{
    public class ProductoController : Controller
    {
        private MarketContext db = new MarketContext();

        // GET: Producto
        public ActionResult Index()
        {
            var productos = db.Productos.Include(p => p.Categoria).Include(p => p.Proveedor);
            return View(productos.ToList());
        }

        // GET: Producto/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Producto producto = db.Productos.Include(p => p.Categoria).Include(p => p.Proveedor).SingleOrDefault(p => p.IdProducto == id);
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // GET: Producto/Create
        public ActionResult Create()
        {
            ViewBag.IdCategoria = new SelectList(db.Categorias, "IdCategoria", "NombreCategoria");
            ViewBag.IdProveedor = new SelectList(db.Proveedores, "IdProveedor", "NombreProveedor");
            return View();
        }

        // POST: Producto/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdProducto,NombreProducto,IdProveedor,IdCategoria,CantidadPorUnidad,PrecioUnidad,UnidadesEnExistencia,FechaVenc")] Producto producto)
        {
            if (ModelState.IsValid)
            {
                db.Productos.Add(producto);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IdCategoria = new SelectList(db.Categorias, "IdCategoria", "NombreCategoria", producto.IdCategoria);
            ViewBag.IdProveedor = new SelectList(db.Proveedores, "IdProveedor", "NombreProveedor", producto.IdProveedor);
            return View(producto);
        }

        // GET: Producto/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Producto producto = db.Productos.Include(p => p.Categoria).Include(p => p.Proveedor).SingleOrDefault(p => p.IdProducto == id);
            if (producto == null)
            {
                return HttpNotFound();
            }
            ViewBag.IdCategoria = new SelectList(db.Categorias, "IdCategoria", "NombreCategoria", producto.IdCategoria);
            ViewBag.IdProveedor = new SelectList(db.Proveedores, "IdProveedor", "NombreProveedor", producto.IdProveedor);
            return View(producto);
        }

        // POST: Producto/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdProducto,NombreProducto,IdProveedor,IdCategoria,CantidadPorUnidad,PrecioUnidad,UnidadesEnExistencia,FechaVenc")] Producto producto)
        {
            if (ModelState.IsValid)
            {
                db.Entry(producto).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.IdCategoria = new SelectList(db.Categorias, "IdCategoria", "NombreCategoria", producto.IdCategoria);
            ViewBag.IdProveedor = new SelectList(db.Proveedores, "IdProveedor", "NombreProveedor", producto.IdProveedor);
            return View(producto);
        }

        // GET: Producto/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Producto producto = db.Productos.Include(p => p.Categoria).Include(p => p.Proveedor).SingleOrDefault(p => p.IdProducto == id);
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // POST: Producto/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Producto producto = db.Productos.Find(id);
            db.Productos.Remove(producto);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        // GET: Producto/Buscar
        public ActionResult Buscar()
        {
            return View();
        }

        // POST: Producto/Buscar
        [HttpPost]
        public ActionResult Buscar(string nombreCategoria, string nombreProveedor)
        {
            var productos = db.Productos.Include(p => p.Categoria).Include(p => p.Proveedor);

            if (!string.IsNullOrEmpty(nombreCategoria))
            {
                productos = productos.Where(p => p.Categoria.NombreCategoria.Contains(nombreCategoria));
            }

            if (!string.IsNullOrEmpty(nombreProveedor))
            {
                productos = productos.Where(p => p.Proveedor.NombreProveedor.Contains(nombreProveedor));
            }

            return View("Index", productos.ToList());
        }

        // GET: Producto/BuscarPorFecha
        public ActionResult BuscarPorFecha()
        {
            return View();
        }

        // POST: Producto/BuscarPorFecha
        [HttpPost]
        public ActionResult BuscarPorFecha(System.DateTime? fechaInicio, System.DateTime? fechaFin)
        {
            var productos = db.Productos.Include(p => p.Categoria).Include(p => p.Proveedor);

            if (fechaInicio != null && fechaFin != null)
            {
                productos = productos.Where(p => p.FechaVenc >= fechaInicio && p.FechaVenc <= fechaFin);
            }

            return View("Index", productos.ToList());
        }
    }
}
