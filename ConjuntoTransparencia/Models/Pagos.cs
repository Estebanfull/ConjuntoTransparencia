using System.ComponentModel.DataAnnotations;

namespace ConjuntoTransparencia.Models
{
    public class Pago
    {
        public int Id { get; set; }

        [Required]
        public int? ApartamentoId { get; set; }

        public Apartamentos? Apartamento { get; set; }

        [Required]
        public DateTime? FechaPago { get; set; }

        [Required]
        public decimal? Valor { get; set; }

        public string? NumeroComprobante { get; set; }
    }
}