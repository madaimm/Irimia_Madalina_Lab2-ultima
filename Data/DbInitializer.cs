using Microsoft.EntityFrameworkCore;
using Irimia_Madalina_Lab2_bun_.Models;
using Irimia_Madalina_Lab2_bun_.Data;

namespace Irimia_Madalina_Lab2_bun_.Data
{
    public static class DbInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new Irimia_Madalina_Lab2_bun_.Data.LibraryContext(
                serviceProvider.GetRequiredService<DbContextOptions<Irimia_Madalina_Lab2_bun_.Data.LibraryContext>>()))
            {
                // Verificăm dacă există deja date (folosim pluralul Books conform DbSet-ului tău)
                if (context.Book.Any())
                {
                    return; // BD a fost populată anterior
                }

                // Adăugare Cărți
                context.Book.AddRange(
                    new Book { Title = "Baltagul", Author = "Mihail Sadoveanu", Price = 22m },
                    new Book { Title = "Enigma Otiliei", Author = "George Calinescu", Price = 18m },
                    new Book { Title = "Maytrei", Author = "Mircea Eliade", Price = 27m }
                );

                // Adăugare Genuri
                context.Genre.AddRange(
                    new Genre { Name = "Roman" },
                    new Genre { Name = "Nuvela" },
                    new Genre { Name = "Poezie" }
                );

                // Adăugare Clienți
                context.Customer.AddRange(
                    new Customer
                    {
                        Name = "Popescu Marcela",
                        Adress = "Str. Plopilor, nr. 24",
                        BirthDate = DateTime.Parse("1979-09-01")
                    },
                    new Customer
                    {
                        Name = "Mihailescu Cornel",
                        Adress = "Str. Bucuresti, nr. 45, ap. 2",
                        BirthDate = DateTime.Parse("1969-07-08")
                    }
                );

                context.SaveChanges();
            }
        }
    }
}