using System.ComponentModel.DataAnnotations;

namespace FinanceManagerMVC.Models
{
    public class User
    {
        public Guid id { get; set; }
       
        [Required,EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }

        public ICollection<Income> Incomes { get; set; }
        public ICollection<Expense> Expenses { get; set; }
        public ICollection<SavingsGoal> SavingsGoals { get; set; }
    }
}
