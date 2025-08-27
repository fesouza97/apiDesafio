using Microsoft.AspNetCore.Mvc;
using apiDesafio.Models;

namespace apiDesafio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LivrosController : ControllerBase
    {
        private static List<Livro> _livros = new()
        {
            new Livro { Id = 1, Titulo = "ASP.NET Core", Autor = "José Silva", Ano = 2022, Disponivel = true },
            new Livro { Id = 2, Titulo = "C# Avançado", Autor = "Maria Souza", Ano = 2021, Disponivel = true },
            new Livro { Id = 3, Titulo = "Banco de Dados", Autor = "Carlos Lima", Ano = 2019, Disponivel = false }
        };

        [HttpGet]
        public IEnumerable<Livro> GetTodos() => _livros;

        [HttpGet("{id}")]
        public ActionResult<Livro> GetPorId(int id)
        {
            var livro = _livros.FirstOrDefault(l => l.Id == id);
            if (livro == null) return NotFound();
            return livro;
        }

        [HttpPost]
        public ActionResult<Livro> Adicionar(Livro novo)
        {
            int novoId = _livros.Any() ? _livros.Max(l => l.Id) + 1 : 1;
            novo.Id = novoId;
            _livros.Add(novo);
            return novo;
        }

        [HttpPut("{id}")]
        public ActionResult<Livro> Atualizar(int id, Livro atualizado)
        {
            var existente = _livros.FirstOrDefault(l => l.Id == id);
            if (existente == null) return NotFound();
            existente.Titulo = atualizado.Titulo;
            existente.Autor = atualizado.Autor;
            existente.Ano = atualizado.Ano;
            existente.Disponivel = atualizado.Disponivel;
            return existente;
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Deletar(int id)
        {
            var existente = _livros.FirstOrDefault(l => l.Id == id);
            if (existente == null) return NotFound();
            _livros.Remove(existente);
            return true;
        }

        [HttpGet("buscar-titulo")]
        public IEnumerable<Livro> BuscarPorTitulo(string q) =>
            _livros.Where(l => l.Titulo.Contains(q, StringComparison.OrdinalIgnoreCase));

        [HttpGet("buscar-autor")]
        public IEnumerable<Livro> BuscarPorAutor(string q) =>
            _livros.Where(l => l.Autor.Contains(q, StringComparison.OrdinalIgnoreCase));
    }
}

