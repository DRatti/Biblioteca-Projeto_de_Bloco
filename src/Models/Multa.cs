using src.Enums;

namespace src.Models;

class Multa
{
    public Membro Membro {get; private set;}
    public Emprestimo Emprestimo {get; private set;}
    public double ValorDiario {get; private set;}
    public DateTime DataInicio {get; private set;}
    public SituacaoPagamento Situacao {get; private set;}

    public Multa(Membro membro, Emprestimo emprestimo, double valorDiario, DateTime dataInicio, SituacaoPagamento situacao)
    {
        this.Membro = membro;
        this.Emprestimo = emprestimo;
        this.ValorDiario = valorDiario;
        this.DataInicio = dataInicio;
        this.Situacao = situacao;
    }

    public Multa(Membro membro, Emprestimo emprestimo, double valorDiario)
    {
        this.Membro = membro;
        this.Emprestimo = emprestimo;
        this.ValorDiario = valorDiario;
        this.DataInicio = DateTime.Now;
        this.Situacao = SituacaoPagamento.PENDENTE;
    }

    public void AtualizarSituacaoPagamento(SituacaoPagamento situacao)
    {
        this.Situacao = situacao;
        Console.WriteLine("> Situação de pagamento atualizada.");
    }

    public double CalcularValorDevido()
    {
        return (DateTime.Now - this.DataInicio).Days * this.ValorDiario;
    }

}