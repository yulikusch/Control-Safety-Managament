using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CSMS.Data;
using CSMS.Models;

namespace CSMS.Controllers;

public class MasterDepartemenController : Controller
{
    private readonly ApplicationDbContext _context;

    public MasterDepartemenController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.MasterDepartemens.ToListAsync());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MasterDepartemen masterDepartemen)
    {
        if (ModelState.IsValid)
        {
            _context.Add(masterDepartemen);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(masterDepartemen);
    }

    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();
        var masterDepartemen = await _context.MasterDepartemens.FindAsync(id);
        if (masterDepartemen == null) return NotFound();
        return View(masterDepartemen);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, MasterDepartemen masterDepartemen)
    {
        if (id != masterDepartemen.DepartemenId) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(masterDepartemen);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MasterDepartemenExists(masterDepartemen.DepartemenId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(masterDepartemen);
    }

    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();
        var masterDepartemen = await _context.MasterDepartemens.FirstOrDefaultAsync(m => m.DepartemenId == id);
        if (masterDepartemen == null) return NotFound();
        return View(masterDepartemen);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var masterDepartemen = await _context.MasterDepartemens.FindAsync(id);
        if (masterDepartemen != null)
        {
             _context.MasterDepartemens.Remove(masterDepartemen);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool MasterDepartemenExists(Guid id)
    {
        return _context.MasterDepartemens.Any(e => e.DepartemenId == id);
    }
}
