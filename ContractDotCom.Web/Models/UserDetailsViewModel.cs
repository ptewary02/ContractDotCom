using System.ComponentModel.DataAnnotations;

namespace ContractDotCom.Web.Models
{
    /// <summary>
    /// MVC model for User_Details, with validations per spec (3.3).
    /// </summary>
    public class UserDetailsViewModel
    {
        public int User_ID { get; set; }

        [Required(ErrorMessage = "First name is mandatory.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "First name must contain only characters.")]
        [Display(Name = "First Name")]
        public string User_First_Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is mandatory.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Last name must contain only characters.")]
        [Display(Name = "Last Name")]
        public string User_Last_Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is mandatory.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [Display(Name = "Email")]
        public string User_Emaild { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is mandatory.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string User_Password { get; set; } = string.Empty;
    }

    /// <summary>Lightweight model for the login screen.</summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is mandatory.")]
        [EmailAddress]
        public string UEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is mandatory.")]
        [DataType(DataType.Password)]
        public string UPass { get; set; } = string.Empty;
    }
}
