using Microsoft.AspNetCore.Mvc;
using apiDesafio.Models;

namespace apiDesafio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlunosController : ControllerBase
    {
        private static List<Aluno> _alunos = new()
        {
            new Aluno { Id = 1, Nome = "Felipe Souza", Matricula = "2025001", Curso = "ADS", Ativo = true, AnoIngresso = 2025 },
            new Aluno { Id = 2, Nome = "Maria Silva", Matricula = "2024002", Curso = "Engenharia", Ativo = true, AnoIngresso = 2024 },
            new Aluno { Id = 3, Nome = "Carlos Pereira", Matricula = "2023003", Curso = "Direito", Ativo = false, AnoIngresso = 2023 }
        };

        [HttpGet]
        public IEnumerable<Aluno> GetTodos() => _alunos;

        [HttpGet("{id}")]
        public ActionResult<Aluno> GetPorId(int id)
        {
            var aluno = _alunos.FirstOrDefault(a => a.Id == id);
            if (aluno == null) return NotFound();
            return aluno;
        }

        [HttpPost]
        public ActionResult<Aluno> Adicionar(Aluno novo)
        {
            int novoId = _alunos.Any() ? _alunos.Max(a => a.Id) + 1 : 1;
            novo.Id = novoId;
            _alunos.Add(novo);
            return novo;
        }

        [HttpPut("{id}")]
        public ActionResult<Aluno> Atualizar(int id, Aluno atualizado)
        {
            var existente = _alunos.FirstOrDefault(a => a.Id == id);
            if (existente == null) return NotFound();
            existente.Nome = atualizado.Nome;
            existente.Matricula = atualizado.Matricula;
            existente.Curso = atualizado.Curso;
            existente.Ativo = atualizado.Ativo;
            existente.AnoIngresso = atualizado.AnoIngresso;
            return existente;
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Deletar(int id)
        {
            var existente = _alunos.FirstOrDefault(a => a.Id == id);
            if (existente == null) return NotFound();
            _alunos.Remove(existente);
            return true;
        }

        [HttpGet("buscar-nome")]
        public IEnumerable<Aluno> BuscarPorNome(string q) =>
            _alunos.Where(a => a.Nome.Contains(q, StringComparison.OrdinalIgnoreCase));

        [HttpGet("buscar-curso")]
        public IEnumerable<Aluno> BuscarPorCurso(string q) =>
            _alunos.Where(a => a.Curso.Contains(q, StringComparison.OrdinalIgnoreCase));
    }
}

