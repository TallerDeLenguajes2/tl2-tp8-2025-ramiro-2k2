using Microsoft.Data.Sqlite;
using SistemaPresupuestos.Models;
namespace SistemaPresupuestos.Repositories;

public class ProductoRepository:IProductoRepository
{
    private readonly string connectionString = "Data Source=DB/Tienda.db";

    public List<Producto> GetAll()
    {
        var productos = new List<Producto>();
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = new SqliteCommand("SELECT * FROM productos", connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            productos.Add(new Producto
            {
                IdProducto = Convert.ToInt32(reader["idProducto"]),
                Descripcion = reader["descripcion"].ToString() ?? "",
                Precio = Convert.ToInt32(reader["precio"])
            });
        }

        return productos;
    }

    public Producto? GetById(int id)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = new SqliteCommand("SELECT * FROM productos WHERE idProducto=@id", connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new Producto
            {
                IdProducto = Convert.ToInt32(reader["idProducto"]),
                Descripcion = reader["descripcion"].ToString() ?? "",
                Precio = Convert.ToInt32(reader["precio"])
            };
        }

        return null;
    }

    public void Create(Producto producto)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = new SqliteCommand("INSERT INTO productos (descripcion, precio) VALUES (@d, @p)", connection);
        command.Parameters.AddWithValue("@d", producto.Descripcion);
        command.Parameters.AddWithValue("@p", producto.Precio);
        command.ExecuteNonQuery();
    }

    public void Update(int id, Producto producto)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = new SqliteCommand("UPDATE productos SET descripcion=@d, precio=@p WHERE idProducto=@id", connection);
        command.Parameters.AddWithValue("@d", producto.Descripcion);
        command.Parameters.AddWithValue("@p", producto.Precio);
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public bool Delete(int id)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = new SqliteCommand("DELETE FROM productos WHERE idProducto=@id", connection);
        command.Parameters.AddWithValue("@id", id);
        int rows = command.ExecuteNonQuery();

        return rows > 0;
    }
}
