
namespace CorrecaoHotel
{
    public class Reserva
    {
        public Hospede HospedeReserva { get; set; }
        public Quarto QuartoReserva { get; set; }

        public int dias { get; set; }

        public Reserva(Hospede HospedeConstrutor, Quarto QuartoConstrutor, int DiasConstrutor)
        {
            HospedeReserva = HospedeConstrutor;
            QuartoReserva = QuartoConstrutor;
            dias = DiasConstrutor;
        }

        public double CalcularTotal(){
            ValorTotal = QuartoReserva.PrecoDiaria * dias;
        }
    }
}