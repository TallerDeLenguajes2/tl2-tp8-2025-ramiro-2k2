using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SistemaPresupuestos.Web.ViewModels
{
    public class AgregarProductoViewModel
    {
        public int IdPresupuesto { get; set; }

        [Display(Name = "Producto")]
        [Required(ErrorMessage = "Debe seleccionar un producto.")]
        public int? IdProducto { get; set; }

        [Display(Name = "Cantidad")]
        [Required(ErrorMessage = "Debe ingresar una cantidad.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0.")]
        public int Cantidad { get; set; }

        // Debe ser null  para evitar validación automática
        public SelectList? ListaProductos { get; set; }
    }
}
