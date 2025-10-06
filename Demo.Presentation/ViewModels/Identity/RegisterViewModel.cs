using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.ComponentModel.DataAnnotations;

namespace Demo.Presentation.ViewModels.Identity
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "User Name cannot be null")]
        [MaxLength(50)]
        public string UserName { get; set; }
        [Required(ErrorMessage = "First Name cannot be null")]
        [MaxLength(50)]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Last Name cannot be null")]
        [MaxLength(50)]
        public string LastName { get; set; }
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
        public bool IsAgreed { get; set; }
    }
}
