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
    public class DeleteModel : PageModel
    {
        private readonly SistemaGastos.Data.Contexto _context;

        public DeleteModel(SistemaGastos.Data.Contexto context)
        {
            _context = context;
        }

        [BindProperty]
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gasto = await _context.Gastos.FindAsync(id);
            if (gasto != null)
            {
                Gasto = gasto;
                _context.Gastos.Remove(Gasto);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
