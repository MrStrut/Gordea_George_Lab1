using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Gordea_George_Lab1.Models;

namespace Gordea_George_Lab1.Data
{
    public class Gordea_George_Lab1Context : DbContext
    {
        public Gordea_George_Lab1Context (DbContextOptions<Gordea_George_Lab1Context> options)
            : base(options)
        {
        }

        public DbSet<Gordea_George_Lab1.Models.Book> Book { get; set; } = default!;
        public DbSet<Gordea_George_Lab1.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Gordea_George_Lab1.Models.Author> Author { get; set; } = default!;
    }
}
