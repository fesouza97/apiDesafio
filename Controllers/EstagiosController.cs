using Microsoft.AspNetCore.Mvc;
using apiDesafio.Models;

namespace apiDesafio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstagiosController : ControllerBase
    {
        private static List<Estagio> _estagios = new()
        {
            new Estagio { Id = 1, Empresa = "Tech Solutions", Aluno = "Felipe Souza", CargaHoraria = 120, Remunerado = true },
            new Estagio { Id = 2, Empresa = "Banco XPTO", Aluno = "Maria Silva", CargaHoraria = 100, Remunerado = false },
            new Estagio { Id = 3, Empresa = "Hospital Vida", Aluno = "Carlos Lima", CargaHoraria = 140, Remunerado = true }
        };

        [HttpGet]
        public IEnumerable<Estagio> GetTodos() => _estagios;

        [HttpGet("{id}")]
        public ActionResult<Estagio> GetPorId(int id)
        {
            var estagio = _estagios.FirstOrDefault(e => e.Id == id);
            if (estagio == null) return NotFound();
            return estagio;
        }

        [HttpPost]
        public ActionResult<Estagio> Adicionar(Estagio novo)
        {
            int novoId = _estagios.Any() ? _estagios.Max(e => e.Id) + 1 : 1;
            novo.Id = novoId;
            _estagios.Add(novo);
            return novo;
        }

        [HttpPut("{id}")]
        public ActionResult<Estagio> Atualizar(int id, Estagio atualizado)
        {
            var existente = _estagios.FirstOrDefault(e => e.Id == id);
            if (existente == null) return NotFound();
            existente.Empresa = atualizado.Empresa;
            existente.Aluno = atualizado.Aluno;
            existente.CargaHoraria = atualizado.CargaHoraria;
            existente.Remunerado = atualizado.Remunerado;
            return existente;
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Deletar(int id)
        {
            var existente = _estagios.FirstOrDefault(e => e.Id == id);
            if (existente == null) return NotFound();
            _estagios.Remove(existente);
            return true;
        }

        [HttpGet("buscar-empresa")]
        public IEnumerable<Estagio> BuscarPorEmpresa(string q) =>
            _estagios.Where(e => e.Empresa.Contains(q, StringComparison.OrdinalIgnoreCase));

        [HttpGet("buscar-aluno")]
        public IEnumerable<Estagio> BuscarPorAluno(string q) =>
            _estagios.Where(e => e.Aluno.Contains(q, StringComparison.OrdinalIgnoreCase));
    }
}

