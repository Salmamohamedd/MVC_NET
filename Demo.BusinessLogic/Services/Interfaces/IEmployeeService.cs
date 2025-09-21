using Demo.BusinessLogic.DTOs.EmployeeDTOs;

namespace Demo.BusinessLogic.Services.Interfaces
{
    internal interface IEmployeeService
    {
        // GET ALL
        IEnumerable<EmployeeDto> GetAllEmployee(bool withTracking = false);
        // GET BY ID
        EmployeeDetailsDto? GetEmployeeById(int id);
        // CREATE EMPLOYEE
        int CreateEmployee(CreateEmployeeDto employeeDto);
        // UPDATE EMPLOYEE
        int UpdateEmployee(UpdatedEmployeeDto employeeDto);
        // DELETE EMPLOYEE
        int DeleteEmployee(int id);

    }
}
