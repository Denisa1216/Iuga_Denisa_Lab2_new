using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Iuga_Denisa_Lab2.Data;
using Iuga_Denisa_Lab2.Models;

namespace Iuga_Denisa_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Iuga_Denisa_Lab2.Data.Iuga_Denisa_Lab2Context _context;

        public DetailsModel(Iuga_Denisa_Lab2.Data.Iuga_Denisa_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;
        public IEnumerable<Category> Categories { get; set; }
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author) 
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
            {
                return NotFound();
            }
            Categories = Book.BookCategories?.Select(bc => bc.Category).ToList();

            return Page();
        }
    }
}
