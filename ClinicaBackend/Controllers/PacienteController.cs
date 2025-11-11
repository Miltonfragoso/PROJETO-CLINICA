using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaBackend.Data;
using ClinicaBackend.Models;
using System.Linq;

namespace ClinicaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacienteController : ControllerBase
    {
        private readonly ClinicaContext _context;

        public PacienteController(ClinicaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var pacientes = _context.Pacientes
                .OrderBy(p => p.NumeroAtendimento)
                .ToList();
            return Ok(pacientes);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Paciente paciente)
        {
            paciente.NumeroAtendimento = _context.Pacientes.Count() + 1;
            _context.Pacientes.Add(paciente);
            _context.SaveChanges();
            return Ok(paciente);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Paciente pacienteAtualizado)
        {
            var paciente = _context.Pacientes.FirstOrDefault(p => p.Id == id);
            if (paciente == null)
                return NotFound();

            paciente.Nome = pacienteAtualizado.Nome;
            paciente.Telefone = pacienteAtualizado.Telefone;
            paciente.Sexo = pacienteAtualizado.Sexo;
            paciente.Email = pacienteAtualizado.Email;

            _context.SaveChanges();
            return Ok(paciente);
        }

        // 🔥 Excluir paciente + triagens + atendimentos relacionados
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var paciente = _context.Pacientes
                .Include(p => p.Triagens)
                .Include(p => p.Atendimentos)
                .FirstOrDefault(p => p.Id == id);

            if (paciente == null)
                return NotFound();

            // Remove triagens associadas
            if (paciente.Triagens != null && paciente.Triagens.Any())
                _context.Triagens.RemoveRange(paciente.Triagens);

            // Remove atendimentos associados
            if (paciente.Atendimentos != null && paciente.Atendimentos.Any())
                _context.Atendimentos.RemoveRange(paciente.Atendimentos);

            // Remove o próprio paciente
            _context.Pacientes.Remove(paciente);
            _context.SaveChanges();

            return Ok(new { mensagem = "Paciente e registros relacionados removidos com sucesso!" });
        }
    }
}
