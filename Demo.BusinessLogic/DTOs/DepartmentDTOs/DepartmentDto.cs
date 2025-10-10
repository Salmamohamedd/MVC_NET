using System.ComponentModel.DataAnnotations;

namespace Demo.BusinessLogic.DTOs.DepartmentDTOs
{
    public class DepartmentDto
    {
        public int DeptId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        [Display(Name = "Date of Creation")]
        public DateOnly DateOfCreation { get; set; }
    }
}
