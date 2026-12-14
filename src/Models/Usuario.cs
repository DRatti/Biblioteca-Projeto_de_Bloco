using src.Enums;

namespace src.Models;

public class Usuario
{
    public string Nome {get; private set;}
    private string Senha;
    public TipoPerfil Perfil {get; private set;}

    public Usuario(string nome, string senha, TipoPerfil perfil)
    {
        this.Nome = nome;
        this.Senha = senha;
        this.Perfil = perfil;
    }

}