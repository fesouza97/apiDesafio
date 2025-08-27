namespace apiDesafio.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Matricula { get; set; }
        public string Curso { get; set; }
        public bool Ativo { get; set; }
        public int AnoIngresso { get; set; }
    }
}

