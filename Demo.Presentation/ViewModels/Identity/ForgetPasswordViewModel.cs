using System.ComponentModel.DataAnnotations;

namespace Demo.Presentation.ViewModels.Identity
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage ="Email Cannot be Empty!")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
    }
}
