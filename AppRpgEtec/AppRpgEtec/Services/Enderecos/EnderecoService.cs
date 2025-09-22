using AppRpgEtec.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppRpgEtec.Services.Enderecos
{
    public class EnderecoService : Request
    {
        private readonly Request _request;
        private const string _apiUrlBase = "https://nominatim.openstreetmap.org/search?format=json&q=";

        public EnderecoService()
        {
            _request = new Request();
        }

        // Se precisar token, pode seguir o padrão do UsuarioService
        private string _token = string.Empty;
        public EnderecoService(string token)
        {
            _request = new Request();
            _token = token;
        }

        // Método para buscar endereço pelo CEP
        public async Task<List<Endereco>> GetEnderecoPorCepAsync(string cep)
        {
            // Concatenar o CEP à URL base
            string urlComplementar = cep;

            // A API retorna uma lista de Enderecos em JSON
            List<Endereco> enderecos = await _request.GetAsync<List<Endereco>>(
                _apiUrlBase + urlComplementar, string.Empty);

            return enderecos;
        }
    }
}
