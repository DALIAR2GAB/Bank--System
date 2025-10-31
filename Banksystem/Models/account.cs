using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Banksystem.Models
{
    [Index(nameof(customerId),IsUnique =true)]
    public class account
    {
        public int accountId { get; set; }

        [Required, MaxLength(20)]
        public string accountNumber { get; set; }
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Balance must be positive.")]
        public decimal balance { get; set; }
        public int customerId { get; set; } // Foreign Key
        public customer?  customers { get; set; } // Navigation property
    }
}





