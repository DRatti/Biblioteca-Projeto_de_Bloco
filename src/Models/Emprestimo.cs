namespace src.Models;

public class Emprestimo
{
    public Exemplar Exemplar {get; private set;}
    public Membro Membro {get; private set;}
    public DateTime DataRetirada {get; init;}
    public DateTime PrazoDevolucao {get; private set;}
    public DateTime DataEfetivaDevolucao {get; private set;}

    public Emprestimo(Exemplar exemplar, Membro membro, DateTime DataRetirada)
    {
        this.Exemplar = exemplar;
        this.Membro = membro;
        this.DataRetirada = DataRetirada;
    }

    public Emprestimo(Exemplar exemplar, Membro membro)
    {
        this.Exemplar = exemplar;
        this.Membro = membro;
        this.DataRetirada = DateTime.Now;
    }

    public int CalcularAtrasoEmDias()
    {
        return (DateTime.Now - this.DataRetirada).Days;
    }

    public int CalcularAtrasoEmDias(DateTime dataComparacao)
    {
        return (dataComparacao - this.DataRetirada).Days;
    }

    public void RegistrarDevolucao()
    {
        this.DataEfetivaDevolucao = DateTime.Now;
        Console.WriteLine("Devolução registrada.");
    }

}