using Banksystem.Models;
using System.ComponentModel.DataAnnotations;

namespace Banksystem.DTO
{
    public class customerdto2
    {
        [Required, MaxLength(100)]
        public string customerName { get; set; }
        [Required, EmailAddress]
        public string customerEmail { get; set; }

        public string? customerPhoneNumber { get; set; }

        public List<branchdto> branchs { get; set; }

        public List<acountdto> accounts { get; set; }

        public banckcarddto bankcards { get; set; }
    }
}
