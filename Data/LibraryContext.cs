using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Irimia_Madalina_Lab2_bun_.Models;

namespace Irimia_Madalina_Lab2_bun_.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext (DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        public DbSet<Irimia_Madalina_Lab2_bun_.Models.Book> Book { get; set; } = default!;
        public DbSet <Irimia_Madalina_Lab2_bun_.Models.Customer> Customer { get; set; } = default!;
        public DbSet<Irimia_Madalina_Lab2_bun_.Models.Genre> Genre { get; set; } = default!;
        public DbSet<Irimia_Madalina_Lab2_bun_.Models.Author> Author { get; set; } = default!;
        public DbSet<Irimia_Madalina_Lab2_bun_.Models.Order> Order { get; set; } = default!;
       
    }
}
