using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Medesan_Catalina_Lab2.Data;
using Medesan_Catalina_Lab2.Models;

namespace Medesan_Catalina_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Medesan_Catalina_Lab2.Data.Medesan_Catalina_Lab2Context _context;

        public IndexModel(Medesan_Catalina_Lab2.Data.Medesan_Catalina_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Book = await _context.Book.ToListAsync();
        }
    }
}
