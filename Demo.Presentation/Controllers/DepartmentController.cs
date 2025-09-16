using Demo.BusinessLogic.Services.Classes;
using Demo.BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    public class DepartmentController(IDepartmentService _departmentService) : Controller
    {
        // BaseUrl / Department / Index
        public IActionResult Index()
        {
            var departments  = _departmentService.GetAllDepartments();
            return View(departments);
        }
    }
}
