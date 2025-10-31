using System.ComponentModel.DataAnnotations;

namespace Banksystem.Models
{
    public class customer
    {
        [Key]

        public int customerId { get; set; }
        [Required, MaxLength(100)]
        public string customerName { get; set; }
        [Required, EmailAddress]
        public string customerEmail { get; set; }

        public string? customerPhoneNumber { get; set; }

        public List<branch> branchs { get; set; }

       public List<account> accounts { get; set; }

        public bankcard bankcards { get; set; }

    }
}
