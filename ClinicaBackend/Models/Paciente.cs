namespace ClinicaBackend.Models 
{
    public class Paciente
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Sexo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int NumeroAtendimento { get; set; }

        public ICollection<Triagem> Triagens { get; set; } = new List<Triagem>();
        public ICollection<Atendimento> Atendimentos { get; set; } = new List<Atendimento>();
    }
}