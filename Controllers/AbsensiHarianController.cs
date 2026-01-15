using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CSMS.Data;
using CSMS.Models;

namespace CSMS.Controllers;

public class AbsensiHarianController : Controller
{
    private readonly ApplicationDbContext _context;

    public AbsensiHarianController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var applicationDbContext = _context.AbsensiHarians.Include(a => a.Pekerja);
        return View(await applicationDbContext.ToListAsync());
    }

    public IActionResult Create()
    {
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AbsensiHarian absensiHarian)
    {
        if (ModelState.IsValid)
        {
            _context.Add(absensiHarian);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", absensiHarian.PekerjaId);
        return View(absensiHarian);
    }

    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();
        var absensiHarian = await _context.AbsensiHarians.FindAsync(id);
        if (absensiHarian == null) return NotFound();
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", absensiHarian.PekerjaId);
        return View(absensiHarian);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, AbsensiHarian absensiHarian)
    {
        if (id != absensiHarian.AbsensiId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(absensiHarian);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AbsensiHarianExists(absensiHarian.AbsensiId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", absensiHarian.PekerjaId);
        return View(absensiHarian);
    }

    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();
        var absensiHarian = await _context.AbsensiHarians
            .Include(a => a.Pekerja)
            .FirstOrDefaultAsync(m => m.AbsensiId == id);
        if (absensiHarian == null) return NotFound();
        return View(absensiHarian);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var absensiHarian = await _context.AbsensiHarians.FindAsync(id);
        if (absensiHarian != null)
        {
            _context.AbsensiHarians.Remove(absensiHarian);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool AbsensiHarianExists(Guid id)
    {
        return _context.AbsensiHarians.Any(e => e.AbsensiId == id);
    }
}
