using FinanceManagerMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FinanceManagerMVC.Controllers
{
    [Authorize]
    public class IncomesController : Controller
    {
        private readonly FinanceManagerContext _context;

        public IncomesController(FinanceManagerContext context)
        {
            _context = context;
        }

        // GET: Incomes
        public async Task<IActionResult> Index()
        {
            var userId = GetLoggedInUserId();
            var incomes = await _context.Incomes
                .Where(i => i.UserId == userId)
                .ToListAsync();
            return View(incomes);
        }

        // GET: Incomes/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
                return NotFound();

            var userId = GetLoggedInUserId();
            var income = await _context.Incomes
                .FirstOrDefaultAsync(m => m.id == id && m.UserId == userId);

            if (income == null)
                return NotFound();

            return View(income);
        }

        // GET: Incomes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Incomes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Income income)
        {
            if (ModelState.IsValid)
            {
                income.id = Guid.NewGuid();
                income.UserId = GetLoggedInUserId();
                _context.Add(income);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
           
            return View(income);
        }

        // GET: Incomes/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
                return NotFound();

            var userId = GetLoggedInUserId();
            var income = await _context.Incomes
                .FirstOrDefaultAsync(i => i.id == id && i.UserId == userId);

            if (income == null)
                return NotFound();

            return View(income);
        }

        // POST: Incomes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("id,Amount,Source,DateReceived,Notes")] Income income)
        {
            if (id != income.id)
                return NotFound();

            var existing = await _context.Incomes.FindAsync(id);
            if (existing == null || existing.UserId != GetLoggedInUserId())
                return Unauthorized();

            if (ModelState.IsValid)
            {
                try
                {
                    existing.Amount = income.Amount;
                    existing.Source = income.Source;
                    existing.DateReceived = income.DateReceived;
                    existing.Notes = income.Notes;

                    _context.Update(existing);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IncomeExists(income.id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(income);
        }

        // GET: Incomes/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
                return NotFound();

            var userId = GetLoggedInUserId();
            var income = await _context.Incomes
                .FirstOrDefaultAsync(m => m.id == id && m.UserId == userId);

            if (income == null)
                return NotFound();

            return View(income);
        }

        // POST: Incomes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var income = await _context.Incomes.FindAsync(id);
            if (income == null || income.UserId != GetLoggedInUserId())
                return Unauthorized();

            _context.Incomes.Remove(income);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool IncomeExists(Guid id)
        {
            return _context.Incomes.Any(e => e.id == id);
        }

        private Guid GetLoggedInUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userIdClaim))
            {
                throw new UnauthorizedAccessException("User is not authenticated");

               // RedirectToAction("Login", "User");
            }
            return Guid.Parse(userIdClaim);
        }
    }
}