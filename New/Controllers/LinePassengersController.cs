using DataAccsess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace New.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LinePassengersController : Controller
    {
        private readonly AppDbContext _context;

        public LinePassengersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: LinePassengers
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.LinePassengers.Include(l => l.Line);
            return View(await appDbContext.ToListAsync());
        }

        // GET: LinePassengers/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                TempData["ErrorMessage"] = "المعرف غير موجود";
                return RedirectToAction(nameof(Index));
            }

            var linePassenger = await _context.LinePassengers
                .Include(l => l.Line)
                .FirstOrDefaultAsync(m => m.LinePassengersId == id);

            if (linePassenger == null)
            {
                TempData["ErrorMessage"] = "تسجيل الراكب غير موجود";
                return RedirectToAction(nameof(Index));
            }

            return View(linePassenger);
        }

        // GET: LinePassengers/Create
        public IActionResult Create()
        {
            try
            {
                ViewData["LineId"] = new SelectList(_context.Lines, "LineId", "Title");
                ViewData["AppUser"] = new SelectList(_context.Users, "Id", "UserName");
                return View();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"خطأ في تحميل البيانات: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: LinePassengers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LinePassenger linePassenger)
        {
            try
            {
                Console.WriteLine($"Create - EmpId: {linePassenger.EmpId}, LineId: {linePassenger.LineId}");

                ModelState.Remove("Line");

                if (ModelState.IsValid)
                {
                    linePassenger.LinePassengersId = Guid.NewGuid();
                    _context.Add(linePassenger);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "تم تسجيل الراكب بنجاح!";
                    return RedirectToAction(nameof(Index));
                }

                ViewData["LineId"] = new SelectList(_context.Lines, "LineId", "Title");
                ViewData["AppUser"] = new SelectList(_context.Users, "Id", "UserName");
                return View(linePassenger);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Create Error: {ex.Message}");
                TempData["ErrorMessage"] = $"خطأ: {ex.Message}";

                ViewData["LineId"] = new SelectList(_context.Lines, "LineId", "Title");
                ViewData["AppUser"] = new SelectList(_context.Users, "Id", "UserName");
                return View(linePassenger);
            }
        }

        // GET: LinePassengers/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            try
            {
                if (id == null)
                {
                    TempData["ErrorMessage"] = "المعرف غير موجود";
                    return RedirectToAction(nameof(Index));
                }

                var linePassenger = await _context.LinePassengers.FindAsync(id);
                if (linePassenger == null)
                {
                    TempData["ErrorMessage"] = "تسجيل الراكب غير موجود";
                    return RedirectToAction(nameof(Index));
                }

                ViewData["LineId"] = new SelectList(_context.Lines, "LineId", "Title", linePassenger.LineId);
                ViewData["AppUser"] = new SelectList(_context.Users, "Id", "UserName", linePassenger.EmpId);
                return View(linePassenger);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"خطأ: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: LinePassengers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, LinePassenger linePassenger)
        {
            try
            {
                if (id != linePassenger.LinePassengersId)
                {
                    TempData["ErrorMessage"] = "المعرف غير متطابق";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.Remove("Line");

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(linePassenger);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "تم تحديث بيانات الراكب بنجاح!";
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!LinePassengerExists(linePassenger.LinePassengersId))
                        {
                            TempData["ErrorMessage"] = "تسجيل الراكب غير موجود";
                            return RedirectToAction(nameof(Index));
                        }
                        else
                        {
                            throw;
                        }
                    }
                    return RedirectToAction(nameof(Index));
                }

                ViewData["LineId"] = new SelectList(_context.Lines, "LineId", "Title", linePassenger.LineId);
                ViewData["AppUser"] = new SelectList(_context.Users, "Id", "UserName", linePassenger.EmpId);
                return View(linePassenger);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"خطأ: {ex.Message}";
                ViewData["LineId"] = new SelectList(_context.Lines, "LineId", "Title", linePassenger.LineId);
                ViewData["AppUser"] = new SelectList(_context.Users, "Id", "UserName", linePassenger.EmpId);
                return View(linePassenger);
            }
        }

        // GET: LinePassengers/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            try
            {
                if (id == null)
                {
                    TempData["ErrorMessage"] = "المعرف غير موجود";
                    return RedirectToAction(nameof(Index));
                }

                var linePassenger = await _context.LinePassengers
                    .Include(l => l.Line)
                    .FirstOrDefaultAsync(m => m.LinePassengersId == id);

                if (linePassenger == null)
                {
                    TempData["ErrorMessage"] = "تسجيل الراكب غير موجود";
                    return RedirectToAction(nameof(Index));
                }

                return View(linePassenger);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"خطأ: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: LinePassengers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            try
            {
                var linePassenger = await _context.LinePassengers
                    .FirstOrDefaultAsync(lp => lp.LinePassengersId == id);

                if (linePassenger != null)
                {
                    _context.LinePassengers.Remove(linePassenger);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "تم حذف تسجيل الراكب بنجاح!";
                }
                else
                {
                    TempData["ErrorMessage"] = "تسجيل الراكب غير موجود";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"خطأ في الحذف: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        private bool LinePassengerExists(Guid id)
        {
            return _context.LinePassengers.Any(e => e.LinePassengersId == id);
        }
    }
}