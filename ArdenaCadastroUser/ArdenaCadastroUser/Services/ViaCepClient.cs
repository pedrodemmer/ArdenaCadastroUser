using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using ArdenaCadastroUser.Models;

namespace ArdenaCadastroUser.Services
{
    public class ViaCepClient
    {
        private readonly HttpClient _http = new HttpClient { BaseAddress = new Uri("https://viacep.com.br/") };

        public async Task<Endereco?> GetEnderecoAsync(int cep)
        {
            var cepStr = cep.ToString("D8"); // garante zeros à esquerda
            var url = $"ws/{cepStr}/json/";
            using var res = await _http.GetAsync(url);
            if (!res.IsSuccessStatusCode) return null;

            var content = await res.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var viacep = JsonSerializer.Deserialize<ViaCepResponse>(content, options);
            if (viacep == null || viacep.Erro) return null;

            return new Endereco
            {
                Cep = viacep.Cep,
                Logradouro = viacep.Logradouro,
                Complemento = viacep.Complemento,
                Bairro = viacep.Bairro,
                Cidade = viacep.Localidade,
                Estado = viacep.Uf
            };
        }

        private class ViaCepResponse
        {
            public string? Cep { get; set; }
            public string? Logradouro { get; set; }
            public string? Complemento { get; set; }
            public string? Bairro { get; set; }
            public string? Localidade { get; set; }
            public string? Uf { get; set; }
            public bool Erro { get; set; }
        }
    }
}