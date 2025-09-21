using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Data.Repositories.Classes;
using Demo.DataAccess.Data.Repositories.Interfaces;
using Demo.BusinessLogic.Factories;
using Microsoft.Identity.Client;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.BusinessLogic.DTOs.DepartmentDTOs;

namespace Demo.BusinessLogic.Services.Classes
{
    public class DepartmentService(IDepartmentRepository _departmentRepository) : IDepartmentService
    {

        // GET ALL => Id, Code, Name, Description, CreatedOn [Date Part only]
        public IEnumerable<DepartmentDto> GetAllDepartments()
        {
            // Get all departments from repository
            var departments = _departmentRepository.GetAll(withTracking: false);
            // Map Department to DepartmentDto
            return departments.Select(d => d.ToDepartmentDto());
        }

        // GET BY ID
        public DepartmentDetailsDto? GetDepartmentById(int id)
        {
            var department = _departmentRepository.GetById(id);
            //if (department == null) return null;

            // Mapping Types :-
            // Auto Mapping [Using Libraries => AutoMapper, Mapster]
            // Extension Method mapping
            return department is null ? null : department.ToDepartmentDetailsDto();
            // Constructor Mapping


            // Manual Mapping
            //return new DepartmentDetailsDto()
            //{
            //    Id = department.Id,
            //    Code = department.Code,
            //    Name = department.Name,
            //    Description = department.Description,
            //    CreatedBy = department.CreatedBy,
            //    ModifiedBy = department.ModifiedBy,
            //    IsDeleted = department.IsDeleted,
            //    CreatedOn = department.CreatedOn.HasValue ? DateOnly.FromDateTime(department.CreatedOn.Value) : default,
            //    ModifiedOn = department.ModifiedOn.HasValue ? DateOnly.FromDateTime(department.ModifiedOn.Value) : default
            //};
        }

        // ADD
        public int AddDepartment(CreateDepartmentDto departmentDto)
        {
            // need a new extension method to convert CreateDepartmentDto to Department
            return _departmentRepository.Add(departmentDto.ToEntity());


        }

        // UPDATE
        public int UpdateDepartment(UpdateDepartmentDto departmentDto)
        {
            return _departmentRepository.Update(departmentDto.ToEntity());
        }

        // DELETE
        public bool DeleteDepartment(int id)
        {
            var department = _departmentRepository.GetById(id);
            if (department is null) return false;
            int numOfRows = _departmentRepository.Remove(department);
            return numOfRows > 0;
        }
    }
}
