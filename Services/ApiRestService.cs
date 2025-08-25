using System.Text.Json;
using GestorClientesApi.Models;

namespace GestorClientesApi.Services
{
    public class ApiRestService
    {
        private readonly HttpClient _httpClient;

        // HttpClient se inyecta desde el contenedor de dependencias
        public ApiRestService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Cliente>> ObtenerClientesApi()
        {
            try
            {
                var response = await _httpClient.GetAsync("https://jsonplaceholder.typicode.com/users");

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Error en la API: {response.StatusCode}");
                }

                var json = await response.Content.ReadAsStringAsync();

                var opciones = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var usuarios = JsonSerializer.Deserialize<List<ApiUsuario>>(json, opciones);

                if (usuarios == null) return new List<Cliente>();

                return usuarios.Select(u => new Cliente
                {
                    Nombre = u.Name,
                    Email = u.Email,
                    Ciudad = u.Address.City
                }).ToList();
            }
            catch (Exception ex)
            {
                // Podrías loguear el error aquí
                Console.WriteLine($"Error al obtener clientes: {ex.Message}");
                return new List<Cliente>();
            }
        }
    }

    public class ApiUsuario
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public Address Address { get; set; }
    }

    public class Address
    {
        public string City { get; set; }
    }
}
