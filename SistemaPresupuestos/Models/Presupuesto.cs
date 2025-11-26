
using System.Collections.Generic;
using System.Linq;

namespace SistemaPresupuestos.Models
{

    public class Presupuestos
    {
        public int IdPresupuesto { get; set; }
        public string NombreDestinatario { get; set; } = string.Empty;
        public string FechaCreacion { get; set; } = DateTime.Now.ToString("dd-MM-yyyy");
        public List<PresupuestoDetalle> Detalle { get; set; } = new();

        public decimal MontoPresupuesto()
            => Detalle.Sum(d => d.Producto.Precio * d.Cantidad);

        public decimal MontoPresupuestoConIva()
            => MontoPresupuesto() * 1.21m;

        public int CantidadProductos()
            => Detalle.Sum(p => p.Cantidad);
    }
}