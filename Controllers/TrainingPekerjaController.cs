using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CSMS.Data;
using CSMS.Models;

namespace CSMS.Controllers;

public class TrainingPekerjaController : Controller
{
    private readonly ApplicationDbContext _context;

    public TrainingPekerjaController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var applicationDbContext = _context.TrainingPekerjas.Include(t => t.Pekerja);
        return View(await applicationDbContext.ToListAsync());
    }

    public IActionResult Create()
    {
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TrainingPekerja trainingPekerja)
    {
        if (ModelState.IsValid)
        {
            _context.Add(trainingPekerja);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", trainingPekerja.PekerjaId);
        return View(trainingPekerja);
    }

    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();
        var trainingPekerja = await _context.TrainingPekerjas.FindAsync(id);
        if (trainingPekerja == null) return NotFound();
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", trainingPekerja.PekerjaId);
        return View(trainingPekerja);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, TrainingPekerja trainingPekerja)
    {
        if (id != trainingPekerja.TrainingId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(trainingPekerja);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TrainingPekerjaExists(trainingPekerja.TrainingId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["PekerjaId"] = new SelectList(_context.Pekerjas, "PekerjaId", "Nama", trainingPekerja.PekerjaId);
        return View(trainingPekerja);
    }

    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();
        var trainingPekerja = await _context.TrainingPekerjas
            .Include(t => t.Pekerja)
            .FirstOrDefaultAsync(m => m.TrainingId == id);
        if (trainingPekerja == null) return NotFound();
        return View(trainingPekerja);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var trainingPekerja = await _context.TrainingPekerjas.FindAsync(id);
        if (trainingPekerja != null)
        {
            _context.TrainingPekerjas.Remove(trainingPekerja);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool TrainingPekerjaExists(Guid id)
    {
        return _context.TrainingPekerjas.Any(e => e.TrainingId == id);
    }
}
