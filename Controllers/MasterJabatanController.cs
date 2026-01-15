using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CSMS.Data;
using CSMS.Models;

namespace CSMS.Controllers;

public class MasterJabatanController : Controller
{
    private readonly ApplicationDbContext _context;

    public MasterJabatanController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var applicationDbContext = _context.MasterJabatans.Include(m => m.Departemen);
        return View(await applicationDbContext.ToListAsync());
    }

    public IActionResult Create()
    {
        ViewData["DepartemenId"] = new SelectList(_context.MasterDepartemens, "DepartemenId", "NamaDepartemen");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MasterJabatan masterJabatan)
    {
        if (ModelState.IsValid)
        {
            _context.Add(masterJabatan);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["DepartemenId"] = new SelectList(_context.MasterDepartemens, "DepartemenId", "NamaDepartemen", masterJabatan.DepartemenId);
        return View(masterJabatan);
    }

    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();
        var masterJabatan = await _context.MasterJabatans.FindAsync(id);
        if (masterJabatan == null) return NotFound();
        ViewData["DepartemenId"] = new SelectList(_context.MasterDepartemens, "DepartemenId", "NamaDepartemen", masterJabatan.DepartemenId);
        return View(masterJabatan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, MasterJabatan masterJabatan)
    {
        if (id != masterJabatan.JabatanId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(masterJabatan);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MasterJabatanExists(masterJabatan.JabatanId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["DepartemenId"] = new SelectList(_context.MasterDepartemens, "DepartemenId", "NamaDepartemen", masterJabatan.DepartemenId);
        return View(masterJabatan);
    }

    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();
        var masterJabatan = await _context.MasterJabatans
            .Include(m => m.Departemen)
            .FirstOrDefaultAsync(m => m.JabatanId == id);
        if (masterJabatan == null) return NotFound();
        return View(masterJabatan);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var masterJabatan = await _context.MasterJabatans.FindAsync(id);
        if (masterJabatan != null)
        {
            _context.MasterJabatans.Remove(masterJabatan);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool MasterJabatanExists(Guid id)
    {
        return _context.MasterJabatans.Any(e => e.JabatanId == id);
    }
}
