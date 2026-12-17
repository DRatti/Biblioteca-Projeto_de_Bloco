namespace src.Models;

using System.Reflection;
using src.Enums;

public class Membro
{
    public string Nome {get; private set;}
    public string Matricula {get; private set;}
    public TipoMembro Tipo {get; private set;}

    public Membro(string nome, string matricula, TipoMembro tipo)
    {
        this.Nome = nome;
        this.Matricula = matricula;
        this.Tipo = tipo;
    }

    public static bool MatriculaValida(string matricula)
    {
        // formato xxxxxx-xx
        string[] matriculaCortada = matricula.Trim().Split("-");
        if(matriculaCortada.Length != 2)
            return false;
        
        bool apenasDigitos = matricula.Replace("-", "").All(char.IsDigit);
        bool tamanhosValidos = matriculaCortada[0].Length == 6 && matriculaCortada[1].Length == 2;
        if(apenasDigitos && tamanhosValidos)
            return true;
        
        return false;
    }

}