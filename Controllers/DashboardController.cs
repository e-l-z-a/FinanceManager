using FinanceManagerMVC.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using FinanceManagerMVC.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceManager.Controllers
{


    public class DashboardController : Controller
    {
        private readonly FinanceManagerContext _context;
        public DashboardController(FinanceManagerContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            var user = await _context.Users
                .Include(u => u.Incomes)
                .Include(u => u.Expenses)
                .Include(u => u.SavingsGoals).FirstOrDefaultAsync(u => u.Email == userEmail);

                ViewBag.UserEmail = userEmail;
            var totalIncome =  user.Incomes.Sum(i => (decimal?)i.Amount) ?? 0;
            var totalExpense =  user.Expenses.Sum(e => (decimal?)e.Amount) ?? 0;
            var totalSavingsGoal =  user.SavingsGoals.Sum(s => (decimal?)s.TargetAmount) ?? 0;

            var balance = totalIncome - totalExpense;

            var categoryData= await _context.Expenses.Include(e=>e.Category).GroupBy(e=>e.Category.Name).Select(g=> new CategoryExpenseViewModel
            {
                Category=g.Key,
                Total=g.Sum(e=>e.Amount)
            }).ToListAsync();

            ViewBag.CategoryData = categoryData;

            var model = new DashboardViewModel
            {
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                TotalSavingsGoal = totalSavingsGoal,
                Balance = balance
            };

            return View(model);
        }

    }

}