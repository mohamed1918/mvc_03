using System;
using System.ComponentModel.DataAnnotations;

namespace mvc_03.DataAccess.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = "";

        [Required, MaxLength(20)]
        public string Code { get; set; } = "";

        [MaxLength(200)]
        public string? Description { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date Of Creation")]
        public DateTime? DateOfCreation { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false;

        
        [MaxLength(50)]
        public string? CreatedBy { get; set; }

        [MaxLength(50)]
        public string? LastModifiedBy { get; set; }

        public DateTime? LastModifiedOn { get; set; }
    }
}
