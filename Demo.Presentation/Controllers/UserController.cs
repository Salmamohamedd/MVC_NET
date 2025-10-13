using Demo.DataAccess.Models.IdentityModule;
using Demo.Presentation.ViewModels.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController(UserManager<ApplicationUser> _userManager, IWebHostEnvironment _env) : Controller
    {
        // Services -> Services [UserManager]
        // Index, Details, Edit, Delete, [Create => user registered]
        #region Index
        [HttpGet]
        public IActionResult Index(string searchValue)
        {
            // service to get all users
            var usersQuery = _userManager.Users.AsQueryable();
            if (!string.IsNullOrEmpty(searchValue))
                usersQuery = usersQuery.Where(u => u.Email.ToLower().Contains(searchValue.ToLower()));
            var users = usersQuery.Select(u => new UserViewModel()
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                // roles
            }).ToList();
            foreach(var user in users)
            {
                // Handle roles for each user
                user.Roles = _userManager.GetRolesAsync(_userManager.FindByIdAsync(user.Id).Result).Result;
            }
            return View(users);
        }
        #endregion

        #region Details
        [HttpGet] // BaseUrl/User/Details/{id}
        public IActionResult Details(string? id)
        {
            if(id is null) return BadRequest();
            var user = _userManager.FindByIdAsync(id).Result;
            if(user is null) return NotFound();
            // ApplicationUser => UserViewModel
            var userVM = new UserViewModel()
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = _userManager.GetRolesAsync(user).Result
            };
            return View(userVM);
        }
        #endregion

        #region Edit
        [HttpGet] // BaseUrl/User/Edit/{id}
        public IActionResult Edit(string? id)
        {
            if (id is null) return BadRequest();
            var user = _userManager.FindByIdAsync(id).Result;
            if (user is null) return NotFound();
            return View(new UserViewModel()
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = _userManager.GetRolesAsync(user).Result
            });
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Edit(UserViewModel userViewModel, string id)
        {
            if (!ModelState.IsValid) return View(userViewModel);
            if (userViewModel.Id != id) return BadRequest();
            string message = "";
            try
            {
                var user = _userManager.FindByIdAsync(id).Result;
                if(user is null) return NotFound();
                user.FirstName = userViewModel.FirstName;
                user.LastName = userViewModel.LastName;
                user.Email = userViewModel.Email;
                var result = _userManager.UpdateAsync(user).Result;
                if (result.Succeeded)
                    return RedirectToAction(nameof(Index));
                else
                    message = "User cannot be updated";
            }
            catch(Exception ex)
            {
                message = _env.IsDevelopment() ? ex.Message : "User cannot be updated bacause problem happened";
            }
            ModelState.AddModelError("", message);
            return View(userViewModel);
        }
        #endregion

        #region Delete
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Delete(string id)
        {
            var user = _userManager.FindByIdAsync(id).Result;
            if (user is null) return NotFound();
            string message = "";
            try
            {
                var result = _userManager.DeleteAsync(user).Result;
                if (result.Succeeded)
                    return RedirectToAction(nameof(Index));
                else
                    message = "User cannot be deleted";
            }
            catch(Exception ex)
            {
                message = _env.IsDevelopment() ? ex.Message : "An error happened when deleting the user";
            }
            ModelState.AddModelError("", message);
            return RedirectToAction(nameof(Index));
        }
        #endregion

    }
}
