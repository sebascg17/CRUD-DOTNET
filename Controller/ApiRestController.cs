using Microsoft.AspNetCore.Mvc;
using GestorClientesApi.Services;

namespace GestorClientesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiRestController : ControllerBase
    {
        private readonly ApiRestService _apiRestService;

        public ApiRestController(ApiRestService apiRestService)
        {
            _apiRestService = apiRestService;
        }

        [HttpGet("clientes-externos")]
        public async Task<IActionResult> GetClientesExternos()
        {
            var clientes = await _apiRestService.ObtenerClientesApi();
            return Ok(clientes);
        }
    }
}
