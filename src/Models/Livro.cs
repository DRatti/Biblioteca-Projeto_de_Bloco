namespace src.Models;

public class Livro
{
    public string Titulo {get; private set;}
    public string Autor {get; private set;}
    public string Isbn {get; private set;}

    public Livro(string Titulo, string Autor, string Isbn)
    {
        this.Titulo = Titulo;
        this.Autor = Autor;
        this.Isbn = Isbn;
    }

    
}