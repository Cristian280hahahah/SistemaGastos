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

        public IList<Gasto> Gasto { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Gasto = await _context.Gastos.ToListAsync();
        }
    }
}
