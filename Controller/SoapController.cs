using Microsoft.AspNetCore.Mvc;
using ServiceReference; // 👈 Esto es el namespace que se generó con dotnet-svcutil

namespace GestorClientesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SoapController : ControllerBase
    {
        private readonly CalculatorSoapClient _soapClient;

        public SoapController()
        {
            // 👇 Instancia del cliente SOAP generado
            _soapClient = new CalculatorSoapClient(CalculatorSoapClient.EndpointConfiguration.CalculatorSoap);
        }

        [HttpGet("sumar")]
        public async Task<IActionResult> Sumar(int a, int b)
        {
            var resultado = await _soapClient.AddAsync(a, b);
            return Ok(new { Operacion = $"{a} + {b}", Resultado = resultado });
        }

        [HttpGet("restar")]
        public async Task<IActionResult> Restar(int a, int b)
        {
            var resultado = await _soapClient.SubtractAsync(a, b);
            return Ok(new { Operacion = $"{a} - {b}", Resultado = resultado });
        }

        [HttpGet("multiplicar")]
        public async Task<IActionResult> Multiplicar(int a, int b)
        {
            var resultado = await _soapClient.MultiplyAsync(a, b);
            return Ok(new { Operacion = $"{a} * {b}", Resultado = resultado });
        }

        [HttpGet("dividir")]
        public async Task<IActionResult> Dividir(int a, int b)
        {
            var resultado = await _soapClient.DivideAsync(a, b);
            return Ok(new { Operacion = $"{a} / {b}", Resultado = resultado });
        }
    }
}
