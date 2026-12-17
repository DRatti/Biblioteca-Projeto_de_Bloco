using src.CustomExceptions;
using src.Enums;
using src.Models;

namespace src;

public class Program
{

    public static List<Usuario> Adms = new List<Usuario>() {new Usuario("Diego", "adm123", TipoPerfil.ADMINISTRADOR)};
    public static List<Livro> LivrosCadastrados = new List<Livro>();
    public static List<Exemplar> ExemplaresCadastrados = new List<Exemplar>();
    public static List<Membro> MembrosCadastrados = new List<Membro>(){new Membro("Felipe", "123456-78", TipoMembro.FUNCIONARIO)};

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
                    bool membroValido = LoginMembro(out Membro? membro);
                    if(membroValido && membro != null)
                        FluxoMembro(membro);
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
        Console.WriteLine("\n\n============  Sistema Biblioteca  ============");
        Console.WriteLine("\n--> Selecione um opção\n");
        Console.WriteLine("1 - Bibliotecario / Administrador");
        Console.WriteLine("2 - Membro\n");
        Console.WriteLine("0 - Sair");
        Console.WriteLine("==============================================");
    }

    public static void DesenharMenuMembro()
    {
        Console.WriteLine("\n\n============  Sistema Biblioteca - Membro ============");
        Console.WriteLine("\n--> Selecione um opção\n");
        Console.WriteLine("1 - Consultar Livros");
        Console.WriteLine("2 - Informações de conta\n");
        Console.WriteLine("0 - Sair");
        Console.WriteLine("==============================================");
    }

    public static void DesenharMenuAdministrador()
    {
        Console.WriteLine("\n\n++++++++++  Sistema Biblioteca - Gerenciador ++++++++++");
        Console.WriteLine("\n--> Selecione um opção\n");
        Console.WriteLine("1 - Registrar novo Usuário (Administrador/Bibliotecário)");
        Console.WriteLine("2 - Registrar Livro");
        Console.WriteLine("3 - Registrar Exemplar");
        Console.WriteLine("4 - Consultar Livros");
        Console.WriteLine("5 - Consultar Membros");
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

    public static bool LoginMembro(out Membro? membroLogado)
    {
        Console.Write("Matrícula:");
        string? matricula = Console.ReadLine();
        matricula = string.IsNullOrEmpty(matricula) ? "" : matricula;
        if (!Membro.MatriculaValida(matricula))
        {
            Console.WriteLine("Matrícula inválida!");
            membroLogado = null;
            return false;
        }

        Membro? membro = MembrosCadastrados.Find(m => m.Matricula.Equals(matricula));
        if(membro != null)
        {
            Console.WriteLine($"Logado com sucesso! Bem-vindo {membro.Nome}");
            membroLogado = membro;
            return true;
        }

        Console.WriteLine("Membro não cadastrado.");
        membroLogado = null;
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
        
        throw new LivroNaoEncontradoException();
    }

    public static void ConsultarLivros()
    {
        foreach(Livro l in LivrosCadastrados)
        {
            Console.WriteLine(l.InformacoesLivro());
        }

        Console.Write("> ENTER para voltar");
        Console.ReadLine();
    }

    public static void ConsultarMembros()
    {
        foreach(Membro m in MembrosCadastrados)
        {
            Console.WriteLine($"--> {m.Nome} | {m.Matricula}");
        }

        Console.Write("> ENTER para voltar");
        Console.ReadLine();
    }

    public static void RegistrarLivro()
    {
        Console.Write("\nDigite o título do Livro:");
        string? titulo = Console.ReadLine();
        if(string.IsNullOrEmpty(titulo))
        {
            Console.WriteLine("Título vazio");
            return;
        }

        Console.Write("\nDigite o autor do Livro:");
        string? autor = Console.ReadLine();
        if(string.IsNullOrEmpty(autor))
        {
            Console.WriteLine("Autor vazio");
            return;
        }

        Console.Write("\nDigite o ISBN do Livro:");
        string? isbn = Console.ReadLine();
        if(string.IsNullOrEmpty(isbn))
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

        if(string.IsNullOrEmpty(titulo) || string.IsNullOrEmpty(autor))
        {
            Console.WriteLine("> Livro não encontrado.");
            return;
        }
        
        Livro? livro = AcharLivro(titulo, autor);
        if(livro == null)
        {
            throw new LivroNaoEncontradoException();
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
                    try{
                        RegistrarExemplar();
                    }
                    catch (LivroNaoEncontradoException e)
                    {
                        Console.WriteLine(e.Message);
                        Console.WriteLine("> Operação interrompida.");
                    }
                    break;
                case 4:
                    ConsultarLivros();
                    break;
                case 5:
                    ConsultarMembros();
                    break;
                case 6:
                    RegistrarMembro();
                    break;
                case 0:
                    Console.WriteLine("> Voltando ao menu principal...");
                    break;
                default:
                    Console.WriteLine("> Comando Inválido!");
                    break;
            }
        }while(opcao != 0);
    }

    public static void FluxoMembro(Membro membro)
    {
        int opcao;
        do
        {
            DesenharMenuMembro();
            opcao = ReceberOpcao();
            switch (opcao)
            {
                case 1:
                    ConsultarLivros();
                    break;
                case 2:
                    Console.WriteLine($"\nNome: {membro.Nome}\nMatrícula: {membro.Matricula}\nTipo: {membro.Tipo}");
                    Console.Write("> ENTER para voltar");
                    Console.ReadLine();
                    break;
                case 0:
                    Console.WriteLine("> Voltando ao menu principal...");
                    break;
                default:
                    Console.WriteLine("> Comando Inválido!");
                    break;
                
            }
        }while(opcao != 0);
    }

}
