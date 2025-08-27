using Microsoft.AspNetCore.Mvc;
using apiDesafio.Models;

namespace apiDesafio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalasController : ControllerBase
    {
        private static List<Sala> _salas = new()
        {
            new Sala { Id = 1, Numero = "101", Bloco = "A", Capacidade = 40, Disponivel = true },
            new Sala { Id = 2, Numero = "202", Bloco = "B", Capacidade = 50, Disponivel = false },
            new Sala { Id = 3, Numero = "303", Bloco = "C", Capacidade = 60, Disponivel = true }
        };

        [HttpGet]
        public IEnumerable<Sala> GetTodos() => _salas;

        [HttpGet("{id}")]
        public ActionResult<Sala> GetPorId(int id)
        {
            var sala = _salas.FirstOrDefault(s => s.Id == id);
            if (sala == null) return NotFound();
            return sala;
        }

        [HttpPost]
        public ActionResult<Sala> Adicionar(Sala nova)
        {
            int novoId = _salas.Any() ? _salas.Max(s => s.Id) + 1 : 1;
            nova.Id = novoId;
            _salas.Add(nova);
            return nova;
        }

        [HttpPut("{id}")]
        public ActionResult<Sala> Atualizar(int id, Sala atualizada)
        {
            var existente = _salas.FirstOrDefault(s => s.Id == id);
            if (existente == null) return NotFound();
            existente.Numero = atualizada.Numero;
            existente.Bloco = atualizada.Bloco;
            existente.Capacidade = atualizada.Capacidade;
            existente.Disponivel = atualizada.Disponivel;
            return existente;
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Deletar(int id)
        {
            var existente = _salas.FirstOrDefault(s => s.Id == id);
            if (existente == null) return NotFound();
            _salas.Remove(existente);
            return true;
        }

        [HttpGet("buscar-numero")]
        public IEnumerable<Sala> BuscarPorNumero(string q) =>
            _salas.Where(s => s.Numero.Contains(q, StringComparison.OrdinalIgnoreCase));

        [HttpGet("buscar-bloco")]
        public IEnumerable<Sala> BuscarPorBloco(string q) =>
            _salas.Where(s => s.Bloco.Contains(q, StringComparison.OrdinalIgnoreCase));
    }
}

