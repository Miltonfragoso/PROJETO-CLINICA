using Microsoft.AspNetCore.Mvc;
using ClinicaBackend.Data;
using ClinicaBackend.Models;
namespace ClinicaBackend.Controllers 
{ 
    [ApiController]
    [Route("api/[controller]")] 
    public class TriagemController : ControllerBase 
    { 
        private readonly ClinicaContext _context;
        public TriagemController(ClinicaContext context)
        { 
            _context = context;
        } 
        [HttpGet] 
        public IActionResult Get() => Ok(_context.Triagens);

        [HttpPost]
        public IActionResult Post(Triagem triagem)
        {
            // Salva triagem
            _context.Triagens.Add(triagem);
            _context.SaveChanges();

            // Gera número sequencial: último ID + 1
            int numeroSequencial = (_context.Atendimentos.Max(a => (int?)a.NumeroSequencial) ?? 0) + 1;

            // Criar o atendimento automaticamente
            var atendimento = new Atendimento
            {
                PacienteId = triagem.PacienteId,
                NumeroSequencial = numeroSequencial,
                DataHoraChegada = DateTime.Now,
                Status = "Aguardando"
            };

            _context.Atendimentos.Add(atendimento);
            _context.SaveChanges();

            return Ok(new
            {
                Triagem = triagem,
                Atendimento = atendimento
            });
        }

    }
}