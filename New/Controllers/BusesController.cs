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
    [Authorize(Roles = "Admin")]
    public class BusesController : Controller
    {
        private readonly AppDbContext _context;

        public BusesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Buses
        public async Task<IActionResult> Index()
        {
            return View(await _context.Buses.ToListAsync());
        }

        // GET: Buses/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bus = await _context.Buses
                .FirstOrDefaultAsync(m => m.BusId == id);
            if (bus == null)
            {
                return NotFound();
            }

            return View(bus);
        }

        // GET: Buses/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Buses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BusId,Capacity,Model,Year,Status,DriverId")] Bus bus)
        {
            if (ModelState.IsValid)
            {
                bus.BusId = Guid.NewGuid();
                _context.Add(bus);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "تم إنشاء الحافلة بنجاح";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = "حدث خطأ أثناء إنشاء الحافلة";
            return View(bus);
        }

        // GET: Buses/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bus = await _context.Buses.FindAsync(id);
            if (bus == null)
            {
                return NotFound();
            }

            return View(bus);
        }

        // POST: Buses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("BusId,Capacity,Model,Year,Status,DriverId")] Bus bus)
        {
            if (id != bus.BusId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // الحفاظ على القيم الحالية التي لا تأتي من النموذج
                    var existingBus = await _context.Buses.AsNoTracking()
                        .FirstOrDefaultAsync(b => b.BusId == id);

                    if (existingBus != null)
                    {
                        // إذا كان DriverId فارغاً في النموذج، نحتفظ بالقيمة الحالية
                        if (string.IsNullOrEmpty(bus.DriverId) && !string.IsNullOrEmpty(existingBus.DriverId))
                        {
                            bus.DriverId = existingBus.DriverId;
                        }

                        // نسخ القيم الأخرى التي قد تكون موجودة في قاعدة البيانات
                        _context.Entry(bus).State = EntityState.Modified;

                        // طلب من EF Core تحديث جميع الحقول
                        _context.Update(bus);
                    }

                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "تم تحديث الحافلة بنجاح";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BusExists(bus.BusId))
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

            TempData["ErrorMessage"] = "حدث خطأ أثناء تحديث الحافلة";
            return View(bus);
        }

        // طريقة Edit بديلة أكثر أماناً
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditWithModelState(Guid id, Bus busModel)
        {
            if (id != busModel.BusId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingBus = await _context.Buses.FindAsync(id);

                    if (existingBus == null)
                    {
                        return NotFound();
                    }

                    existingBus.Capacity = busModel.Capacity;
                    existingBus.Model = busModel.Model;
                    existingBus.Year = busModel.Year;
                    existingBus.Status = busModel.Status;

                    if (!string.IsNullOrEmpty(busModel.DriverId))
                    {
                        existingBus.DriverId = busModel.DriverId;
                    }

                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "تم تحديث الحافلة بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BusExists(busModel.BusId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            TempData["ErrorMessage"] = "حدث خطأ أثناء تحديث الحافلة";
            return View(busModel);
        }

        // GET: Buses/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bus = await _context.Buses
                .FirstOrDefaultAsync(m => m.BusId == id);
            if (bus == null)
            {
                return NotFound();
            }

            // تحقق من الخط المرتبط
            var relatedLine = await _context.Lines
                .FirstOrDefaultAsync(l => l.BusId == id);

            ViewBag.RelatedLine = relatedLine;
            ViewBag.HasRelatedLine = relatedLine != null;

            return View(bus);
        }

        // POST: Buses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var bus = await _context.Buses
                .FirstOrDefaultAsync(b => b.BusId == id);

            if (bus == null)
            {
                return NotFound();
            }

            var line = await _context.Lines
                .Include(l => l.Stops)
                .Include(l => l.LinePassengers)
                .FirstOrDefaultAsync(l => l.BusId == id);

            if (line != null)
            {
                if (line.Stops != null && line.Stops.Any())
                {
                    _context.Stops.RemoveRange(line.Stops);
                }

                if (line.LinePassengers != null && line.LinePassengers.Any())
                {
                    _context.LinePassengers.RemoveRange(line.LinePassengers);
                }

                _context.Lines.Remove(line);
            }

            _context.Buses.Remove(bus);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "تم حذف الحافلة بنجاح";
            return RedirectToAction(nameof(Index));
        }

        private bool BusExists(Guid id)
        {
            return _context.Buses.Any(e => e.BusId == id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetDriver(Guid id)
        {
            var bus = await _context.Buses.FindAsync(id);

            if (bus == null)
            {
                return NotFound();
            }

            bus.DriverId = null;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "تم إعادة تعيين السائق بنجاح";
            return RedirectToAction(nameof(Edit), new { id = bus.BusId });
        }
    }
}