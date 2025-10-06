using Demo.DataAccess.Models.IdentityModule;
using Demo.Presentation.ViewModels.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    public class UserController(UserManager<ApplicationUser> _userManager) : Controller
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
                usersQuery.Where(u => u.Email.ToLower().Contains(searchValue.ToLower()));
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
    }
}
