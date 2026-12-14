namespace src.Models;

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

    

}