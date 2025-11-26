using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaPresupuestos.Models;
using SistemaPresupuestos.Repositories;
using SistemaPresupuestos.Web.ViewModels;

namespace SistemaPresupuestos.Controllers;

    public class PresupuestosController : Controller
    {
        private readonly IPresupuestoRepository _repo;
        private readonly IProductoRepository _productoRepo;

        public PresupuestosController(IPresupuestoRepository repo,IProductoRepository repoprod)
        {
            _repo = repo;
            _productoRepo = repoprod;
        }

        // === LISTADO ===
        [HttpGet]
        public IActionResult Index()
        {
            var presupuestos = _repo.GetAll();
            return View(presupuestos);
        }

        // === DETALLE ===
        [HttpGet]
public IActionResult Details(int id)
{
    var presupuesto = _repo.GetById(id);
    if (presupuesto == null)
        return NotFound();

    // Convertir a ViewModel
    var viewModel = new PresupuestoViewModel
    {
        IdPresupuesto = presupuesto.IdPresupuesto,
        NombreDestinatario = presupuesto.NombreDestinatario,
        FechaCreacion = DateTime.Parse(presupuesto.FechaCreacion),
        Detalle = presupuesto.Detalle // este va si ya meti  List<DetallePresupuesto>
    };

    return View(viewModel);
}

        // === CREAR ===
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Presupuestos());
        }

        [HttpPost]
        public IActionResult Create(Presupuestos p)
        {
            if (!ModelState.IsValid)
                return View(p);

            _repo.Create(p);
            return RedirectToAction(nameof(Index));
        }

        // === ELIMINAR ===
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var presupuesto = _repo.GetById(id);
            if (presupuesto == null)
                return NotFound();

            return View(presupuesto);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _repo.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        // === AGREGAR PRODUCTO  ===
        // GET: Presupuestos/AgregarProducto/{id}
        [HttpGet]
        public IActionResult AgregarProducto(int id)
        {
            // 1. Obtener productos para el dropdown
            var productos = _productoRepo.GetAll();

            // 2. Crear ViewModel
            var model = new AgregarProductoViewModel
            {
                IdPresupuesto = id,
                ListaProductos = new SelectList(productos, "IdProducto", "Descripcion")
            };

            // 3. Enviar vista con el ViewModel
            return View(model);
        }

        // POST: Presupuestos/AgregarProducto
       [HttpPost]
public IActionResult AgregarProducto(AgregarProductoViewModel model)
{
    Console.WriteLine($"POST AgregarProducto recibido: IdPresupuesto={model.IdPresupuesto}, IdProducto={model.IdProducto}, Cantidad={model.Cantidad}");
    Console.WriteLine($"ModelState válido: {ModelState.IsValid}");
foreach (var error in ModelState)
{
    foreach (var subError in error.Value.Errors)
    {
        Console.WriteLine($"Error en {error.Key}: {subError.ErrorMessage}");
    }
}


            if (!ModelState.IsValid)
            {
                Console.WriteLine("ModelState inválido. Recargando vista...");
                var productos = _productoRepo.GetAll();
                model.ListaProductos = new SelectList(productos, "IdProducto", "Descripcion");
                return View(model);
            }

    _repo.AddProduct(model.IdPresupuesto, model.IdProducto!.Value, model.Cantidad);
    return RedirectToAction(nameof(Details), new { id = model.IdPresupuesto });
}
    

      [HttpGet]
        public IActionResult AccesoDenegado()
        {
           
            return View();
        }

}
