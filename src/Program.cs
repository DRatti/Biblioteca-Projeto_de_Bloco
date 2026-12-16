using src.Enums;
using src.Models;

namespace src;

public class Program
{

    List<Usuario> adms = new List<Usuario>() {new Usuario("Leo", "adm123", TipoPerfil.ADMINISTRADOR)};

    public static void Main(string[] args)
    {
        DesenharMenu();
        int opcao;
        do
        {
            opcao = ReceberOpcao();
            switch (opcao)
            {
                case 1:
                    Console.WriteLine("opcao 1");
                    break;
                case 2:
                    Console.WriteLine("opcao 2");
                    break;
                case 0:
                    Console.WriteLine("Saindo do sistema...");
                    break;
                default:
                    Console.WriteLine("Opção inválida! Digite novamente");
                    break;
            }
        }while(opcao != 0);
    }

    public static void DesenharMenu()
    {
        Console.WriteLine("============  Sistema Biblioteca  ============");
        Console.WriteLine("\n--> Selecione um opção\n");
        Console.WriteLine("1 - Bibliotecario / Administrador");
        Console.WriteLine("2 - Membro\n");
        Console.WriteLine("0 - Sair");
        Console.WriteLine("==============================================");
    }

    public static int ReceberOpcao()
    {
        string? entrada = Console.ReadLine();
        bool conversao = int.TryParse(entrada, out int entradaNumerica);
        if (conversao && entradaNumerica >= 0)
        {
            return entradaNumerica;
        }
        
        return -1;
    }

    public static bool LoginAdm()
    {
        // nao implementado
        Console.Write("\nNome:");
        string? nome = Console.ReadLine();
        Console.Write("\nSenha:");
        string? senha = Console.ReadLine();
        return false;
    }

}
