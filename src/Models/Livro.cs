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

    public static bool ValidarIsbn(string isbn)
    {
        string[] isbnSeparado = isbn.Trim().Split("-");

        if(isbnSeparado.Length != 5)
            return false;
        
        bool apenasDigitos = isbn.Replace("-", "").All(char.IsDigit);
        bool tamanhoCorreto = isbnSeparado[0].Length == 3 && isbnSeparado[1].Length == 2 && isbnSeparado[2].Length == 5 && 
            isbnSeparado[3].Length == 2 && isbnSeparado[4].Length == 1;
        
        if(apenasDigitos && tamanhoCorreto)
            return true;
        
        return false;
    }

    public string InformacoesLivro()
    {
        string topo = $"\n=== {this.Titulo} ===\n";
        string inferior = "\n=====                       =====\n";
        return topo + $"Autor: {this.Autor}\nISBN: {this.Isbn}" + inferior;
    }

}