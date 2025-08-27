using Microsoft.AspNetCore.Mvc;
using apiDesafio.Models;

namespace apiDesafio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipamentosController : ControllerBase
    {
        private static List<Equipamento> _equipamentos = new()
        {
            new Equipamento { Id = 1, Nome = "Projetor", Patrimonio = "EQ001", Setor = "Sala A", EmUso = true },
            new Equipamento { Id = 2, Nome = "Computador", Patrimonio = "EQ002", Setor = "Laboratório", EmUso = false },
            new Equipamento { Id = 3, Nome = "Impressora", Patrimonio = "EQ003", Setor = "Secretaria", EmUso = true }
        };

        [HttpGet]
        public IEnumerable<Equipamento> GetTodos() => _equipamentos;

        [HttpGet("{id}")]
        public ActionResult<Equipamento> GetPorId(int id)
        {
            var eq = _equipamentos.FirstOrDefault(e => e.Id == id);
            if (eq == null) return NotFound();
            return eq;
        }

        [HttpPost]
        public ActionResult<Equipamento> Adicionar(Equipamento novo)
        {
            int novoId = _equipamentos.Any() ? _equipamentos.Max(e => e.Id) + 1 : 1;
            novo.Id = novoId;
            _equipamentos.Add(novo);
            return novo;
        }

        [HttpPut("{id}")]
        public ActionResult<Equipamento> Atualizar(int id, Equipamento atualizado)
        {
            var existente = _equipamentos.FirstOrDefault(e => e.Id == id);
            if (existente == null) return NotFound();
            existente.Nome = atualizado.Nome;
            existente.Patrimonio = atualizado.Patrimonio;
            existente.Setor = atualizado.Setor;
            existente.EmUso = atualizado.EmUso;
            return existente;
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Deletar(int id)
        {
            var existente = _equipamentos.FirstOrDefault(e => e.Id == id);
            if (existente == null) return NotFound();
            _equipamentos.Remove(existente);
            return true;
        }

        [HttpGet("buscar-nome")]
        public IEnumerable<Equipamento> BuscarPorNome(string q) =>
            _equipamentos.Where(e => e.Nome.Contains(q, StringComparison.OrdinalIgnoreCase));

        [HttpGet("buscar-patrimonio")]
        public IEnumerable<Equipamento> BuscarPorPatrimonio(string q) =>
            _equipamentos.Where(e => e.Patrimonio.Contains(q, StringComparison.OrdinalIgnoreCase));
    }
}

