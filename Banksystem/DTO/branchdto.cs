using System.ComponentModel.DataAnnotations;

namespace Banksystem.DTO
{
    public class branchdto
    {
        [Required, MaxLength(100)]
        public string branchName { get; set; }

        [Required]
        public string branchLocation { get; set; }
    }
}
