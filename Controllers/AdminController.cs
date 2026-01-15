using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GuestBook._2._0.Data;
using GuestBook._2._0.Models;

namespace GuestBook._2._0.Controllers
{
    public class AdminController : Controller
    {
        private readonly GuestbookContext _context;

        public AdminController(GuestbookContext context)
        {
            _context = context;
        }

        // GET: Admin
        public async Task<IActionResult> Index()
        {
            return View(await _context.GuestbookEntries.ToListAsync());
        }

        // GET: Admin/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var guestbookEntry = await _context.GuestbookEntries
                .FirstOrDefaultAsync(m => m.Id == id);
            if (guestbookEntry == null)
            {
                return NotFound();
            }

            return View(guestbookEntry);
        }

        // GET: Admin/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Message,CreatedDate")] GuestbookEntry guestbookEntry)
        {
            if (ModelState.IsValid)
            {
                _context.Add(guestbookEntry);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(guestbookEntry);
        }
        // POST: Admin/ClearAll
        [HttpPost]
        public async Task<IActionResult> ClearAll()
        {
            var allEntries = _context.GuestbookEntries;
            _context.GuestbookEntries.RemoveRange(allEntries);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        // GET: Admin/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var guestbookEntry = await _context.GuestbookEntries.FindAsync(id);
            if (guestbookEntry == null)
            {
                return NotFound();
            }
            return View(guestbookEntry);
        }

        // POST: Admin/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Message,CreatedDate")] GuestbookEntry guestbookEntry)
        {
            if (id != guestbookEntry.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(guestbookEntry);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GuestbookEntryExists(guestbookEntry.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(guestbookEntry);
        }

        // GET: Admin/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var guestbookEntry = await _context.GuestbookEntries
                .FirstOrDefaultAsync(m => m.Id == id);
            if (guestbookEntry == null)
            {
                return NotFound();
            }

            return View(guestbookEntry);
        }

        // POST: Admin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var guestbookEntry = await _context.GuestbookEntries.FindAsync(id);
            if (guestbookEntry != null)
            {
                _context.GuestbookEntries.Remove(guestbookEntry);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GuestbookEntryExists(int id)
        {
            return _context.GuestbookEntries.Any(e => e.Id == id);
        }
    }
}
