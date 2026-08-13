using ArdenaCadastroUser.User;
using ArdenaCadastroUser.Services;

namespace ArdenaCadastroUser;

class Program
{
    static async Task Main(string[] args)
    {
        Usuario user = new Usuario("Pedro", "11122233345", 89050173);
        var usuario = new ViaCepClient();
        var endereco = await usuario.GetEnderecoAsync(user.CEP);

        if (endereco != null)
        {
            user.AtualizarEndereco(endereco);
            Console.WriteLine("Endereço obtido via ViaCep:");
        }
        else
        {
            Console.WriteLine("Não foi possível obter o endereço para o CEP informado.");
        }

        Console.WriteLine(user);
    }
}

