using System.ComponentModel.DataAnnotations;

namespace Banksystem.DTO
{
    public class customerdto
    {
       
        [Required, MaxLength(100)]
        public string customerName { get; set; }
        [Required, EmailAddress]
        public string customerEmail { get; set; }

        public string? customerPhoneNumber { get; set; }
    }
}
