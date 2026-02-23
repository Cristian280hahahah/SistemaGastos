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
    public class DetailsModel : PageModel
    {
        private readonly SistemaGastos.Data.Contexto _context;

        public DetailsModel(SistemaGastos.Data.Contexto context)
        {
            _context = context;
        }

        public Gasto Gasto { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gasto = await _context.Gastos.FirstOrDefaultAsync(m => m.Id == id);

            if (gasto is not null)
            {
                Gasto = gasto;

                return Page();
            }

            return NotFound();
        }
    }
}
