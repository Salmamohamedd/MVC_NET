using Demo.BusinessLogic.DTOs;
using Demo.BusinessLogic.DTOs.DepartmentDTOs;
using Demo.BusinessLogic.Services.Classes;
using Demo.BusinessLogic.Services.EncryptionService;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.Presentation.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    //[AllowAnonymous]
    [Authorize] // anyone that's authenticated is autorized
    public class DepartmentController(IDepartmentService _departmentService,
        IWebHostEnvironment _env, ILogger<DepartmentController> _logger, IUrlProtectorService _protector) : Controller
    {
        // BaseUrl / Department / Index
        #region Index
        // ViewData & ViewBag are called ViewStorage => Deal with the same storage
        // Extra info [Extra data]
        // you can send data from
        // 1] controller => view
        // 2] view => partial view
        // 1] view => Layout
        // ViewData [Safe] => compile time => .NET 3.5
        // ViewBag [Unsafe] => runtime => .NET 4.0 => dynamic
        [HttpGet]
        public IActionResult Index(string? departmentSearchName)
        {
            //ViewData["Message"] = "Hello from view data"; // key is string and value is object
            //ViewBag.Message01 = "Hello from view bag";

            ViewData["Message"] = new DepartmentDto()
            {
                Name = "Test"
            };
            ViewBag.Message = new DepartmentDto()
            {
                Name = "Test"
            };
            var departments = _departmentService.GetAllDepartments(departmentSearchName);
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
        [ValidateAntiForgeryToken]
        public IActionResult Create(DepartmentViewModel departmentViewModel)
        {
            if (ModelState.IsValid) // server side validation
            {
                try
                {
                    int result = _departmentService.AddDepartment(new CreateDepartmentDto()
                    {
                        Code = departmentViewModel.Code,
                        Description = departmentViewModel.Description,
                        DateOfCreation = departmentViewModel.CreatedOn,
                        Name = departmentViewModel.Name
                    });
                    string message;
                    if (result > 0)
                        message = "Department created successfully";
                    else
                        message = "Department cannot be created";
                    TempData["Message"] = message;
                    return RedirectToAction(nameof(Index));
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
            return View(departmentViewModel);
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
                var department = _departmentService.GetDepartmentById(int.Parse(decryptedId));
                if (department is null)
                {
                    return NotFound(); // 404
                }
                return View(department);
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
                var department = _departmentService.GetDepartmentById(int.Parse(decryptedId));
                if (department is null)
                {
                    return NotFound(); // 404
                }
                var departmentVM = new DepartmentViewModel
                {
                    Code = department.Code,
                    Name = department.Name,
                    Description = department.Description,
                    CreatedOn = department.CreatedOn.HasValue ? department.CreatedOn.Value : default
                };
                return View(departmentVM);
            }
            catch (Exception ex)
            {

                return BadRequest();
            }
            //return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Edit([FromRoute] string? id, DepartmentViewModel departmentVM)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (string.IsNullOrEmpty(id))
                    {
                        return BadRequest(); // 400
                    }
                    var decryptedId = _protector.Unprotect(id);
                    var updatedDeptDto = new UpdateDepartmentDto()
                    {
                        Id = int.Parse(decryptedId),
                        Code = departmentVM.Code,
                        Description = departmentVM.Description,
                        Name = departmentVM.Name,
                        DateOfCreation = departmentVM.CreatedOn
                    };
                    int result = _departmentService.UpdateDepartment(updatedDeptDto);
                    if (result > 0)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                        ModelState.AddModelError(string.Empty, "Department cannot be updated");
                }
                catch (Exception ex)
                {
                    if (_env.IsDevelopment())
                    {
                        _logger.LogError($"Department cannot be updated because : {ex.Message}");
                    }
                    else
                    {
                        _logger.LogError($"Department cannot be updated because : {ex}");
                        return View("Error", ex);
                    }
                }
            }
            return View(departmentVM);

        }
        #endregion

        #region Delete
        // Get => render the view
        //[HttpGet]
        //public IActionResult Delete(int? id)
        //{
        //    if (id is null) return BadRequest();
        //    var department = _departmentService.GetDepartmentById(id.Value);
        //    if (department is null) return NotFound();
        //    return View(department);
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if(id == 0) return BadRequest();
            try
            {
                bool isDeleted = _departmentService.DeleteDepartment(id);
                if (isDeleted)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Department cannot be deleted");
                }
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                {
                    _logger.LogError($"Department cannot be deleted because : {ex.Message}");
                }
                else
                {
                    _logger.LogError($"Department cannot be deleted because : {ex}");
                    return View("ErrorView");
                }
            }
            return RedirectToAction(nameof(Delete), new { id }); 
            // this will redirect to the action delete with method post
            // and send the id as it's required (to not get bad request)

        }
        #endregion


    }
}
