namespace src.CustomExceptions;

public class LivroNaoEncontradoException : Exception
{
    public LivroNaoEncontradoException() : base("Livro inexistente na base de dados.")
    {
        
    }
}