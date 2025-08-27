using Microsoft.AspNetCore.Mvc;
using apiDesafio.Models;

namespace apiDesafio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisciplinasController : ControllerBase
    {
        private static List<Disciplina> _disciplinas = new()
        {
            new Disciplina { Id = 1, Nome = "Algoritmos", CargaHoraria = 60, Curso = "ADS", Ativa = true },
            new Disciplina { Id = 2, Nome = "Banco de Dados", CargaHoraria = 80, Curso = "ADS", Ativa = true },
            new Disciplina { Id = 3, Nome = "Direito Civil", CargaHoraria = 100, Curso = "Direito", Ativa = false }
        };

        [HttpGet]
        public IEnumerable<Disciplina> GetTodos() => _disciplinas;

        [HttpGet("{id}")]
        public ActionResult<Disciplina> GetPorId(int id)
        {
            var disciplina = _disciplinas.FirstOrDefault(d => d.Id == id);
            if (disciplina == null) return NotFound();
            return disciplina;
        }

        [HttpPost]
        public ActionResult<Disciplina> Adicionar(Disciplina nova)
        {
            int novoId = _disciplinas.Any() ? _disciplinas.Max(d => d.Id) + 1 : 1;
            nova.Id = novoId;
            _disciplinas.Add(nova);
            return nova;
        }

        [HttpPut("{id}")]
        public ActionResult<Disciplina> Atualizar(int id, Disciplina atualizada)
        {
            var existente = _disciplinas.FirstOrDefault(d => d.Id == id);
            if (existente == null) return NotFound();
            existente.Nome = atualizada.Nome;
            existente.CargaHoraria = atualizada.CargaHoraria;
            existente.Curso = atualizada.Curso;
            existente.Ativa = atualizada.Ativa;
            return existente;
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Deletar(int id)
        {
            var existente = _disciplinas.FirstOrDefault(d => d.Id == id);
            if (existente == null) return NotFound();
            _disciplinas.Remove(existente);
            return true;
        }

        [HttpGet("buscar-nome")]
        public IEnumerable<Disciplina> BuscarPorNome(string q) =>
            _disciplinas.Where(d => d.Nome.Contains(q, StringComparison.OrdinalIgnoreCase));

        [HttpGet("buscar-curso")]
        public IEnumerable<Disciplina> BuscarPorCurso(string q) =>
            _disciplinas.Where(d => d.Curso.Contains(q, StringComparison.OrdinalIgnoreCase));
    }
}

