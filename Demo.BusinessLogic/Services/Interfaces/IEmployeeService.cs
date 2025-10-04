using Demo.BusinessLogic.DTOs.EmployeeDTOs;

namespace Demo.BusinessLogic.Services.Interfaces
{
    public interface IEmployeeService
    {
        // GET ALL
        IEnumerable<EmployeeDto> GetAllEmployees(string? EmployeeSearchName, bool withTracking = false);
        // GET BY ID
        EmployeeDetailsDto? GetEmployeeById(int id);
        // CREATE EMPLOYEE
        int CreateEmployee(CreateEmployeeDto employeeDto);
        // UPDATE EMPLOYEE
        int UpdateEmployee(UpdatedEmployeeDto employeeDto);
        // DELETE EMPLOYEE
        bool DeleteEmployee(int id);

    }
}
