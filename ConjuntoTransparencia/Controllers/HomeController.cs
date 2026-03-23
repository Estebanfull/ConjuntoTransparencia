using ConjuntoTransparencia.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConjuntoTransparencia.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // 🔹 Totales
            var totalIngresos = _context.Pagos.Sum(p => (decimal?)p.Valor) ?? 0;
            var totalGastos = _context.Gastos.Sum(g => (decimal?)g.Valor) ?? 0;

            var balance = totalIngresos - totalGastos;

            // 🔹 Estado de pagos por apartamento
            var estadoPagos = _context.Apartamentos
                .Select(a => new
                {
                    a.Torre,
                    a.Numero,
                    Pagado = _context.Pagos.Any(p => p.ApartamentoId == a.Id)
                })
                .ToList();

            // 🔹 Enviar a la vista
            ViewBag.TotalIngresos = totalIngresos;
            ViewBag.TotalGastos = totalGastos;
            ViewBag.Balance = balance;
            ViewBag.EstadoPagos = estadoPagos;

            return View();
        }
    }
}