using Microsoft.AspNetCore.Mvc;
using apiDesafio.Models;

namespace apiDesafio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilmesController : ControllerBase
    {
        private static List<Filme> _filmes = new()
        {
            new Filme { Id = 1, Titulo = "Inception", Diretor = "Christopher Nolan", Ano = 2010, Nota = 9.0, Genero = "Sci-Fi" },
            new Filme { Id = 2, Titulo = "Matrix", Diretor = "Lana Wachowski", Ano = 1999, Nota = 9.5, Genero = "Ação" },
            new Filme { Id = 3, Titulo = "Titanic", Diretor = "James Cameron", Ano = 1997, Nota = 8.7, Genero = "Romance" }
        };

        [HttpGet]
        public IEnumerable<Filme> GetTodos() => _filmes;

        [HttpGet("{id}")]
        public ActionResult<Filme> GetPorId(int id)
        {
            var filme = _filmes.FirstOrDefault(f => f.Id == id);
            if (filme == null) return NotFound();
            return filme;
        }

        [HttpPost]
        public ActionResult<Filme> Adicionar(Filme novo)
        {
            int novoId = _filmes.Any() ? _filmes.Max(f => f.Id) + 1 : 1;
            novo.Id = novoId;
            _filmes.Add(novo);
            return novo;
        }

        [HttpPut("{id}")]
        public ActionResult<Filme> Atualizar(int id, Filme atualizado)
        {
            var existente = _filmes.FirstOrDefault(f => f.Id == id);
            if (existente == null) return NotFound();
            existente.Titulo = atualizado.Titulo;
            existente.Diretor = atualizado.Diretor;
            existente.Ano = atualizado.Ano;
            existente.Nota = atualizado.Nota;
            existente.Genero = atualizado.Genero;
            return existente;
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Deletar(int id)
        {
            var existente = _filmes.FirstOrDefault(f => f.Id == id);
            if (existente == null) return NotFound();
            _filmes.Remove(existente);
            return true;
        }

        [HttpGet("buscar-titulo")]
        public IEnumerable<Filme> BuscarPorTitulo(string q) =>
            _filmes.Where(f => f.Titulo.Contains(q, StringComparison.OrdinalIgnoreCase));

        [HttpGet("buscar-diretor")]
        public IEnumerable<Filme> BuscarPorDiretor(string q) =>
            _filmes.Where(f => f.Diretor.Contains(q, StringComparison.OrdinalIgnoreCase));
    }
}

