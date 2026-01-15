using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CSMS.Data;
using CSMS.Models;

namespace CSMS.Controllers;

public class MasterVendorController : Controller
{
    private readonly ApplicationDbContext _context;

    public MasterVendorController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.MasterVendors.ToListAsync());
    }

    // GET: MasterVendor/Details/5
    public async Task<IActionResult> Details(Guid? id)
    {
        if (id == null) return NotFound();

        var masterVendor = await _context.MasterVendors
            .FirstOrDefaultAsync(m => m.VendorId == id);
        if (masterVendor == null) return NotFound();

        return View(masterVendor);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MasterVendor masterVendor)
    {
        if (ModelState.IsValid)
        {
            masterVendor.Created = DateTime.Now;
            _context.Add(masterVendor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(masterVendor);
    }
    
    // GET: MasterVendor/Edit/5
    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();

        var masterVendor = await _context.MasterVendors.FindAsync(id);
        if (masterVendor == null) return NotFound();
        return View(masterVendor);
    }

    // POST: MasterVendor/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, MasterVendor masterVendor)
    {
        if (id != masterVendor.VendorId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                masterVendor.Created = DateTime.Now; // Should probably keep original creation date, but simplified for now
                _context.Update(masterVendor);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MasterVendorExists(masterVendor.VendorId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(masterVendor);
    }

    // GET: MasterVendor/Delete/5
    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();

        var masterVendor = await _context.MasterVendors
            .FirstOrDefaultAsync(m => m.VendorId == id);
        if (masterVendor == null) return NotFound();

        return View(masterVendor);
    }

    // POST: MasterVendor/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var masterVendor = await _context.MasterVendors.FindAsync(id);
        if (masterVendor != null)
        {
            _context.MasterVendors.Remove(masterVendor);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool MasterVendorExists(Guid id)
    {
        return _context.MasterVendors.Any(e => e.VendorId == id);
    }
}
