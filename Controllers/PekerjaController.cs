using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CSMS.Data;
using CSMS.Models;

namespace CSMS.Controllers;

public class PekerjaController : Controller
{
    private readonly ApplicationDbContext _context;

    public PekerjaController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var applicationDbContext = _context.Pekerjas.Include(p => p.Vendor);
        return View(await applicationDbContext.ToListAsync());
    }

    public IActionResult Create()
    {
        ViewData["VendorId"] = new SelectList(_context.MasterVendors, "VendorId", "NamaKontraktor");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Pekerja pekerja)
    {
        if (ModelState.IsValid)
        {
            pekerja.Created = DateTime.Now;
            pekerja.Updated = DateTime.Now;
            _context.Add(pekerja);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["VendorId"] = new SelectList(_context.MasterVendors, "VendorId", "NamaKontraktor", pekerja.VendorId);
        return View(pekerja);
    }

    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();
        var pekerja = await _context.Pekerjas.FindAsync(id);
        if (pekerja == null) return NotFound();
        ViewData["VendorId"] = new SelectList(_context.MasterVendors, "VendorId", "NamaKontraktor", pekerja.VendorId);
        return View(pekerja);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Pekerja pekerja)
    {
        if (id != pekerja.PekerjaId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                pekerja.Updated = DateTime.Now;
                 // Assuming Created shouldn't change, but need to fetch original or handle it
                _context.Update(pekerja);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PekerjaExists(pekerja.PekerjaId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["VendorId"] = new SelectList(_context.MasterVendors, "VendorId", "NamaKontraktor", pekerja.VendorId);
        return View(pekerja);
    }

    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();
        var pekerja = await _context.Pekerjas
            .Include(p => p.Vendor)
            .FirstOrDefaultAsync(m => m.PekerjaId == id);
        if (pekerja == null) return NotFound();
        return View(pekerja);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var pekerja = await _context.Pekerjas.FindAsync(id);
        if (pekerja != null)
        {
            _context.Pekerjas.Remove(pekerja);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool PekerjaExists(Guid id)
    {
        return _context.Pekerjas.Any(e => e.PekerjaId == id);
    }
}
