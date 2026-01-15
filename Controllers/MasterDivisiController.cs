using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CSMS.Data;
using CSMS.Models;

namespace CSMS.Controllers;

public class MasterDivisiController : Controller
{
    private readonly ApplicationDbContext _context;

    public MasterDivisiController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.MasterDivisis.ToListAsync());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MasterDivisi masterDivisi)
    {
        if (ModelState.IsValid)
        {
            _context.Add(masterDivisi);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(masterDivisi);
    }

    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();
        var masterDivisi = await _context.MasterDivisis.FindAsync(id);
        if (masterDivisi == null) return NotFound();
        return View(masterDivisi);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, MasterDivisi masterDivisi)
    {
        if (id != masterDivisi.DivisiId) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(masterDivisi);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MasterDivisiExists(masterDivisi.DivisiId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(masterDivisi);
    }

    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();
        var masterDivisi = await _context.MasterDivisis.FirstOrDefaultAsync(m => m.DivisiId == id);
        if (masterDivisi == null) return NotFound();
        return View(masterDivisi);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var masterDivisi = await _context.MasterDivisis.FindAsync(id);
        if (masterDivisi != null)
        {
             _context.MasterDivisis.Remove(masterDivisi);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool MasterDivisiExists(Guid id)
    {
        return _context.MasterDivisis.Any(e => e.DivisiId == id);
    }
}
