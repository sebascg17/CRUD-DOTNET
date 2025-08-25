using Microsoft.Data.SqlClient;
using GestorClientesApi.Models;
using System.Reflection.Metadata.Ecma335;

namespace GestorClientesApi.Data
{
  public class ClienteRepository
  {
    private readonly string _connectionString = 
    "Server=localhost;Database=GestorClientesDB;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";

    public IEnumerable<Cliente> GetClientes()
    {
      var clientes = new List<Cliente>();
      using var con = new SqlConnection(_connectionString);
      con.Open();
      using var cmd = new SqlCommand("SELECT * FROM Clientes", con);
      using var reader = cmd.ExecuteReader();
      while (reader.Read())
      {
        clientes.Add(new Cliente
        {
          Id = (int)reader["Id"],
          Nombre = (string)reader["Nombre"],
          Email = (string)reader["Email"],
          Ciudad = (string)reader["Ciudad"]
        });
      }
      return clientes;
    }
    
  public void InsertarCliente(Cliente cliente)
    {
      using var con = new SqlConnection(_connectionString);
      con.Open();
      var cmd = new SqlCommand("INSERT INTO Clientes (Nombre, Email, Ciudad) VALUES (@Nombre, @Email, @Ciudad)", con);
      cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
      cmd.Parameters.AddWithValue("@Email", cliente.Email);
      cmd.Parameters.AddWithValue("@Ciudad", cliente.Ciudad);
      cmd.ExecuteNonQuery();
    }
  }
}