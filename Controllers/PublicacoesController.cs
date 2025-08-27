using Microsoft.AspNetCore.Mvc;
using apiDesafio.Models;

namespace apiDesafio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublicacoesController : ControllerBase
    {
        private static List<Publicacao> _publicacoes = new()
        {
            new Publicacao { Id = 1, Titulo = "IA no Século XXI", Tipo = "Artigo", Ano = 2023, AutorPrincipal = "Felipe Souza" },
            new Publicacao { Id = 2, Titulo = "Banco de Dados Distribuídos", Tipo = "Livro", Ano = 2020, AutorPrincipal = "Maria Silva" },
            new Publicacao { Id = 3, Titulo = "Sistemas Operacionais", Tipo = "Tese", Ano = 2019, AutorPrincipal = "Carlos Lima" }
        };

        [HttpGet]
        public IEnumerable<Publicacao> GetTodos() => _publicacoes;

        [HttpGet("{id}")]
        public ActionResult<Publicacao> GetPorId(int id)
        {
            var pub = _publicacoes.FirstOrDefault(p => p.Id == id);
            if (pub == null) return NotFound();
            return pub;
        }

        [HttpPost]
        public ActionResult<Publicacao> Adicionar(Publicacao nova)
        {
            int novoId = _publicacoes.Any() ? _publicacoes.Max(p => p.Id) + 1 : 1;
            nova.Id = novoId;
            _publicacoes.Add(nova);
            return nova;
        }

        [HttpPut("{id}")]
        public ActionResult<Publicacao> Atualizar(int id, Publicacao atualizada)
        {
            var existente = _publicacoes.FirstOrDefault(p => p.Id == id);
            if (existente == null) return NotFound();
            existente.Titulo = atualizada.Titulo;
            existente.Tipo = atualizada.Tipo;
            existente.Ano = atualizada.Ano;
            existente.AutorPrincipal = atualizada.AutorPrincipal;
            return existente;
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Deletar(int id)
        {
            var existente = _publicacoes.FirstOrDefault(p => p.Id == id);
            if (existente == null) return NotFound();
            _publicacoes.Remove(existente);
            return true;
        }

        [HttpGet("buscar-titulo")]
        public IEnumerable<Publicacao> BuscarPorTitulo(string q) =>
            _publicacoes.Where(p => p.Titulo.Contains(q, StringComparison.OrdinalIgnoreCase));

        [HttpGet("buscar-autor")]
        public IEnumerable<Publicacao> BuscarPorAutor(string q) =>
            _publicacoes.Where(p => p.AutorPrincipal.Contains(q, StringComparison.OrdinalIgnoreCase));
    }
}

