
using System.Collections.Generic;
namespace SistemaPresupuestos.Models;

public class Presupuestos
{
    public int IdPresupuesto { get; set; }
    public string NombreDestinatario { get; set; } = string.Empty;
    public string FechaCreacion { get; set; } = DateTime.Now.ToString("dd-MM-yyyy");
    public List<PresupuestoDetalle> Detalle { get; set; } = new();

    public float MontoPresupuesto()
        => Detalle.Sum(d => d.Producto.Precio * d.Cantidad);

    public float MontoPresupuestoConIva()
        => MontoPresupuesto() * 1.21f;

    public int CantidadProductos()
        => Detalle.Sum(p => p.Cantidad);
}
