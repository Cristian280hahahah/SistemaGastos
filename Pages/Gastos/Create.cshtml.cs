using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaGastos.Data;
using SistemaGastos.Modelos;

namespace SistemaGastos.Pages.Gastos
{
    public class CreateModel : PageModel
    {
        private readonly SistemaGastos.Data.Contexto _context;

        public CreateModel(SistemaGastos.Data.Contexto context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Gasto Gasto { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Gastos.Add(Gasto);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
