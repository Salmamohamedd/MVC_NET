using Demo.DataAccess.Models.IdentityModule;
using Demo.Presentation.ViewModels.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Demo.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController(RoleManager<IdentityRole> _roleManager, IWebHostEnvironment _env,
        UserManager<ApplicationUser> _userManager) : Controller
    {
        #region Index
        // 1] Registration => UserManager
        // 2] Login => SignInManager
        // 3] Role Management => RoleManager
        // GetAllRoles => RoleIdentity => Mapping RoleViewModel
        [HttpGet]
        public IActionResult Index(string searchValue)
        {
            var rolesQuery = _roleManager.Roles.AsQueryable();
            if (!string.IsNullOrEmpty(searchValue))
                rolesQuery = rolesQuery.Where(r => r.Name.ToLower().Contains(searchValue.ToLower()));
            var roles = rolesQuery.Select(r => new RoleViewModel()
            {
                Id = r.Id,
                Name = r.Name
            }).ToList();
            
            return View(roles);
        }
        #endregion

        #region Details
        [HttpGet]
        public IActionResult Details(string? id)
        {
            if (id is null) return BadRequest();
            var role = _roleManager.FindByIdAsync(id).Result;
            if(role is null) return NotFound();
            return View(new RoleViewModel()
            {
                Id = role.Id,
                Name = role.Name
            });
        }
        #endregion

        #region Edit
        [HttpGet]
        public IActionResult Edit(string? id)
        {
            if(id is null) return BadRequest();
            var role = _roleManager.FindByIdAsync(id).Result;
            if(role is null) return NotFound();
            var users = _userManager.Users.ToList();
            return View(new RoleViewModel()
            {
                Id = role.Id,
                Name = role.Name,
                Users = users.Select(user => new UserRoleViewModel()
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    IsSelected = _userManager.IsInRoleAsync(user, role.Name).Result
                }).ToList()
            });
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Edit(string id, RoleViewModel roleViewModel)
        {
            if (!ModelState.IsValid) return View(roleViewModel);
            if(id != roleViewModel.Id) return BadRequest();
            string message = "";
            try
            {
                var role = _roleManager.FindByIdAsync(id).Result;
                if (role is null) return NotFound();
                role.Name = roleViewModel.Name;
                var result = _roleManager.UpdateAsync(role).Result;
                foreach (var userRole in roleViewModel.Users)
                {
                    var user = _userManager.FindByIdAsync(userRole.UserId).Result;
                    if (user is not null)
                    {
                        var res = new IdentityResult();
                        if (userRole.IsSelected && !_userManager.IsInRoleAsync(user, role.Name).Result)
                        {
                            res = _userManager.AddToRoleAsync(user, role.Name).Result;
                        }

                        else if (!userRole.IsSelected && _userManager.IsInRoleAsync(user, role.Name).Result)
                        {
                            res = _userManager.RemoveFromRoleAsync(user, role.Name).Result;
                        }

                        if (res.Succeeded)
                            return RedirectToAction(nameof(Index));
                        message = "role cannot be updated";
                    }
                }
                if (result.Succeeded)
                    return RedirectToAction(nameof(Index));
                else
                    message = "role cannot be updated";
            }
            catch (Exception ex)
            {
                message = _env.IsDevelopment() ? ex.Message : "error while updating role";

            }
            return View(roleViewModel);
        }
        #endregion

        #region Delete
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Delete(string id)
        {
            var role = _roleManager.FindByIdAsync(id).Result;
            if (role is null) return NotFound();
            string message = "";
            try
            {
                var result = _roleManager.DeleteAsync(role).Result;
                if (result.Succeeded)
                    return RedirectToAction(nameof(Index));
                else
                    message = "role cannot be deleted";
            }
            catch(Exception ex)
            {
                message = _env.IsDevelopment() ? ex.Message : "error while deleting the role";
            }
            ModelState.AddModelError("", message);
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create() => View();

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Create(RoleViewModel roleViewModel)
        {
            if(ModelState.IsValid)
            {
                var result = _roleManager.CreateAsync(new IdentityRole() { Name = roleViewModel.Name }).Result;
                // you need to create the id as it's not generated automtically => in RoleViewModel constructor
                if (result.Succeeded)
                    return RedirectToAction(nameof(Index));

            }
            ModelState.AddModelError("", "role cannot be created");
            return View(roleViewModel);
        }
        #endregion
    }
}
