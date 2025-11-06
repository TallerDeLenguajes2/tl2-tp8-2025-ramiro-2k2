using Microsoft.AspNetCore.Mvc;
using SistemaPresupuestos.Models;
using SistemaPresupuestos.Repositories;

namespace SistemaPresupuestos.Controllers
{
    // Controlador que gestiona los presupuestos
    public class PresupuestosController : Controller
    {
        private readonly PresupuestoRepository _repo;

        public PresupuestosController()
        {
            _repo = new PresupuestoRepository();
        }

        // GET: /Presupuestos
        // Muestra la lista de todos los presupuestos
        [HttpGet]
        public IActionResult Index()
        {
            var presupuestos = _repo.GetAll();
            return View(presupuestos);
        }

        // GET: /Presupuestos/Details/5
        // Muestra un presupuesto específico junto con sus productos asociados
        [HttpGet]
public IActionResult Details(int id)
{
    var presupuesto = _repo.GetById(id);
    if (presupuesto == null)
        return NotFound();

    // cargar lista de productos disponibles para seleccionar
    var productosRepo = new ProductoRepository();
    var productos = productosRepo.GetAll();

    ViewBag.Productos = productos;
    return View(presupuesto);
}


        // GET: /Presupuestos/Create
        // Muestra el formulario para crear un nuevo presupuesto
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Presupuestos());
        }

        // POST: /Presupuestos/Create
        // Guarda el nuevo presupuesto en la base de datos
        [HttpPost]
        public IActionResult Create(Presupuestos p)
        {
            if (!ModelState.IsValid)
            {
                return View(p); // Si hay errores, se muestra el formulario con los datos
            }

            _repo.Create(p); // Inserta el presupuesto en la DB
            return RedirectToAction("Index");
        }

        // GET: /Presupuestos/Delete/5
        // Muestra la vista de confirmación para eliminar un presupuesto
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var presupuesto = _repo.GetById(id);
            if (presupuesto == null)
            {
                return NotFound();
            }
            return View(presupuesto);
        }

        // POST: /Presupuestos/Delete
        // Elimina el presupuesto y sus detalles asociados
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _repo.Delete(id);
            return RedirectToAction("Index");
        }

        // POST: /Presupuestos/AddProduct
        // Agrega un producto a un presupuesto ya existente (usa el método AddProduct del repo)
        [HttpPost]
        public IActionResult AddProduct(int idPresupuesto, int idProducto, int cantidad)
        {
            try
            {
                _repo.AddProduct(idPresupuesto, idProducto, cantidad);
                return RedirectToAction("Details", new { id = idPresupuesto });
            }
            catch
            {
                return BadRequest("Error al agregar producto al presupuesto");
            }
        }
    }
}
