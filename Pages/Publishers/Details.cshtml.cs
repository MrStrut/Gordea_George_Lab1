using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Gordea_George_Lab1.Data;
using Gordea_George_Lab1.Models;

namespace Gordea_George_Lab1.Pages.Publishers
{
    public class DetailsModel : PageModel
    {
        private readonly Gordea_George_Lab1.Data.Gordea_George_Lab1Context _context;

        public DetailsModel(Gordea_George_Lab1.Data.Gordea_George_Lab1Context context)
        {
            _context = context;
        }

        public Publisher Publisher { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var publisher = await _context.Publisher.FirstOrDefaultAsync(m => m.ID == id);
            if (publisher == null)
            {
                return NotFound();
            }
            else
            {
                Publisher = publisher;
            }
            return Page();
        }
    }
}
