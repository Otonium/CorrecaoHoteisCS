
namespace CorrecaoHotel
{
    public class Quarto
    {
        public int Numero { get; set; }
        public string Tipo { get; set; }
        public double PrecoDiaria { get; set; }
        public bool Disponivel { get; set; }

        public Quarto (int NumeroConstrutor, string TipoConstrutor, double PrecoDiariaConstrutor)
        {
            Numero = NumeroConstrutor;
            Tipo = TipoConstrutor;
            PrecoDiaria = PrecoDiariaConstrutor;

            Disponivel = true;
        }

        public void ExibirDetalhes(){
            Console.WriteLine($"Informações do quarto: Numero - {Numero}, Tipo - {Tipo}, esta disponivel? {Disponivel}");
        }

        public void Ocupar(){
            if (Disponivel) {
                Disponivel = false;
                Console.WriteLine("Quarto acaba de ser ocupado.");
            } else {
                Console.WriteLine("Quarto ja ocupado");
            }
        }
    }
}