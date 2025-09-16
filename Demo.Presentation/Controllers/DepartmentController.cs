using Demo.BusinessLogic.DTOs;
using Demo.BusinessLogic.Services.Classes;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.Presentation.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    public class DepartmentController(IDepartmentService _departmentService,
        IWebHostEnvironment _env, ILogger<DepartmentController> _logger) : Controller
    {
        // BaseUrl / Department / Index
        #region Index
        [HttpGet]
        public IActionResult Index()
        {
            var departments = _departmentService.GetAllDepartments();
            return View(departments);
        }
        #endregion

        #region Create
        // Return view [Form]
        [HttpGet]
        public IActionResult Create()
        {
            return View(); // same name as action [Create]
        } 
        [HttpPost]
        public IActionResult Create(CreateDepartmentDto departmentDto)
        {
            if (ModelState.IsValid) // server side validation
            {
                try
                {
                    int result = _departmentService.AddDepartment(departmentDto);
                    if (result > 0)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Department cannot be created");
                    }
                }
                catch (Exception ex)
                {
                    if (_env.IsDevelopment())
                    {
                        _logger.LogError($"Department cannot be created because : {ex.Message}");
                    }
                    else
                    {
                        _logger.LogError($"Department cannot be created because : {ex}");
                        return View("ErrorView");
                    }
                }
            }
            return View(departmentDto);
        }
        #endregion

        #region Details
        [HttpGet]
        public IActionResult Details(int? id)
        {
            if(!id.HasValue)
            {
                return BadRequest(); // 400
            }
            var department = _departmentService.GetDepartmentById(id.Value);
            if (department is null)
            {
                return NotFound(); // 404
            }
            return View(department);
        }
        #endregion

        
    }
}
