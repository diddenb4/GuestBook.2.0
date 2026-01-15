using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuestBook._2._0.Data;
using GuestBook._2._0.Models;

namespace GuestBook._2._0.Controllers
{
    public class HomeController : Controller
    {
        private readonly GuestbookContext _context;

        public HomeController(GuestbookContext context)
        {
            _context = context;
        }

        // GET: Loads the page with the feed and the empty form
        public async Task<IActionResult> Index()
        {
            var viewModel = new GuestbookViewModel
            {
                Entries = await _context.GuestbookEntries
                                        .OrderByDescending(e => e.CreatedDate)
                                        .ToListAsync(),
                NewEntry = new GuestbookEntry()
            };
            return View(viewModel);
        }

        // POST: Saves the new message when the user clicks "Submit"
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(GuestbookViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.NewEntry.CreatedDate = DateTime.Now;
                _context.GuestbookEntries.Add(model.NewEntry);
                await _context.SaveChangesAsync();

                // Refresh the page to show the new post
                return RedirectToAction(nameof(Index));
            }

            // If there's an error (like a blank message), reload the list
            model.Entries = await _context.GuestbookEntries
                                          .OrderByDescending(e => e.CreatedDate)
                                          .ToListAsync();
            return View(model);
        }
    }
}