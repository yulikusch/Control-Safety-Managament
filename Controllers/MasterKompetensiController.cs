using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CSMS.Data;
using CSMS.Models;

namespace CSMS.Controllers;

public class MasterKompetensiController : Controller
{
    private readonly ApplicationDbContext _context;

    public MasterKompetensiController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.MasterKompetensis.ToListAsync());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MasterKompetensi masterKompetensi)
    {
        if (ModelState.IsValid)
        {
            _context.Add(masterKompetensi);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(masterKompetensi);
    }

    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();
        var masterKompetensi = await _context.MasterKompetensis.FindAsync(id);
        if (masterKompetensi == null) return NotFound();
        return View(masterKompetensi);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, MasterKompetensi masterKompetensi)
    {
        if (id != masterKompetensi.KompetensiId) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(masterKompetensi);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MasterKompetensiExists(masterKompetensi.KompetensiId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(masterKompetensi);
    }

    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();
        var masterKompetensi = await _context.MasterKompetensis.FirstOrDefaultAsync(m => m.KompetensiId == id);
        if (masterKompetensi == null) return NotFound();
        return View(masterKompetensi);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var masterKompetensi = await _context.MasterKompetensis.FindAsync(id);
        if (masterKompetensi != null)
        {
             _context.MasterKompetensis.Remove(masterKompetensi);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool MasterKompetensiExists(Guid id)
    {
        return _context.MasterKompetensis.Any(e => e.KompetensiId == id);
    }
}
