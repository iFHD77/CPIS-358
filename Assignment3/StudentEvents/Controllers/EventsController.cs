
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentEvents.Models;
using StudentEvents.Data;
using Microsoft.AspNetCore.Authorization;

public class EventsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EventsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: EVENTS
    public async Task<IActionResult> Index()
    {
        return View(await _context.Event.ToListAsync());
    }

    // GET: Events/SearchForm
    public IActionResult SearchForm()
    {
        return View();
    }

    // POST: Events/ShowSearchFormResult
    public async Task<IActionResult> ShowSearchFormResult(string SearchEvent)
    {

        if (string.IsNullOrWhiteSpace(SearchEvent))
        {
            return RedirectToAction(nameof(SearchForm));
        }

        return _context.Event != null ?
            View("Index", await _context.Event
            .Where(j => j.Title.Contains(SearchEvent))
            .ToListAsync()) :
            Problem("Entity set 'ApplicationDbContext.Event' is null.");
    }

    // GET: EVENTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var eventItem = await _context.Event
            .FirstOrDefaultAsync(m => m.Id == id);
        if (eventItem == null)
        {
            return NotFound();
        }

        return View(eventItem);
    }

    // GET: EVENTS/Create
    [Authorize]
    public IActionResult Create()
    {
        return View();
    }

    // POST: EVENTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,Date,Location,Category,Description")] Event eventItem)
    {
        if (ModelState.IsValid)
        {
            _context.Add(eventItem);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(eventItem);
    }

    // GET: EVENTS/Edit/5
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var eventItem = await _context.Event.FindAsync(id);
        if (eventItem == null)
        {
            return NotFound();
        }
        return View(eventItem);
    }

    // POST: EVENTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Title,Date,Location,Category,Description")] Event eventItem)
    {
        if (id != eventItem.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(eventItem);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EventExists(eventItem.Id))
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
        return View(eventItem);
    }

    // GET: EVENTS/Delete/5
    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var eventItem = await _context.Event
            .FirstOrDefaultAsync(m => m.Id == id);
        if (eventItem == null)
        {
            return NotFound();
        }

        return View(eventItem);
    }

    // POST: EVENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var eventItem = await _context.Event.FindAsync(id);
        if (eventItem != null)
        {
            _context.Event.Remove(eventItem);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EventExists(int? id)
    {
        return _context.Event.Any(e => e.Id == id);
    }
}
