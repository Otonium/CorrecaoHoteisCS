
namespace CorrecaoHotel
{
    public class Hospede
    {
        public string Nome { get; set; }//get set para padronizar, ex: caso noome nao podeser nulo
        public string Cpf { get; set; }

        public string Telefone { get; set; }

        //Metodo construtor
        public Hospede(string NomeConstrutor, string CpfConstrutor, string TelefoneConstrutor) { //Atributos vazios para preencher atributos
            Nome = NomeConstrutor;
            Cpf = CpfConstrutor;
            Telefone = TelefoneConstrutor;
        }

        public void ExibirInformacoes()
        {
            Console.WriteLine($"Dados do hóspede: Nome - {Nome}, CPF - {Cpf}, - Telefone - {Telefone}");
        }
    }
}