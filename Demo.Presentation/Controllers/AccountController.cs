using Demo.BusinessLogic.Services.EmailSender;
using Demo.DataAccess.Models.IdentityModule;
using Demo.DataAccess.Models.Shared;
using Demo.Presentation.ViewModels.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Policy;

namespace Demo.Presentation.Controllers
{
    //[AllowAnonymous]
    // Account Controller inherit from controller => Account Controller is a controller ==> Inheritance
    // Account Controller Contain/Have UserManager and SignInManager ==> Composition, Aggregation
    public class AccountController(UserManager<ApplicationUser> _userManager,
        SignInManager<ApplicationUser> _signInManager, IEmailSender _emailSender) : Controller
    {
        // Register, SignIn, SignOut
        #region Register
        [HttpGet]
        public IActionResult Register() => View();
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel registerViewModel)
        {
            if (!ModelState.IsValid) return View(registerViewModel);
            var user = new ApplicationUser
            {
                UserName = registerViewModel.UserName,
                FirstName = registerViewModel.FirstName,
                LastName = registerViewModel.LastName,
                Email = registerViewModel.Email
            };
            var result = _userManager.CreateAsync(user, registerViewModel.Password).Result; // Result convert from Async to Sync
            if (result.Succeeded)
                return RedirectToAction("Login");
            else
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description); // global error
                return View(registerViewModel);
            }

        }
        #endregion

        #region Login
        // Get => return form
        [HttpGet]
        public IActionResult Login() => View();


        // Post => Submit form
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Login(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid) return View(loginViewModel);
            // 1] Find user by email
            // 2] check if user is not null
            // 3] check if password true or not
            // 4] SignIn
            // 5] check if account is not allowed or locked
            var user = _userManager.FindByEmailAsync(loginViewModel.Email).Result;
            if(user is not null)
            {
                var flag = _userManager.CheckPasswordAsync(user, loginViewModel.Password).Result;
                if (flag)
                {
                    // user with email exists and password is correct
                    var result = _signInManager.PasswordSignInAsync(user, loginViewModel.Password, loginViewModel.RememberMe, false).Result;
                    if (result.IsNotAllowed)
                        ModelState.AddModelError("", "your account is not allowed");
                    if(result.IsLockedOut)
                        ModelState.AddModelError("", "your account is locked");
                    if (result.Succeeded)
                        return RedirectToAction(nameof(HomeController.Index), "Home");

                }
            }
            ModelState.AddModelError("", "Invalid Login");
            return View(loginViewModel);


        }
        #endregion

        #region SignOut
        [Authorize]
        [HttpGet]
        public new IActionResult SignOut()
        {
            _signInManager.SignOutAsync().GetAwaiter().GetResult();
            return RedirectToAction(nameof(Login));
        }
        #endregion

        #region ForgotPassword
        [HttpGet]
        public IActionResult ForgetPassword() => View(); // return form with one input field [Email]

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult SendResetPasswordUrl(ForgetPasswordViewModel forgetPasswordViewModel)
        {
            if (ModelState.IsValid)
            {
                var user = _userManager.FindByEmailAsync(forgetPasswordViewModel.Email).Result;
                if(user is not null)
                {
                    // Email ==> To, Subject, Body
                    // UserDefined DataType => to string, subject string, body string
                    var token = _userManager.GeneratePasswordResetTokenAsync(user).Result;
                    var url = Url.Action("ResetPassword", "Account", new {email = user.Email, token = token}, Request.Scheme);
                    var email = new Email()
                    {
                        To = forgetPasswordViewModel.Email,
                        Subject = "Reset Your Password",
                        // BaseUrl/Account/ResetPassword?Email=Salma@gmail.com
                        Body = url// URL => Reset Password [Form] [New Password, ConfirmNewPassword]
                    };
                    // Send Email
                    _emailSender.SendEmail(email);
                    return RedirectToAction("CheckYourInbox");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid operation, please try again");
                }
            }
            return View(forgetPasswordViewModel);
        }
        [HttpGet]
        public IActionResult CheckYourInbox() => View();
        #endregion

        #region ResetPassword
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            TempData["email"] = email;
            TempData["token"] = token;
            return View();
            // pass email, token
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordViewModel resetPasswordViewModel)
        {
            if (ModelState.IsValid)
            {
                var email = TempData["email"] as string;
                var token = TempData["token"] as string;
                var user = _userManager.FindByEmailAsync(email).Result;
                if (user != null)
                {
                    var result = _userManager.ResetPasswordAsync(user, token, resetPasswordViewModel.NewPassword).Result;
                    if(result.Succeeded)
                        return RedirectToAction(nameof(Login));
                    
                }

            }
            ModelState.AddModelError("", "Invalid operation, please try again");
            return View(resetPasswordViewModel);
        }
        #endregion
    }
}
