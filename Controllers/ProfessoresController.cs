using Microsoft.AspNetCore.Mvc;
using apiDesafio.Models;

namespace apiDesafio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfessoresController : ControllerBase
    {
        private static List<Professor> _professores = new()
        {
            new Professor { Id = 1, Nome = "Ana Costa", Email = "ana@uni.com", Titulacao = "Mestre", Ativo = true },
            new Professor { Id = 2, Nome = "João Silva", Email = "joao@uni.com", Titulacao = "Doutor", Ativo = true },
            new Professor { Id = 3, Nome = "Marcos Lima", Email = "marcos@uni.com", Titulacao = "Especialista", Ativo = false }
        };

        [HttpGet]
        public IEnumerable<Professor> GetTodos() => _professores;

        [HttpGet("{id}")]
        public ActionResult<Professor> GetPorId(int id)
        {
            var professor = _professores.FirstOrDefault(p => p.Id == id);
            if (professor == null) return NotFound();
            return professor;
        }

        [HttpPost]
        public ActionResult<Professor> Adicionar(Professor novo)
        {
            int novoId = _professores.Any() ? _professores.Max(p => p.Id) + 1 : 1;
            novo.Id = novoId;
            _professores.Add(novo);
            return novo;
        }

        [HttpPut("{id}")]
        public ActionResult<Professor> Atualizar(int id, Professor atualizado)
        {
            var existente = _professores.FirstOrDefault(p => p.Id == id);
            if (existente == null) return NotFound();
            existente.Nome = atualizado.Nome;
            existente.Email = atualizado.Email;
            existente.Titulacao = atualizado.Titulacao;
            existente.Ativo = atualizado.Ativo;
            return existente;
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Deletar(int id)
        {
            var existente = _professores.FirstOrDefault(p => p.Id == id);
            if (existente == null) return NotFound();
            _professores.Remove(existente);
            return true;
        }

        [HttpGet("buscar-nome")]
        public IEnumerable<Professor> BuscarPorNome(string q) =>
            _professores.Where(p => p.Nome.Contains(q, StringComparison.OrdinalIgnoreCase));

        [HttpGet("buscar-titulacao")]
        public IEnumerable<Professor> BuscarPorTitulacao(string q) =>
            _professores.Where(p => p.Titulacao.Contains(q, StringComparison.OrdinalIgnoreCase));
    }
}

