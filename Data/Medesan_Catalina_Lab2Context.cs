using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Medesan_Catalina_Lab2.Models;

namespace Medesan_Catalina_Lab2.Data
{
    public class Medesan_Catalina_Lab2Context : DbContext
    {
        public Medesan_Catalina_Lab2Context (DbContextOptions<Medesan_Catalina_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Medesan_Catalina_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Medesan_Catalina_Lab2.Models.Publisher> Publisher { get; set; } = default!;
    }
}
