using GestorClientesApi.Models;
using GestorClientesApi.Data;
using Microsoft.AspNetCore.Mvc;

namespace GestorClientesApi.Controller
{
  [ApiController]
  [Route("api/[controller]")]
  public class ClientesController : ControllerBase
  {
    private readonly ClienteRepository _repo = new ClienteRepository();

    [HttpGet]
    public IEnumerable<Cliente> Get() => _repo.GetClientes();

    [HttpPost]
    public IActionResult Post([FromBody] Cliente cliente)
    {
        _repo.InsertarCliente(cliente);
        return Ok("Cliente insertado correctamente");
    }
  }
}