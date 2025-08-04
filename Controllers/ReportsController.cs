//sing FinanceManagerMVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System;

namespace FinanceManagerMVC.Controllers
{
    public class ReportsController : Controller
    {
        private readonly FinanceManagerContext _context;

        public ReportsController(FinanceManagerContext context)
        {
            _context = context;
        }

        private Guid GetLoggedInUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.Parse(userIdString); // throws if null — you can handle with TryParse if needed
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetLoggedInUserId();

            var monthlyIncome = await _context.Incomes
                .Where(i => i.UserId == userId) // ✅ filter by user
                .GroupBy(i => new { i.DateReceived.Year, i.DateReceived.Month })
                .Select(g => new
                {
                    Month = $"{g.Key.Month}/{g.Key.Year}",
                    Total = g.Sum(i => i.Amount)
                }).ToListAsync();

            var monthlyExpenses = await _context.Expenses
                .Where(e => e.UserId == userId) // ✅ filter by user
                .GroupBy(e => new { e.DateSpent.Year, e.DateSpent.Month })
                .Select(g => new
                {
                    Month = $"{g.Key.Month}/{g.Key.Year}",
                    Total = g.Sum(e => e.Amount)
                }).ToListAsync();

            var expensesByCategory = await _context.Expenses
                .Where(e => e.UserId == userId) // ✅ filter by user
                .Include(e => e.Category)
                .GroupBy(e => e.Category.Name)
                .Select(g => new
                {
                    Category = g.Key,
                    Total = g.Sum(e => e.Amount)
                }).ToListAsync();

            ViewBag.MonthlyIncome = monthlyIncome;
            ViewBag.MonthlyExpenses = monthlyExpenses;
            ViewBag.ExpensesByCategory = expensesByCategory;

            return View();
        }
    }
}