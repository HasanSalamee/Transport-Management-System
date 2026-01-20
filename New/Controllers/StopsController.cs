using DataAccsess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace New.Controllers
{
    public class StopsController : Controller
    {
        private readonly AppDbContext _context;

        public StopsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Stops
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Stops.Include(s => s.Line);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Stops/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stop = await _context.Stops
                .Include(s => s.Line)
                .FirstOrDefaultAsync(m => m.StopId == id);
            if (stop == null)
            {
                return NotFound();
            }

            return View(stop);
        }

        // GET: Stops/Create
        [Authorize(Roles = "Admin")]

        public IActionResult Create()
        {
            try
            {
                ViewData["LineId"] = new SelectList(_context.Lines, "LineId", "Title");
                return View();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"خطأ في تحميل البيانات: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
        // POST: LinePassengers/Create
        [Authorize(Roles = "Admin")]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Stop stop)
        {
            try
            {
                Console.WriteLine($"Create -, LineId: {stop.LineId}");

                ModelState.Remove("Line");

                if (ModelState.IsValid)
                {
                    stop.StopId = Guid.NewGuid();
                    _context.Add(stop);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "تم تسجيل الراكب بنجاح!";
                    return RedirectToAction(nameof(Index));
                }
                ViewData["LineId"] = new SelectList(_context.Lines, "LineId", "Title");
                return View(stop);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Create Error: {ex.Message}");
                TempData["ErrorMessage"] = $"خطأ: {ex.Message}";

                ViewData["LineId"] = new SelectList(_context.Lines, "LineId", "Title");
                return View(stop);
            }
        }



        // GET: Stops/Edit/5
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stop = await _context.Stops.FindAsync(id);
            if (stop == null)
            {
                return NotFound();
            }
            ViewData["LineId"] = new SelectList(_context.Lines, "LineId", "Title", stop.LineId);
            return View(stop);
        }

        // POST: Stops/Edit/5
        [Authorize(Roles = "Admin")]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("StopId,Title,LineId")] Stop stop)
        {
            if (id != stop.StopId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(stop);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StopExists(stop.StopId))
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
            ViewData["LineId"] = new SelectList(_context.Lines, "LineId", "Title", stop.LineId);
            return View(stop);
        }

        // GET: Stops/Delete/5
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stop = await _context.Stops
                .Include(s => s.Line)
                .FirstOrDefaultAsync(m => m.StopId == id);
            if (stop == null)
            {
                return NotFound();
            }

            return View(stop);
        }

        // POST: Stops/Delete/5
        [Authorize(Roles = "Admin")]

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var stop = await _context.Stops
                .Include(s => s.Line)
                .FirstOrDefaultAsync(s => s.StopId == id);

            if (stop != null)
            {
                _context.Stops.Remove(stop);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StopExists(Guid id)
        {
            return _context.Stops.Any(e => e.StopId == id);
        }
    }
}