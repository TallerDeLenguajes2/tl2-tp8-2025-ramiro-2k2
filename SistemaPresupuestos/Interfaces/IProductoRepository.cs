using SistemaPresupuestos.Models;
namespace SistemaPresupuestos.Repositories;

public interface IProductoRepository
{
    void Create(Producto producto);
    bool Delete(int id);
    List<Producto> GetAll();
    Producto? GetById(int id);
    void Update(int id, Producto producto);
}