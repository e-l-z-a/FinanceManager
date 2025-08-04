using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceManagerMVC.Models
{
    public class Expense
    {
        public Guid id { get; set; }
        [BindNever]
        public Guid UserId { get; set; }
        [Required]
        public decimal Amount { get; set; }
        public DateTime DateSpent { get; set; }
        public string Description { get; set; }
        [BindNever]
        public User? User { get; set; }

        [Display(Name ="Category")]
      
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        [BindNever]
        public  Category? Category { get; set; }
    }
}
