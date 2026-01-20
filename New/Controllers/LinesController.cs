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
    public class LinesController : Controller
    {
        private readonly AppDbContext _context;

        public LinesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Lines
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Lines.Include(l => l.Bus);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Lines/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var line = await _context.Lines
                .Include(l => l.Bus)
                .Include(l => l.Stops)
                .Include(l => l.LinePassengers)
                .FirstOrDefaultAsync(m => m.LineId == id);
            if (line == null)
            {
                return NotFound();
            }

            return View(line);
        }

        // GET: Lines/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["BusId"] = new SelectList(_context.Buses, "BusId", "Model");
            return View();
        }

        // POST: Lines/Create
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LineId,Title,DriverId,SupervisesId,BusId")] Line line)
        {
            if (ModelState.IsValid)
            {
                var selectedBus = await _context.Buses.FindAsync(line.BusId);

                if (selectedBus == null)
                {
                    ModelState.AddModelError("BusId", "الباص المحدد غير موجود");
                    ViewData["BusId"] = new SelectList(_context.Buses, "BusId", "Model");
                    return View(line);
                }

                line.DriverId = selectedBus.DriverId;
                line.LineId = Guid.NewGuid();
                _context.Add(line);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BusId"] = new SelectList(_context.Buses, "BusId", "Model");
            return View(line);
        }


        // GET: Lines/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var line = await _context.Lines.FindAsync(id);
            if (line == null)
            {
                return NotFound();
            }
            ViewData["BusId"] = new SelectList(_context.Buses, "BusId", "Model", line.BusId);
            return View(line);
        }

        // POST: Lines/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("LineId,Title,DriverId,SupervisesId,BusId")] Line line)
        {
            if (id != line.LineId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(line);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LineExists(line.LineId))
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
            ViewData["BusId"] = new SelectList(_context.Buses, "BusId", "Model", line.BusId);
            return View(line);
        }

        // GET: Lines/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var line = await _context.Lines
                .Include(l => l.Bus)
                .Include(l => l.Stops)
                .Include(l => l.LinePassengers)
                .FirstOrDefaultAsync(m => m.LineId == id);
            if (line == null)
            {
                return NotFound();
            }

            ViewBag.StopsCount = line.Stops?.Count ?? 0;
            ViewBag.PassengersCount = line.LinePassengers?.Count ?? 0;

            return View(line);
        }

        // POST: Lines/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var line = await _context.Lines
                .Include(l => l.Bus)
                .Include(l => l.Stops)
                .Include(l => l.LinePassengers)
                .FirstOrDefaultAsync(l => l.LineId == id);

            if (line == null)
            {
                return NotFound();
            }

            if (line.Stops != null && line.Stops.Any())
            {
                _context.Stops.RemoveRange(line.Stops);
            }

            if (line.LinePassengers != null && line.LinePassengers.Any())
            {
                _context.LinePassengers.RemoveRange(line.LinePassengers);
            }

            _context.Lines.Remove(line);

           
            if (line.Bus != null)
            {
                _context.Buses.Remove(line.Bus);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LineExists(Guid id)
        {
            return _context.Lines.Any(e => e.LineId == id);
        }
    }
}