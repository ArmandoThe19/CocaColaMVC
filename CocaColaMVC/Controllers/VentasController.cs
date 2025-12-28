using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CocaColaMVC.Models;

namespace CocaColaMVC.Controllers
{
    public class VentasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VentasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Ventas
        public async Task<IActionResult> Index()
        {
            return View(await _context.Ventas.ToListAsync());
        }

        // GET: Ventas/Create
        public IActionResult Create()
        {
            ViewData["IdCliente"] = new SelectList(_context.Clientes, "IdCliente", "NombreRazonSocial");
            ViewData["IdCanal"] = new SelectList(_context.Canales, "IdCanal", "Nombre");
            return View();
        }

        // POST: Ventas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdCliente,IdCanal,TotalVenta")] Venta venta)
        {
            if (ModelState.IsValid)
            {
                venta.FechaVenta = DateTime.Now;
                _context.Add(venta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["IdCliente"] = new SelectList(_context.Clientes, "IdCliente", "NombreRazonSocial", venta.IdCliente);
            ViewData["IdCanal"] = new SelectList(_context.Canales, "IdCanal", "Nombre", venta.IdCanal);
            return View(venta);
        }
    }
}