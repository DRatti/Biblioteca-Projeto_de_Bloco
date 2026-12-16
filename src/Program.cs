using System.Runtime.Intrinsics.Arm;
using src.Enums;
using src.Models;

namespace src;

public class Program
{

    public static List<Usuario> Adms = new List<Usuario>() {new Usuario("Diego", "adm123", TipoPerfil.ADMINISTRADOR)};
    public static List<Livro> LivrosCadastrados = new List<Livro>();
    public static List<Exemplar> ExemplaresCadastrados = new List<Exemplar>();
    public static List<Membro> MembrosCadastrados = new List<Membro>();

    public static void Main(string[] args)
    {
        int opcao;
        do
        {
            DesenharMenuInicial();
            opcao = ReceberOpcao();
            switch (opcao)
            {
                case 1:

                    Console.WriteLine("opcao 1");
                    bool loginValido = LoginAdm();
                    if (loginValido)
                    {
                        DesenharMenuAdministrador();
                        opcao = ReceberOpcao();
                    }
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

    public static void DesenharMenuInicial()
    {
        Console.WriteLine("============  Sistema Biblioteca  ============");
        Console.WriteLine("\n--> Selecione um opção\n");
        Console.WriteLine("1 - Bibliotecario / Administrador");
        Console.WriteLine("2 - Membro\n");
        Console.WriteLine("0 - Sair");
        Console.WriteLine("==============================================");
    }

    public static void DesenharMenuAdministrador()
    {
        Console.WriteLine("++++++++++  Sistema Biblioteca - Gerenciador ++++++++++");
        Console.WriteLine("\n--> Selecione um opção\n");
        Console.WriteLine("1 - Registrar novo Usuário");
        Console.WriteLine("2 - Registrar Livro");
        Console.WriteLine("3 - Registrar Exemplar");
        Console.WriteLine("4 - Registrar Multa");
        Console.WriteLine("5 - Registrar Empréstimo");
        Console.WriteLine("0 - Voltar");
        Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++");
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
        
        Console.Write("\nNome:");
        string? nome = Console.ReadLine();

        Usuario? user = Adms.Find(u => u.Nome == nome);
        if(user == null)
        {
            Console.WriteLine("Usuário não existe!");
            return false;
        }

        Console.Write("\nSenha:");
        string? senha = Console.ReadLine();
        if (user.CompararSenha(senha))
        {
            Console.WriteLine($"Logado com sucesso! Bem vindo {user.Nome}!");
            return true;
        }
        
        Console.WriteLine("Senha incorreta!");
        return false;
    }

    public static void RegistrarLivro()
    {
        Console.Write("\nDigite o título do Livro:");
        string? titulo = Console.ReadLine();
        if(titulo == null)
        {
            Console.WriteLine("Título vazio");
            return;
        }

        Console.Write("\nDigite o autor do Livro:");
        string? autor = Console.ReadLine();
        if(titulo == null)
        {
            Console.WriteLine("Autor vazio");
            return;
        }

        Console.Write("\nDigite o ISBN do Livro:");
        string? isbn = Console.ReadLine();


    }
}
