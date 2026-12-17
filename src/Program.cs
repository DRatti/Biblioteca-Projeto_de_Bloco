using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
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
                    bool loginValido = LoginAdm();
                    if (loginValido)
                    {
                        FluxoAdministrador();
                    }
                    break;
                case 2:
                    Console.WriteLine("opcao 2");
                    break;
                case 0:
                    Console.WriteLine("> Saindo do sistema...");
                    break;
                default:
                    Console.WriteLine("> Opção inválida! Digite novamente");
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
        Console.WriteLine("1 - Registrar novo Usuário (Administrador/Bibliotecário)");
        Console.WriteLine("2 - Registrar Livro");
        Console.WriteLine("3 - Registrar Exemplar");
        Console.WriteLine("4 - Registrar Multa");
        Console.WriteLine("5 - Registrar Empréstimo");
        Console.WriteLine("6 - Registrar Membro");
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
            Console.WriteLine("> Usuário não existe!");
            return false;
        }

        Console.Write("\nSenha:");
        string? senha = Console.ReadLine();
        if (user.CompararSenha(senha))
        {
            Console.WriteLine($"> Logado com sucesso! Bem vindo {user.Nome}!");
            return true;
        }
        
        Console.WriteLine("> Senha incorreta!");
        return false;
    }

    public static Livro? AcharLivro(string titulo, string autor)
    {
        Livro? livro = LivrosCadastrados.Find(l => (
            l.Autor.ToUpper().Equals(autor.ToUpper()) &&
            l.Titulo.ToUpper().Equals(titulo.ToUpper())
        ));
        if(livro != null)
            return livro;
        
        return null;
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
        if(autor == null)
        {
            Console.WriteLine("Autor vazio");
            return;
        }

        Console.Write("\nDigite o ISBN do Livro:");
        string? isbn = Console.ReadLine();
        if(isbn == null)
        {
            Console.WriteLine("Isbn vazio");
            return;
        }
        
        bool isbnValido = Livro.ValidarIsbn(isbn);
        if (isbnValido)
        {
            Console.WriteLine("> Livro registrado com sucesso!");
            LivrosCadastrados.Add(new Livro(titulo, autor, isbn));
        }
        else
        {
           Console.WriteLine("> Livro não registrado, ISBN inválido!");
        }
            

    }

    public static void RegistrarUsuario()
    {
        Console.Write("\nNome do Usuário:");
        string? nome = Console.ReadLine();
        if(nome == null || nome.Length < 3)
        {
            Console.WriteLine("> Nome inválido!");
            return;
        }
            

        Console.Write("\nSenha:");
        string? senha = Console.ReadLine();
        Console.Write("\nConfirmar senha:");
        string? senhaConfirmacao = Console.ReadLine();
        if(string.IsNullOrEmpty(senha) || string.IsNullOrEmpty(senha))
        {
            Console.WriteLine("> Senha inválida!");
            return;
        }
        if(senha != senhaConfirmacao)
        {
            Console.WriteLine("Senhas divergentes!");
            return;
        }
        
        Console.Write("\nTipo ( 1 - Bibliotecário | 2 - Administrador ) :");
        bool conversao = int.TryParse(Console.ReadLine(), out int tipo);
        if (conversao)
        {
            TipoPerfil perfil = tipo == 1 ? TipoPerfil.BIBLIOTECARIO : TipoPerfil.ADMINISTRADOR;
            Usuario user = new Usuario(nome, senha, perfil);
            Console.WriteLine("> Usuário cadastrado!");
            Adms.Add(user);
        }
        else
        {
            Console.WriteLine("> Tipo inválido!");
        }
    }

    public static void RegistrarExemplar()
    {
        if(LivrosCadastrados.Count <= 0)
        {
            Console.WriteLine("> Não há livros cadastrados!");
            return;
        }

        Console.Write("\nTitulo do livro: ");
        string? titulo = Console.ReadLine();
        Console.Write("\nAutor do livro: ");
        string? autor = Console.ReadLine();

        if(titulo == null || autor == null)
        {
            Console.WriteLine("> Livro não encontrado.");
            return;
        }
        
        Livro? livro = AcharLivro(titulo, autor);
        if(livro == null)
        {
            Console.WriteLine("> Livro não encontrado.");
            return;
        }

        Console.Write("\nCodigo do exemplar: ");
        string? codigo = Console.ReadLine();
        if (string.IsNullOrEmpty(codigo))
        {
            Console.WriteLine("Codigo vazio.");
            return;
        }

        Console.Write("\nConservação (1 - Novo | 2 - Danificado | 3 - Indisponível) : ");
        bool conversao = int.TryParse(Console.ReadLine(), out int conservacao);
        if (conversao)
        {
            switch (conservacao)
            {
                case 1:
                    Console.WriteLine("> Exemplar cadastrado!");
                    ExemplaresCadastrados.Add(new Exemplar(codigo, EstadoConservacao.NOVO, true, livro));
                    break;
                case 2:
                    Console.WriteLine("> Exemplar cadastrado!");
                    ExemplaresCadastrados.Add(new Exemplar(codigo, EstadoConservacao.DANIFICADO, true, livro));
                    break;
                case 3:
                    Console.WriteLine("> Exemplar cadastrado!");
                    ExemplaresCadastrados.Add(new Exemplar(codigo, EstadoConservacao.INDISPONIVEL, false, livro));
                    break;
                default:
                    Console.WriteLine("> Exemplar não foi cadastrado, estado de conservação inválido!");
                    break;
            }
        }
    }

    private static void RegistrarMembro()
    {
        Console.Write("\nNome: ");
        string? nome = Console.ReadLine();
        if(string.IsNullOrEmpty(nome))
        {
            Console.WriteLine("Nome vazio!");
            return;
        }
            
        Console.Write("\nMatrícula: ");
        string? matricula = Console.ReadLine();
        if(string.IsNullOrEmpty(matricula))
        {
            Console.WriteLine("Matrícula inválida!");
            return;
        }else if (!Membro.MatriculaValida(matricula))
        {
            Console.WriteLine("Matrícula inválida!");
            return;
        }

        Console.Write("\nTipo (1 - Aluno | 2 - Professor | 3 - Funcionário) : ");
        bool conversao = int.TryParse(Console.ReadLine(), out int tipo);
        if (conversao)
        {
            switch (tipo)
            {
                case 1:
                    Console.WriteLine("> Membro cadastrado!");
                    MembrosCadastrados.Add(new Membro(nome, matricula, TipoMembro.ALUNO));
                    break;
                case 2:
                    Console.WriteLine("> Membro cadastrado!");
                    MembrosCadastrados.Add(new Membro(nome, matricula, TipoMembro.PROFESSOR));
                    break;
                case 3:
                    Console.WriteLine("> Membro cadastrado!");
                    MembrosCadastrados.Add(new Membro(nome, matricula, TipoMembro.FUNCIONARIO));
                    break;
                default:
                    Console.WriteLine("> Membro não foi cadastrado, tipo inválido!");
                    break;
            }
        }

    }
    
    public static void FluxoAdministrador()
    {
        int opcao;
        do
        {
            DesenharMenuAdministrador();
            opcao = ReceberOpcao();
            switch (opcao)
            {
                case 1:
                    RegistrarUsuario();
                    break;
                case 2:
                    RegistrarLivro();
                    break;
                case 3:
                    RegistrarExemplar();
                    break;
                case 4:
                    break;
                case 5:
                    break;
                case 6:
                    RegistrarMembro();
                    break;
                case 0:
                    break;
                default:
                    break;
            }
        }while(opcao != 0);
    }

    

    public static void FluxoMembro()
    {
        
    }

}
