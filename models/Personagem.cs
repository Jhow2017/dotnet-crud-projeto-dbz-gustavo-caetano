
using System.ComponentModel.DataAnnotations;

namespace ProjetoDBZ.Models
{
    public class Personagem
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
    }
}