using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Gordea_George_Lab1.Data;
using Gordea_George_Lab1.Models;

namespace Gordea_George_Lab1.Pages.Publishers
{
    public class CreateModel : PageModel
    {
        private readonly Gordea_George_Lab1.Data.Gordea_George_Lab1Context _context;

        public CreateModel(Gordea_George_Lab1.Data.Gordea_George_Lab1Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Publisher Publisher { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Publisher.Add(Publisher);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
