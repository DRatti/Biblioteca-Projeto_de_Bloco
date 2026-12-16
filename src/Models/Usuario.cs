using src.Enums;

namespace src.Models;

public class Usuario
{
    public string Nome {get; private set;}
    private string Senha {get; set;}
    public TipoPerfil Perfil {get; private set;}

    public Usuario(string nome, string senha, TipoPerfil perfil)
    {
        this.Nome = nome;
        this.Senha = senha;
        this.Perfil = perfil;
    }

    public override bool Equals(Object? obj)
    {
        if(obj is Usuario u)
            return this.Nome == u.Nome;
        
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this.Nome);
    }

    public bool CompararSenha(string? senha)
    {
        return this.Senha == senha;
    }
}