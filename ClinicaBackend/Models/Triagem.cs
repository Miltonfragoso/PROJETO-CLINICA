namespace ClinicaBackend.Models
{
    public class Triagem
    {
        public int Id { get; set; }

        // Relacionamento com paciente
        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; } // opcional para não dar erro no POST

        public string Sintomas { get; set; } = null!;
        public string PressaoArterial { get; set; } = null!;
        public double Peso { get; set; }
        public double Altura { get; set; }
        public string Especialidade { get; set; } = null!; // adiciona a especialidade
    }
}
