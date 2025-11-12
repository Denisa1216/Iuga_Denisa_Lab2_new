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


        public IList<Book> Book { get; set; } = default!;

        public BookData BookD { get; set; } = new BookData();

        public int BookID { get; set; }
        public int CategoryID { get; set; }

       
        [BindProperty(SupportsGet = true)]
        public int? SelectedAuthorID { get; set; }

        public SelectList AuthorsSelectList { get; set; }

        public async Task OnGetAsync(int? id, int? categoryID)
        {
            
            var authorsQuery = _context.Author
                .OrderBy(a => a.LastName)
                .Select(a => new { a.ID, FullName = a.LastName + " " + a.FirstName });

            AuthorsSelectList = new SelectList(await authorsQuery.ToListAsync(), "ID", "FullName");

        
            var booksQuery = _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .AsQueryable();

           
            if (SelectedAuthorID.HasValue)
            {
                booksQuery = booksQuery.Where(b => b.AuthorID == SelectedAuthorID.Value);
            }

            BookD.Books = await booksQuery.ToListAsync();

            
            if (id != null)
            {
                BookID = id.Value;
                var book = BookD.Books.Single(b => b.ID == id.Value);
                BookD.Categories = book.BookCategories.Select(bc => bc.Category).ToList();
            }

           
            if (categoryID != null)
            {
                CategoryID = categoryID.Value;
            }
        }
    }
}

