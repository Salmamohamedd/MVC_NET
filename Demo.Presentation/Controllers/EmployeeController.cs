using Demo.BusinessLogic.DTOs.DepartmentDTOs;
using Demo.BusinessLogic.DTOs.EmployeeDTOs;
using Demo.BusinessLogic.Services.Classes;
using Demo.BusinessLogic.Services.EncryptionService;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Models.EmployeeModule;
using Demo.DataAccess.Models.Shared;
using Demo.Presentation.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    [Authorize]
    public class EmployeeController(IEmployeeService _employeeService, IWebHostEnvironment _env,
        ILogger<EmployeeController> _logger, IUrlProtectorService _protector) : Controller
    {
        // Master Action
        // BaseUrl/Employee/Index => send data from controller to view
        #region Index
        [HttpGet]
        public IActionResult Index(string? EmployeeSearchName)
        {
            var employees = _employeeService.GetAllEmployees(EmployeeSearchName);
            return View(employees);
        }
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create() // CLR action injection
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(EmployeeViewModel employeeViewModel)
        {
            if (ModelState.IsValid) 
            {
                try
                {
                    int result = _employeeService.CreateEmployee(new CreateEmployeeDto()
                    {
                        Name = employeeViewModel.Name,
                        Age = employeeViewModel.Age,
                        Address = employeeViewModel.Address,
                        IsActive = employeeViewModel.IsActive,
                        DepartmentId = employeeViewModel.DepartmentId,
                        Salary = employeeViewModel.Salary,
                        Email = employeeViewModel.Email,
                        EmployeeType = employeeViewModel.EmployeeType,
                        Gender = employeeViewModel.Gender,
                        PhoneNumber = employeeViewModel.PhoneNumber,
                        HiringDate = employeeViewModel.HiringDate,
                        Image = employeeViewModel.Image
                    });
                    if (result > 0)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Employee cannot be created");
                    }
                }
                catch (Exception ex)
                {
                    if (_env.IsDevelopment())
                    {
                        _logger.LogError($"Employee cannot be created because : {ex.Message}");
                    }
                    else
                    {
                        _logger.LogError($"Employee cannot be created because : {ex}");
                        return View("ErrorView");
                    }
                }
            }
            return View(employeeViewModel);
        }
        #endregion

        #region Details
        [HttpGet]
        public IActionResult Details(string? id)
        {
             if (string.IsNullOrEmpty(id))
                {
                    return BadRequest(); // 400
                }
            try
            {

                var decryptedId = _protector.Unprotect(id);
                var employee = _employeeService.GetEmployeeById(int.Parse(decryptedId));
                if (employee is null)
                {
                    return NotFound();
                }
                return View(employee);
            }
            catch (Exception ex)
            {

                return BadRequest();
            }
        }
        #endregion

        #region Edit
        [HttpGet]
        public IActionResult Edit(string? id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(); // 400
            }
            try
            {
                var decryptedId = _protector.Unprotect(id);
                var employee = _employeeService.GetEmployeeById(int.Parse(decryptedId));
                if (employee is null)
                {
                    return NotFound();
                }
                var employeeViewModel = new EmployeeViewModel() // DepartmentId
                {
                    Name = employee.Name,
                    Age = employee.Age,
                    Address = employee.Address,
                    Salary = employee.Salary,
                    IsActive = employee.IsActive,
                    Email = employee.Email,
                    PhoneNumber = employee.PhoneNumber,
                    HiringDate = employee.HiringDate,
                    Gender = Enum.Parse<Gender>(employee.Gender),
                    EmployeeType = Enum.Parse<EmployeeType>(employee.EmployeeType),
                    DepartmentId = employee.DepartmentId,
                };
                return View(employeeViewModel);
            }
            catch (Exception ex)
            {

                return BadRequest();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] string? id, EmployeeViewModel employeeViewModel)
        {
            if (!ModelState.IsValid) return View(employeeViewModel);

            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest(); // 400
                }
                var decryptedId = _protector.Unprotect(id);
                int result = _employeeService.UpdateEmployee(new UpdatedEmployeeDto()
                {
                    Id = int.Parse(decryptedId),
                    Name = employeeViewModel.Name,
                    Age = employeeViewModel.Age,
                    Address = employeeViewModel.Address,
                    Salary = employeeViewModel.Salary,
                    IsActive = employeeViewModel.IsActive,
                    Email = employeeViewModel.Email,
                    PhoneNumber = employeeViewModel.PhoneNumber,
                    HiringDate = employeeViewModel.HiringDate,
                    Gender = employeeViewModel.Gender,
                    EmployeeType = employeeViewModel.EmployeeType,
                    DepartmentId = employeeViewModel.DepartmentId,
                    Image = employeeViewModel.Image, // IFormFile
                });
                if (result > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Employee cannot be updated");
                }
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                {
                    _logger.LogError($"Employee cannot be updated because : {ex.Message}");
                }
                else
                {
                    _logger.LogError($"Employee cannot be updated because : {ex}");
                    return View("ErrorView");
                }
            }
            return View(employeeViewModel);
        }
        #endregion

        #region Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (id == 0) return BadRequest();
            try
            {
                bool isDeleted = _employeeService.DeleteEmployee(id);
                if (isDeleted)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Employee cannot be deleted");
                }
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                {
                    _logger.LogError($"Employee cannot be deleted because : {ex.Message}");
                }
                else
                {
                    _logger.LogError($"Employee cannot be deleted because : {ex}");
                    return View("ErrorView");
                }
            }
            return RedirectToAction(nameof(Delete), new {id});
        }
        #endregion
    }
}
