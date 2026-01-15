using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CSMS.Data;
using CSMS.Models;

namespace CSMS.Controllers;

public class PenempatanPekerjaController : Controller
{
    private readonly ApplicationDbContext _context;

    public PenempatanPekerjaController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var applicationDbContext = _context.PenempatanPekerjas.Include(p => p.Divisi).Include(p => p.Jabatan).Include(p => p.Pekerja);
        return View(await applicationDbContext.ToListAsync());
    }

    public IActionResult Create()
    {
        ViewData["DivisiId"] = new SelectList(_context.MasterDivisis, "DivisiId", "NamaDivisi");
        ViewData["JabatanId"] = new SelectList(_context.MasterJabatans, "JabatanId", "NamaJabatan");
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PenempatanPekerja penempatanPekerja)
    {
        if (ModelState.IsValid)
        {
            _context.Add(penempatanPekerja);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["DivisiId"] = new SelectList(_context.MasterDivisis, "DivisiId", "NamaDivisi", penempatanPekerja.DivisiId);
        ViewData["JabatanId"] = new SelectList(_context.MasterJabatans, "JabatanId", "NamaJabatan", penempatanPekerja.JabatanId);
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", penempatanPekerja.PekerjaId);
        return View(penempatanPekerja);
    }

    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();
        var penempatanPekerja = await _context.PenempatanPekerjas.FindAsync(id);
        if (penempatanPekerja == null) return NotFound();
        ViewData["DivisiId"] = new SelectList(_context.MasterDivisis, "DivisiId", "NamaDivisi", penempatanPekerja.DivisiId);
        ViewData["JabatanId"] = new SelectList(_context.MasterJabatans, "JabatanId", "NamaJabatan", penempatanPekerja.JabatanId);
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", penempatanPekerja.PekerjaId);
        return View(penempatanPekerja);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, PenempatanPekerja penempatanPekerja)
    {
        if (id != penempatanPekerja.PenempatanId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(penempatanPekerja);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PenempatanPekerjaExists(penempatanPekerja.PenempatanId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["DivisiId"] = new SelectList(_context.MasterDivisis, "DivisiId", "NamaDivisi", penempatanPekerja.DivisiId);
        ViewData["JabatanId"] = new SelectList(_context.MasterJabatans, "JabatanId", "NamaJabatan", penempatanPekerja.JabatanId);
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", penempatanPekerja.PekerjaId);
        return View(penempatanPekerja);
    }

    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();
        var penempatanPekerja = await _context.PenempatanPekerjas
            .Include(p => p.Divisi)
            .Include(p => p.Jabatan)
            .Include(p => p.Pekerja)
            .FirstOrDefaultAsync(m => m.PenempatanId == id);
        if (penempatanPekerja == null) return NotFound();
        return View(penempatanPekerja);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var penempatanPekerja = await _context.PenempatanPekerjas.FindAsync(id);
        if (penempatanPekerja != null)
        {
            _context.PenempatanPekerjas.Remove(penempatanPekerja);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool PenempatanPekerjaExists(Guid id)
    {
        return _context.PenempatanPekerjas.Any(e => e.PenempatanId == id);
    }
}
