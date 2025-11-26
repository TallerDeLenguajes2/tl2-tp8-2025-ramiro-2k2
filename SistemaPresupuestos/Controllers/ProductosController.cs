using Microsoft.AspNetCore.Mvc;
using SistemaPresupuestos.Repositories;
using SistemaPresupuestos.Models;
using System.Collections.Generic;
using SistemaPresupuestos.Web.ViewModels;


// Controlador que maneja todas las acciones relacionadas con Productos
public class ProductosController : Controller
{
    // Campo privado para acceder a la base de datos a través del repositorio
    private readonly IProductoRepository _productosRepository;
    private readonly IAuthenticationService _authService;

    // Constructor: se ejecuta una sola vez cuando se crea el controlador.
    // Se usa para inicializar el repositorio.
    public ProductosController(IProductoRepository prodRepo,
IAuthenticationService authService)
    {
        _productosRepository = prodRepo;
        _authService=authService;
    }

    // GET: /Productos
    // Muestra la lista de productos almacenados en la base de datos.
    // Se ejecuta cuando el usuario entra a la página principal de productos.
    [HttpGet]
    public IActionResult Index()
    {
        // Aplicamos el chequeo de seguridad
         var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;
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
        // Aplicamos el chequeo de seguridad
         var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;
        // Crea un objeto Producto vacío para que la vista lo use como modelo.
        var producto = new Producto();

        // Retorna la vista del formulario con ese modelo.
        return View(producto);
    }

    // POST: /Productos/CrearProducto
    // Este método recibe los datos del formulario cuando el usuario presiona "Guardar".
    [HttpPost] public IActionResult Create(ProductoViewModel productoVM)
    {
        // Aplicamos el chequeo de seguridad
         var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;
        //  Validación del ViewModel
        if (!ModelState.IsValid)
        {
            // Si hay errores, devuelve el mismo ViewModel a la vista
            return View(productoVM);
        }

        // Mapeo manual del ViewModel al Modelo real
        var producto = new Producto
        {
            Descripcion = productoVM.Descripcion,
            Precio = productoVM.Precio
        };

        //  Guardar en la base de datos
        _productosRepository.Create(producto);

        //  Redirigir a la lista de productos
        return RedirectToAction("Index");
    }


//ver detalles
    [HttpGet]
public IActionResult Details(int id)
{
    // Aplicamos el chequeo de seguridad
         var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;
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
        // Aplicamos el chequeo de seguridad
         var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;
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
        // Aplicamos el chequeo de seguridad
         var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;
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
        // Aplicamos el chequeo de seguridad
         var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;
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
        // Aplicamos el chequeo de seguridad
         var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;
        _productosRepository.Delete(id);
        return RedirectToAction("Index");
    }
private IActionResult CheckAdminPermissions()
 {
 // 1. No logueado? -> vuelve al login
 if (!_authService.IsAuthenticated())
 {
 return RedirectToAction("Index", "Login");
 }

 // 2. No es Administrador? -> Da Error
 if (!_authService.HasAccessLevel("Administrador"))
 {
 // Llamamos a AccesoDenegado (llama a la vista correspondiente de Productos)
 return RedirectToAction(nameof(AccesoDenegado));
 }
 return null; // Permiso concedido
 }
 public IActionResult AccesoDenegado()
{
 // El usuario está logueado, pero no tiene el rol suficiente.
 return View();
}

}
