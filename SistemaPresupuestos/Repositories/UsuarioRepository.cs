namespace SistemaPresupuestos.Repositories;

using SistemaPresupuestos.Models;
using Microsoft.Data.Sqlite;
public class UsuarioRepository : IUserRepository
{
    Usuario user = null;

    private readonly string connectionString = "Data Source=DB/Tienda.db";
   public Usuario? GetUser(string username, string password)
{
    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    const string sql = @"
        SELECT Id, Nombre, User, Pass, Rol
        FROM Usuarios
        WHERE User = @Usuario AND Pass = @Contrasena";
        
    var command = new SqliteCommand(sql, connection);

    command.Parameters.AddWithValue("@Usuario", username);
    command.Parameters.AddWithValue("@Contrasena", password);

    using var reader = command.ExecuteReader();

    if (reader.Read())
    {
        
        return new Usuario
        {
            Id = reader.GetInt32(0),
            Nombre = reader.GetString(1),
            User = reader.GetString(2),
            Pass = reader.GetString(3),
            Rol = reader.GetString(4)
        };
    }

    return null;
}



}







