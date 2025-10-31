using System.ComponentModel.DataAnnotations;

namespace Banksystem.DTO
{
    public class banckcarddto
    {
        [Required, MaxLength(16)]
        public string bankcardCardNumber { get; set; }

        [Required]
        public DateTime bankcardExpiryDate { get; set; }

        public int customerId { get; set; }//forkey // Navigation property
    }
}
