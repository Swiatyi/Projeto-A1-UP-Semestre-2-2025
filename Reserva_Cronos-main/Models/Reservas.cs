namespace CronosReserva.Models // Namespace que organiza e agrupa as classes do projeto, neste caso os modelos (Models)
{
    public class Reserva // Classe reserva, representando a entidade principal, com atributos que descrevem uma reserva
    {
        public int Id { get; set; }
        public string Nome {get; set; }        
        public string Telefone {get; set;}
        public DateOnly DataInicio { get; set; } // DateOnly para representar uma data (sem horário)
        public int DiasAlugados { get; set; }
        public Tamanho Tamanho { get; set; } // Para aceitar apenas as opções do enum Tamanho (Pequeno, Medio, Grande)
        public string NomeLocal { get; set; }
        public float ValorTotal { get; set; }
        public string Descricao { get; set; }
        public string Observacoes{get ;set; } = "";
    }

    public enum Tamanho // Enum para ser usado como tipo da variável tamanho
    {
        Pequeno,
        Medio,
        Grande
    }
}