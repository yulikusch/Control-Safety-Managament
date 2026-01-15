using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CSMS.Data;
using CSMS.Models;

namespace CSMS.Controllers;

public class KontrakVendorController : Controller
{
    private readonly ApplicationDbContext _context;

    public KontrakVendorController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var applicationDbContext = _context.KontrakVendors.Include(k => k.Vendor);
        return View(await applicationDbContext.ToListAsync());
    }

    public IActionResult Create()
    {
        ViewData["VendorId"] = new SelectList(_context.MasterVendors, "VendorId", "NamaKontraktor");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KontrakVendor kontrakVendor)
    {
        if (ModelState.IsValid)
        {
            kontrakVendor.Created = DateTime.Now;
            _context.Add(kontrakVendor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["VendorId"] = new SelectList(_context.MasterVendors, "VendorId", "NamaKontraktor", kontrakVendor.VendorId);
        return View(kontrakVendor);
    }

    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();
        var kontrakVendor = await _context.KontrakVendors.FindAsync(id);
        if (kontrakVendor == null) return NotFound();
        ViewData["VendorId"] = new SelectList(_context.MasterVendors, "VendorId", "NamaKontraktor", kontrakVendor.VendorId);
        return View(kontrakVendor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, KontrakVendor kontrakVendor)
    {
        if (id != kontrakVendor.KontrakId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                kontrakVendor.Created = DateTime.Now; // Should keep original
                _context.Update(kontrakVendor);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KontrakVendorExists(kontrakVendor.KontrakId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["VendorId"] = new SelectList(_context.MasterVendors, "VendorId", "NamaKontraktor", kontrakVendor.VendorId);
        return View(kontrakVendor);
    }

    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();
        var kontrakVendor = await _context.KontrakVendors
            .Include(k => k.Vendor)
            .FirstOrDefaultAsync(m => m.KontrakId == id);
        if (kontrakVendor == null) return NotFound();
        return View(kontrakVendor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var kontrakVendor = await _context.KontrakVendors.FindAsync(id);
        if (kontrakVendor != null)
        {
            _context.KontrakVendors.Remove(kontrakVendor);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool KontrakVendorExists(Guid id)
    {
        return _context.KontrakVendors.Any(e => e.KontrakId == id);
    }
}
