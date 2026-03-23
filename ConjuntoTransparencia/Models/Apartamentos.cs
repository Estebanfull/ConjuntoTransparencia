using System.ComponentModel.DataAnnotations;

namespace ConjuntoTransparencia.Models
{
    public class Apartamentos
    {
        public int Id { get; set; }

        [Required]
        public int Torre { get; set; }

        [Required]
        public int Numero { get; set; }
    }
}