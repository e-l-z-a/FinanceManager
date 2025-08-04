using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
namespace FinanceManagerMVC.Models
{
    public class Income
    {
        public Guid id { get; set; }
        [BindNever]
        public Guid UserId { get; set; }
        [Required]
        public decimal Amount { get; set; }
        public string Source { get; set; }
        public DateTime DateReceived { get; set; }
        public string Notes { get; set; }
        [BindNever]
        public User? User { get; set; }
    }
}
