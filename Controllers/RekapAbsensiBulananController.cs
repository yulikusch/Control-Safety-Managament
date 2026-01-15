using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CSMS.Data;
using CSMS.Models;

namespace CSMS.Controllers;

public class RekapAbsensiBulananController : Controller
{
    private readonly ApplicationDbContext _context;

    public RekapAbsensiBulananController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var applicationDbContext = _context.RekapAbsensiBulanans.Include(r => r.Pekerja);
        return View(await applicationDbContext.ToListAsync());
    }

    public IActionResult Create()
    {
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RekapAbsensiBulanan rekapAbsensiBulanan)
    {
        if (ModelState.IsValid)
        {
            _context.Add(rekapAbsensiBulanan);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", rekapAbsensiBulanan.PekerjaId);
        return View(rekapAbsensiBulanan);
    }

    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();
        var rekapAbsensiBulanan = await _context.RekapAbsensiBulanans.FindAsync(id);
        if (rekapAbsensiBulanan == null) return NotFound();
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", rekapAbsensiBulanan.PekerjaId);
        return View(rekapAbsensiBulanan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, RekapAbsensiBulanan rekapAbsensiBulanan)
    {
        if (id != rekapAbsensiBulanan.RekapId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(rekapAbsensiBulanan);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RekapAbsensiBulananExists(rekapAbsensiBulanan.RekapId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", rekapAbsensiBulanan.PekerjaId);
        return View(rekapAbsensiBulanan);
    }

    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();
        var rekapAbsensiBulanan = await _context.RekapAbsensiBulanans
            .Include(r => r.Pekerja)
            .FirstOrDefaultAsync(m => m.RekapId == id);
        if (rekapAbsensiBulanan == null) return NotFound();
        return View(rekapAbsensiBulanan);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var rekapAbsensiBulanan = await _context.RekapAbsensiBulanans.FindAsync(id);
        if (rekapAbsensiBulanan != null)
        {
            _context.RekapAbsensiBulanans.Remove(rekapAbsensiBulanan);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool RekapAbsensiBulananExists(Guid id)
    {
        return _context.RekapAbsensiBulanans.Any(e => e.RekapId == id);
    }
}
