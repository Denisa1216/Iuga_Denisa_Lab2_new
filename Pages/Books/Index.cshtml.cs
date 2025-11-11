using Iuga_Denisa_Lab2.Data;
using Iuga_Denisa_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Iuga_Denisa_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Iuga_Denisa_Lab2.Data.Iuga_Denisa_Lab2Context _context;

        public IndexModel(Iuga_Denisa_Lab2.Data.Iuga_Denisa_Lab2Context context)
        {
            _context = context;
        }
       

        public IList<Book> Book { get;set; } = default!;

        public SelectList AuthorsSelectList { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? SelectedAuthorID { get; set; }

        public async Task OnGetAsync()
        {
            var authors = await _context.Author
         .OrderBy(a => a.LastName)
         .ThenBy(a => a.FirstName)
         .ToListAsync();

            AuthorsSelectList = new SelectList(authors, "ID", "LastName");

            var booksQuery = _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .AsQueryable();

            if (SelectedAuthorID.HasValue)
            {
                booksQuery = booksQuery.Where(b => b.AuthorID == SelectedAuthorID.Value);
            }

            Book = await booksQuery.ToListAsync();
        }
    }
}
