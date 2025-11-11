namespace ClinicaBackend.Models
{
    public class Atendimento
    {
        public int Id { get; set; }

        public int NumeroSequencial { get; set; }

        // Relacionamento com Paciente
        public int PacienteId { get; set; }
        public Paciente Paciente { get; set; } = null!;

        public DateTime DataHoraChegada { get; set; }

        public string Status { get; set; } = "Aguardando";
    }

    public class AtendimentoEditarDto
    {
        public string NomePaciente { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

}
