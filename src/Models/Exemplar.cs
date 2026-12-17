using src.Enums;

namespace src.Models;

public class Exemplar
{
    public Livro Livro {get; private set;}
    public string CodigoPatrimonio{get; private set;}
    public EstadoConservacao Conservacao{get; private set;}
    public bool Disponivel{get; private set;}

    public Exemplar(string CodigoPatrimonio, EstadoConservacao Conservacao, bool Disponivel, Livro livro)
    {
        this.CodigoPatrimonio = CodigoPatrimonio;
        this.Conservacao = Conservacao;
        this.Disponivel = Disponivel;
        this.Livro = livro;
    }

    public void AtualizarConservacao(EstadoConservacao conservacao)
    {
        this.Conservacao = conservacao;
        Console.WriteLine("> Estado de conservação atualizado.");
    }

    public void AtualizarDisponibilidade(bool disponivel)
    {
        this.Disponivel = disponivel;
        Console.WriteLine("> Estado de disponibilidade atualizado.");
    }
}