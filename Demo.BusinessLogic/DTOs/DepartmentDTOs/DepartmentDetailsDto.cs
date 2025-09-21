using Demo.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.DTOs.DepartmentDTOs
{
    public class DepartmentDetailsDto
    {
        public int Id { get; set; }
        public int CreatedBy { get; set; } // User Id
        public DateOnly? CreatedOn { get; set; } // The date time when the entity was created
        public int ModifiedBy { get; set; } // User Id
        public DateOnly? ModifiedOn { get; set; } // The date time when the entity was modified
        public bool IsDeleted { get; set; } // Soft Delete
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }

        
    }
}
