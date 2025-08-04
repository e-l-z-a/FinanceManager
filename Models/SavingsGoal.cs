using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FinanceManagerMVC.Models
{
    public class SavingsGoal
    {
        public Guid id { get; set; }

        public Guid UserId { get; set; }
        public string GoalName { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; }
        public DateTime Deadline { get; set; }
        [BindNever]
        public User? User { get; set; }
    }
}
