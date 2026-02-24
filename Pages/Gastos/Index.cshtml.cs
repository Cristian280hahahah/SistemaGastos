using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaGastos.Data;
using SistemaGastos.Modelos;

namespace SistemaGastos.Pages.Gastos
{
    public class IndexModel : PageModel
    {
        private readonly SistemaGastos.Data.Contexto _context;

        public IndexModel(SistemaGastos.Data.Contexto context)
        {
            _context = context;
        }

        public IList<Gasto> Gasto { get; set; } = default!;

        // Propiedad para guardar el total
        public decimal TotalGastos { get; set; }

        public async Task OnGetAsync()
        {
            // Trae los gastos ordenados por fecha (del más nuevo al más viejo)
            Gasto = await _context.Gastos
                                  .OrderByDescending(g => g.Fecha)
                                  .ToListAsync();

            // Calcula la suma total de los montos
            TotalGastos = Gasto.Sum(g => g.Monto);
        }
    }
}