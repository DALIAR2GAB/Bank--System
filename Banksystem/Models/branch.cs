using System.ComponentModel.DataAnnotations;

namespace Banksystem.Models
{
    public class branch
    {
        [Key]
        public int branchId { get; set; }

        [Required, MaxLength(100)]
        public string branchName { get; set; }

        [Required]
        public string branchLocation { get; set; }

        public List<customer> customers { get; set; }
    }
}


/*
 Id: int (Primary Key)
Name: string (Required, max length: 100)
Location: string (Required)
*/