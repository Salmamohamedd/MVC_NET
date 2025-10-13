using Demo.BusinessLogic.DTOs.DepartmentDTOs;
using Demo.BusinessLogic.DTOs.EmployeeDTOs;
using Demo.BusinessLogic.Factories;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Data.Repositories.Interfaces;
using Demo.DataAccess.Models.DepartmentModule;
using Demo.DataAccess.Models.EmployeeModule;

namespace Demo.BusinessLogic.Services.Classes
{
    public class DepartmentService(IUnitOfWork _unitOfWork) : IDepartmentService
    {

        // GET ALL => Id, Code, Name, Description, CreatedOn [Date Part only]
        public IEnumerable<DepartmentDto> GetAllDepartments(string? DepartmentSearchName, bool withTracking = false)
        {
            IEnumerable<Department> departments;
            if (!String.IsNullOrEmpty(DepartmentSearchName))
            {
                departments = _unitOfWork.DepartmentRepository.GetAll(e => e.Name.ToLower().Contains(DepartmentSearchName.ToLower()));
            }
            else
            {
                departments = _unitOfWork.DepartmentRepository.GetAll(withTracking);
            }

            // Map Department to DepartmentDto
            return departments.Select(d => d.ToDepartmentDto());
        }

        // GET BY ID
        public DepartmentDetailsDto? GetDepartmentById(int id)
        {
            var department = _unitOfWork.DepartmentRepository.GetById(id);

            return department is null ? null : department.ToDepartmentDetailsDto();
            
        }

        // ADD
        public int AddDepartment(CreateDepartmentDto departmentDto)
        {
            // need a new extension method to convert CreateDepartmentDto to Department
            _unitOfWork.DepartmentRepository.Add(departmentDto.ToEntity());
            return _unitOfWork.SaveChanges();

        }

        // UPDATE
        public int UpdateDepartment(UpdateDepartmentDto departmentDto)
        {
            _unitOfWork.DepartmentRepository.Update(departmentDto.ToEntity());
            return _unitOfWork.SaveChanges();
        }

        // DELETE
        public bool DeleteDepartment(int id)
        {
            var department = _unitOfWork.DepartmentRepository.GetById(id);
            if (department is null) return false;
            _unitOfWork.DepartmentRepository.Remove(department);
            int numOfRows = _unitOfWork.SaveChanges();
            return numOfRows > 0;
        }
    }
}
