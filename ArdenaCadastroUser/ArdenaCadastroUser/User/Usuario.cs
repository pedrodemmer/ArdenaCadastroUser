using System;
using ArdenaCadastroUser.Models;

namespace ArdenaCadastroUser.User
{
    public class Usuario
    {
        public string Nome { get; set; }
        public string Cpf { get; set; }
        public int CEP { get; set; }
        public string Logradouro { get; private set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Complemento { get; private set; } = string.Empty;
        public string Bairro { get; private set; } = string.Empty;
        public string Cidade { get; private set; } = string.Empty;
        public string Estado { get; private set; } = string.Empty;

        public Usuario(string nome, string cpf, int cep)
        {
            Nome = nome;
            Cpf = cpf;
            CEP = cep;
        }

        public void AtualizarEndereco(Endereco endereco)
        {
            if (endereco == null) return;
            Logradouro = endereco.Logradouro ?? string.Empty;
            Complemento = endereco.Complemento ?? string.Empty;
            Bairro = endereco.Bairro ?? string.Empty;
            Cidade = endereco.Cidade ?? string.Empty;
            Estado = endereco.Estado ?? string.Empty;
        }

        public override string ToString()
        {
            return $"{Nome} - CPF: {Cpf}\nCEP: {CEP}\n{Logradouro}, {Numero} {Complemento}\n{Bairro} - {Cidade}/{Estado}";
        }
    }
}
