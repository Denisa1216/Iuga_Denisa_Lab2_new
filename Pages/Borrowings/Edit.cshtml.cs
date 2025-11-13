using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Iuga_Denisa_Lab2.Data;
using Iuga_Denisa_Lab2.Models;

namespace Iuga_Denisa_Lab2.Pages.Borrowings
{
    public class EditModel : PageModel
    {
        private readonly Iuga_Denisa_Lab2Context _context;

        public EditModel(Iuga_Denisa_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Borrowing = await _context.Borrowing
                .Include(b => b.Book)
                    .ThenInclude(b => b.Author)
                .Include(b => b.Member)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Borrowing == null)
            {
                return NotFound();
            }

            var bookList = _context.Book
                .Include(b => b.Author)
                .Select(b => new
                {
                    b.ID,
                    BookFullName = b.Title + " - " +
                        (b.Author != null ? (b.Author.LastName + " " + b.Author.FirstName) : "")
                });

            ViewData["BookID"] = new SelectList(
                await bookList.ToListAsync(),
                "ID",
                "BookFullName",
                Borrowing.BookID
            );

            var memberList = _context.Member
                .Select(m => new
                {
                    m.ID,
                    FullName = (m.FirstName ?? "") + " " + (m.LastName ?? "")
                });

            ViewData["MemberID"] = new SelectList(
                await memberList.ToListAsync(),
                "ID",
                "FullName",
                Borrowing.MemberID
            );

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // ❗ Dacă formularul e invalid, refacem listele dropdown
                var bookList = _context.Book
                    .Include(b => b.Author)
                    .Select(b => new
                    {
                        b.ID,
                        BookFullName = b.Title + " - " +
                            (b.Author != null ? (b.Author.LastName + " " + b.Author.FirstName) : "")
                    });
                ViewData["BookID"] = new SelectList(await bookList.ToListAsync(), "ID", "BookFullName", Borrowing.BookID);

                var memberList = _context.Member
                    .Select(m => new
                    {
                        m.ID,
                        FullName = (m.FirstName ?? "") + " " + (m.LastName ?? "")
                    });
                ViewData["MemberID"] = new SelectList(await memberList.ToListAsync(), "ID", "FullName", Borrowing.MemberID);

                return Page();
            }

            _context.Attach(Borrowing).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BorrowingExists(Borrowing.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool BorrowingExists(int id)
        {
            return _context.Borrowing.Any(e => e.ID == id);
        }
    }
}