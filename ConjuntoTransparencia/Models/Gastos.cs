using System.ComponentModel.DataAnnotations;

namespace ConjuntoTransparencia.Models
{
    public class Gastos
    {
        public int Id { get; set; }

        [Required]
        public string? TipoGasto { get; set; }

        public string? Descripcion { get; set; }

        [Required]
        public DateTime? FechaGasto { get; set; }

        [Required]
        public decimal? Valor { get; set; }
    }
} 