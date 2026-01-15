using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CSMS.Data;
using CSMS.Models;

namespace CSMS.Controllers;

public class SertifikatPekerjaController : Controller
{
    private readonly ApplicationDbContext _context;

    public SertifikatPekerjaController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var applicationDbContext = _context.SertifikatPekerjas.Include(s => s.Pekerja);
        return View(await applicationDbContext.ToListAsync());
    }

    public IActionResult Create()
    {
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SertifikatPekerja sertifikatPekerja)
    {
        if (ModelState.IsValid)
        {
            _context.Add(sertifikatPekerja);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", sertifikatPekerja.PekerjaId);
        return View(sertifikatPekerja);
    }

    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();
        var sertifikatPekerja = await _context.SertifikatPekerjas.FindAsync(id);
        if (sertifikatPekerja == null) return NotFound();
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", sertifikatPekerja.PekerjaId);
        return View(sertifikatPekerja);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, SertifikatPekerja sertifikatPekerja)
    {
        if (id != sertifikatPekerja.SertifikatId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(sertifikatPekerja);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SertifikatPekerjaExists(sertifikatPekerja.SertifikatId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", sertifikatPekerja.PekerjaId);
        return View(sertifikatPekerja);
    }

    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();
        var sertifikatPekerja = await _context.SertifikatPekerjas
            .Include(s => s.Pekerja)
            .FirstOrDefaultAsync(m => m.SertifikatId == id);
        if (sertifikatPekerja == null) return NotFound();
        return View(sertifikatPekerja);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var sertifikatPekerja = await _context.SertifikatPekerjas.FindAsync(id);
        if (sertifikatPekerja != null)
        {
            _context.SertifikatPekerjas.Remove(sertifikatPekerja);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool SertifikatPekerjaExists(Guid id)
    {
        return _context.SertifikatPekerjas.Any(e => e.SertifikatId == id);
    }
}
