using Microsoft.AspNetCore.Mvc;
using SistemaPresupuestos.Repositories;
using SistemaPresupuestos.Models;
using System.Collections.Generic;

// Controlador que maneja todas las acciones relacionadas con Productos
public class ProductosController : Controller
{
    // Campo privado para acceder a la base de datos a través del repositorio
    private readonly ProductoRepository _productosRepository;

    // Constructor: se ejecuta una sola vez cuando se crea el controlador.
    // Se usa para inicializar el repositorio.
    public ProductosController()
    {
        _productosRepository = new ProductoRepository();
    }

    // GET: /Productos
    // Muestra la lista de productos almacenados en la base de datos.
    // Se ejecuta cuando el usuario entra a la página principal de productos.
    [HttpGet]
    public IActionResult Index()
    {
        // Llama al repositorio para obtener todos los productos.
        List<Producto> productos = _productosRepository.GetAll();

        // Envía la lista de productos a la vista Index.cshtml
        return View(productos);
    }

    // GET: /Productos/CrearProducto
    // Muestra el formulario vacío para crear un nuevo producto.
    [HttpGet]
    public IActionResult Create()
    {
        // Crea un objeto Producto vacío para que la vista lo use como modelo.
        var producto = new Producto();

        // Retorna la vista del formulario con ese modelo.
        return View(producto);
    }

    // POST: /Productos/CrearProducto
    // Este método recibe los datos del formulario cuando el usuario presiona "Guardar".
    [HttpPost]
    public IActionResult Create(Producto producto)
    {
        // Verifica si el formulario tiene datos válidos.
        // ModelState.IsValid revisa si el modelo cumple las reglas (por ejemplo, campos obligatorios).
        if (ModelState.IsValid)
        {
            // Llama al repositorio para insertar el nuevo producto en la base.
            _productosRepository.Create(producto);

            // Redirige al usuario a la lista de productos una vez creado.
            return RedirectToAction("Index");
        }

        // Si hay errores, vuelve a mostrar el formulario con los datos ingresados.
        return View(producto);
    }

//ver detalles
    [HttpGet]
public IActionResult Details(int id)
{
    var producto = _productosRepository.GetById(id);
    if (producto == null)
    {
        return NotFound();
    }

    return View(producto);
}


    // GET: /Productos/EditarProducto/5
    // Muestra el formulario con los datos de un producto existente.
    [HttpGet]
    public IActionResult Update(int id)
    {
        // Busca el producto por su ID.
        var producto = _productosRepository.GetById(id);
        if (producto == null)
        {
            return NotFound(); //  404 si no existe
        }

        // Muestra el formulario con los datos del producto para editar.
        return View(producto);
    }

    // POST: /Productos/EditarProducto
    // Guarda los cambios del producto editado.
    [HttpPost]
    public IActionResult Update(Producto producto)
    {
        if (ModelState.IsValid)
        {
            _productosRepository.Update(producto.IdProducto,producto);
            return RedirectToAction("Index");
        }
        return View(producto);
    }

    // GET: /Productos/EliminarProducto/5
    // Muestra una vista para confirmar si el usuario quiere eliminar el producto.
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var producto = _productosRepository.GetById(id);
        if (producto == null)
        {
            return NotFound();
        }
        return View(producto);
    }

    // POST: /Productos/EliminarProductoConfirmado
    // Elimina definitivamente el producto de la base de datos.
    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        _productosRepository.Delete(id);
        return RedirectToAction("Index");
    }
}
