using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinanceManagerMVC.Models;
using Microsoft.AspNetCore.Authorization;

namespace FinanceManagerMVC.Controllers
{
    [Authorize]
    public class SavingsGoalsController : Controller
    {
        private readonly FinanceManagerContext _context;

        public SavingsGoalsController(FinanceManagerContext context)
        {
            _context = context;
        }

        private Guid GetLoggedInUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                RedirectToAction("Login", "User");
            }
            return Guid.Parse(userIdClaim);
        }

        // GET: SavingsGoals
        public async Task<IActionResult> Index()
        {
            var userId = GetLoggedInUserId();
            var goals = await _context.SavingsGoals
                .Include(s => s.User)
                .Where(s => s.UserId == userId)
                .ToListAsync();

            return View(goals);
        }

        // GET: SavingsGoals/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();

            var userId = GetLoggedInUserId();

            var savingsGoal = await _context.SavingsGoals
                .Include(s => s.User)
                .FirstOrDefaultAsync(m => m.id == id && m.UserId == userId);

            if (savingsGoal == null) return NotFound();

            return View(savingsGoal);
        }

        // GET: SavingsGoals/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SavingsGoals/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("GoalName,TargetAmount,CurrentAmount,Deadline")] SavingsGoal savingsGoal)
        {
            if (ModelState.IsValid)
            {
                savingsGoal.id = Guid.NewGuid();
                savingsGoal.UserId = GetLoggedInUserId();
                _context.Add(savingsGoal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(savingsGoal);
        }

        // GET: SavingsGoals/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();

            var userId = GetLoggedInUserId();
            var savingsGoal = await _context.SavingsGoals
                .FirstOrDefaultAsync(s => s.id == id && s.UserId == userId);

            if (savingsGoal == null) return NotFound();

            return View(savingsGoal);
        }

        // POST: SavingsGoals/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("id,GoalName,TargetAmount,CurrentAmount,Deadline")] SavingsGoal savingsGoal)
        {
            if (id != savingsGoal.id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existingGoal = await _context.SavingsGoals.FindAsync(id);
                    if (existingGoal == null || existingGoal.UserId != GetLoggedInUserId())
                        return NotFound();

                    existingGoal.GoalName = savingsGoal.GoalName;
                    existingGoal.TargetAmount = savingsGoal.TargetAmount;
                    existingGoal.CurrentAmount = savingsGoal.CurrentAmount;
                    existingGoal.Deadline = savingsGoal.Deadline;

                    _context.Update(existingGoal);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SavingsGoalExists(savingsGoal.id)) return NotFound();
                    else throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(savingsGoal);
        }

        // GET: SavingsGoals/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();

            var userId = GetLoggedInUserId();

            var savingsGoal = await _context.SavingsGoals
                .FirstOrDefaultAsync(m => m.id == id && m.UserId == userId);

            if (savingsGoal == null) return NotFound();

            return View(savingsGoal);
        }

        // POST: SavingsGoals/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var goal = await _context.SavingsGoals.FindAsync(id);
            if (goal == null || goal.UserId != GetLoggedInUserId())
                return NotFound();

            _context.SavingsGoals.Remove(goal);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SavingsGoalExists(Guid id)
        {
            return _context.SavingsGoals.Any(e => e.id == id);
        }

        // Optional: Progress chart or summary for logged-in user
        public async Task<IActionResult> Progress()
        {
            var userId = GetLoggedInUserId();

            var goals = await _context.SavingsGoals
                .Where(s => s.UserId == userId)
                .ToListAsync();

            return View(goals);
        }
    }
}