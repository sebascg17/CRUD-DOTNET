using ServiceReference; // Este es el namespace del archivo Reference.cs

namespace GestorClientesApi.Services
{
    public class SoapService
    {
        private readonly CalculatorSoapClient _client;

        public SoapService()
        {
            // Inicializa el cliente usando la configuración generada
            _client = new CalculatorSoapClient(CalculatorSoapClient.EndpointConfiguration.CalculatorSoap);
        }

    }
}
