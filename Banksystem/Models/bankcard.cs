using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Banksystem.Models
{
    [Index(nameof(customerId), IsUnique = true)]

    public class bankcard
    {

        [Key]
        public int bankcardId { get; set; }

        [Required, MaxLength(16)]
        public string bankcardCardNumber { get; set; }

        [Required]
        public DateTime bankcardExpiryDate { get; set; }
        public int customerId { get; set; } //forkey // Navigation property

        public customer? customers { get; set; } // Navigation property
    }
}


/*Id: int (Primary Key)
CardNumber: string (Required, max length: 16)
ExpiryDate: DateTime (Required)
CustomerId: int (Foreign Key)
*/