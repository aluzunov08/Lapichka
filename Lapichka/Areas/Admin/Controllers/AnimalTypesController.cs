
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lapichka.Data.Entities;
using Lapichka.Data;

namespace Lapichka.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AnimalTypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AnimalTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ANIMALTYPES
        public async Task<IActionResult> Index()
        {
            return View(await _context.AnimalType.ToListAsync());
        }

        // GET: ANIMALTYPES/Details/5
        public async Task<IActionResult> Details(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var animaltype = await _context.AnimalType
                .FirstOrDefaultAsync(m => m.Id == id);
            if (animaltype == null)
            {
                return NotFound();
            }

            return View(animaltype);
        }

        // GET: ANIMALTYPES/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ANIMALTYPES/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name")] AnimalType animaltype)
        {
            if (ModelState.IsValid)
            {
                _context.Add(animaltype);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(animaltype);
        }

        // GET: ANIMALTYPES/Edit/5
        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var animaltype = await _context.AnimalType.FindAsync(id);
            if (animaltype == null)
            {
                return NotFound();
            }
            return View(animaltype);
        }

        // POST: ANIMALTYPES/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string? id, [Bind("Id,Name")] AnimalType animaltype)
        {
            if (id != animaltype.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(animaltype);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AnimalTypeExists(animaltype.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(animaltype);
        }

        // GET: ANIMALTYPES/Delete/5
        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var animaltype = await _context.AnimalType
                .FirstOrDefaultAsync(m => m.Id == id);
            if (animaltype == null)
            {
                return NotFound();
            }

            return View(animaltype);
        }

        // POST: ANIMALTYPES/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string? id)
        {
            var animaltype = await _context.AnimalType.FindAsync(id);
            if (animaltype != null)
            {
                _context.AnimalType.Remove(animaltype);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AnimalTypeExists(string? id)
        {
            return _context.AnimalType.Any(e => e.Id == id);
        }
    }

}
