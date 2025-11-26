using SistemaPresupuestos.Models;

namespace SistemaPresupuestos.Repositories;

public interface IPresupuestoRepository
{
    void AddProduct(int idPresupuesto, int idProducto, int cantidad);
    void Create(Presupuestos presupuesto);
    bool Delete(int id);
    List<Presupuestos> GetAll();
    Presupuestos? GetById(int id);
}
