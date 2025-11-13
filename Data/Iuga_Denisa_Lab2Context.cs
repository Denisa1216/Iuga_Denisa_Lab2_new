using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Iuga_Denisa_Lab2.Models;

namespace Iuga_Denisa_Lab2.Data
{
    public class Iuga_Denisa_Lab2Context : DbContext
    {
        public Iuga_Denisa_Lab2Context (DbContextOptions<Iuga_Denisa_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Iuga_Denisa_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Iuga_Denisa_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Author> Author { get; set; }
        public DbSet<Iuga_Denisa_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Iuga_Denisa_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Iuga_Denisa_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
