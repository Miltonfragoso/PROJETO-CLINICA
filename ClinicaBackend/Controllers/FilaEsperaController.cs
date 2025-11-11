using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaBackend.Data;
using System.Linq;
using ClinicaBackend.Models;

namespace ClinicaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilaEsperaController : ControllerBase
    {
        private readonly ClinicaContext _context;

        public FilaEsperaController(ClinicaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var fila = _context.Atendimentos
                .Include(a => a.Paciente)
                .ThenInclude(p => p.Triagens)
                //.Where(a => a.Status == "Aguardando")
                .OrderBy(a => a.NumeroSequencial)
                .Select(a => new
                {
                    AtendimentoId = a.Id,
                    NumeroSequencial = a.NumeroSequencial,
                    PacienteId = a.PacienteId,
                    NomePaciente = a.Paciente.Nome,
                    Telefone = a.Paciente.Telefone,
                    DataHoraChegada = a.DataHoraChegada,
                    Status = a.Status,
                    Triagem = a.Paciente.Triagens
                        .OrderByDescending(t => t.Id)
                        .Select(t => new
                        {
                            t.Sintomas,
                            t.PressaoArterial,
                            t.Peso,
                            t.Altura,
                            t.Especialidade
                        })
                        .FirstOrDefault()
                })
                .ToList();

            return Ok(fila);
        }

        [HttpPut("{id}/status")]
        public IActionResult AtualizarStatus(int id, [FromBody] string novoStatus)
        {
            var atendimento = _context.Atendimentos.FirstOrDefault(a => a.Id == id);
            if (atendimento == null)
                return NotFound();

            atendimento.Status = novoStatus;
            _context.SaveChanges();

            return Ok(atendimento);
        }

        [HttpPut("{id}")]
        public IActionResult Editar(int id, [FromBody] AtendimentoEditarDto dados)
        {
            var atendimento = _context.Atendimentos
                .Include(a => a.Paciente)
                .FirstOrDefault(a => a.Id == id);

            if (atendimento == null)
                return NotFound();

            if (!string.IsNullOrEmpty(dados.NomePaciente))
                atendimento.Paciente.Nome = dados.NomePaciente;

            if (!string.IsNullOrEmpty(dados.Telefone))
                atendimento.Paciente.Telefone = dados.Telefone;

            if (!string.IsNullOrEmpty(dados.Status))
                atendimento.Status = dados.Status;

            _context.SaveChanges();

            return Ok(new
            {
                mensagem = "Atendimento atualizado com sucesso!",
                atendimento.Id,
                atendimento.Status
            });
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var atendimento = _context.Atendimentos
                .Include(a => a.Paciente)
                .FirstOrDefault(a => a.Id == id);

            if (atendimento == null)
                return NotFound();

            _context.Atendimentos.Remove(atendimento);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
