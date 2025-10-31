using Banksystem.Models;
using System.ComponentModel.DataAnnotations;

namespace Banksystem.DTO
{
    public class branchdto2
    {

        [Required, MaxLength(100)]
        public string branchName { get; set; }

        [Required]
        public string branchLocation { get; set; }

        public List<customerdto4> customerdto4 { get; set; }
    }
}
