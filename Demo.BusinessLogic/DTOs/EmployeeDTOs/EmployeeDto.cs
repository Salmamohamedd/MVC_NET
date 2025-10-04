using System.ComponentModel.DataAnnotations;

namespace Demo.BusinessLogic.DTOs.EmployeeDTOs
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int? Age { get; set; }
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string Gender { get; set; } // Enum in model
        [Display(Name = "Employee Type")]
        public string EmployeeType { get; set; } // Enum in model
        public string? Department { get; set; } // Department name
        [Display(Name = "Image")]
        public string? ImageName { get; set; }
    }
}
