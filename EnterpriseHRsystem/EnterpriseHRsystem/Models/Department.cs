using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace EnterpriseHRsystem.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100)]
        [Display(Name = "Department Name")]
        public string DepartmentName { get; set; }

        [StringLength(20)]
        [Display(Name = "Department Code")]
        public string DepartmentCode { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        public bool IsActive { get; set; } = true;

        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ValidateNever]                        
        public virtual ICollection<Employee> Employees { get; set; }
    }
}