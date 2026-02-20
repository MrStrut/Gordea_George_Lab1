using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Gordea_George_Lab1.Data;
using Gordea_George_Lab1.Models;

namespace Gordea_George_Lab1.Pages.Authors
{
    public class IndexModel : PageModel
    {
        private readonly Gordea_George_Lab1.Data.Gordea_George_Lab1Context _context;

        public IndexModel(Gordea_George_Lab1.Data.Gordea_George_Lab1Context context)
        {
            _context = context;
        }

        public IList<Author> Author { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Author = await _context.Author.ToListAsync();
        }
    }
}
