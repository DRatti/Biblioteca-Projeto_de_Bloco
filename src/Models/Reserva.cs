using src.Enums;

namespace src.Models;

public class Reserva
{

    public Livro Livro {get; private set;}
    public Membro Membro {get; private set;}
    public DateTime DataReservada {get; private set;}
    public StatusReserva Status {get; private set;}

    
    public Reserva(Livro livro, Membro membro, DateTime dataReservada, StatusReserva status)
    {
        this.Livro = livro;
        this.Membro = membro;
        this.DataReservada = dataReservada;
        this.Status = status;
    }

    public Reserva(Livro livro, Membro membro, StatusReserva status)
    {
        this.Livro = livro;
        this.Membro = membro;
        this.Status = status;
        this.DataReservada = DateTime.Now;
    }

    public void AtualizarStatusReserva(StatusReserva status)
    {
        this.Status = status;
        Console.WriteLine("> Status atualizado.");
    }
}