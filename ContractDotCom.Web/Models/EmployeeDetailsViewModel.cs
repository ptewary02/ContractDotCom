using System.ComponentModel.DataAnnotations;

namespace ContractDotCom.Web.Models
{
    /// <summary>
    /// MVC model for Employee_Details, with validations per spec (3.3).
    /// </summary>
    public class EmployeeDetailsViewModel
    {
        public int Employee_ID { get; set; }

        [Required(ErrorMessage = "Full name is mandatory.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Full name must contain only characters.")]
        [Display(Name = "Full Name")]
        public string Employee_Full_Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is mandatory.")]
        [Display(Name = "Address")]
        public string Employee_Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is mandatory.")]
        [Phone(ErrorMessage = "Enter a valid phone number.")]
        [Display(Name = "Phone")]
        public string Employee_Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Company is mandatory.")]
        [Display(Name = "Company")]
        public string Employee_Company { get; set; } = string.Empty;

        [Required(ErrorMessage = "Join date is mandatory.")]
        [DataType(DataType.Date)]
        [Display(Name = "Join Date")]
        public DateTime Employee_Join_Date { get; set; }

        [Required(ErrorMessage = "Experience is mandatory.")]
        [Range(1, 50, ErrorMessage = "Experience must be at least 1 year.")]
        [Display(Name = "Experience (Years)")]
        public decimal Employee_Experience { get; set; }

        [Required(ErrorMessage = "Career level is mandatory.")]
        [Display(Name = "Career Level")]
        public string Employee_Career_Level { get; set; } = string.Empty;

        [Required(ErrorMessage = "Skill is mandatory.")]
        [Display(Name = "Skill")]
        public string Employee_Skill { get; set; } = string.Empty;

        [Required(ErrorMessage = "Off-shore start date is mandatory.")]
        [DataType(DataType.Date)]
        [Display(Name = "Off-Shore Start Date")]
        public DateTime Off_Shore_Start_Date { get; set; }

        [Required(ErrorMessage = "Off-shore end date is mandatory.")]
        [DataType(DataType.Date)]
        [Display(Name = "Off-Shore End Date")]
        public DateTime Off_Shore_End_Date { get; set; }
    }

    /// <summary>Model for the "search by name / company" bar on the employee list screen.</summary>
    public class EmployeeSearchViewModel
    {
        public string? SearchName { get; set; }
        public string? SearchCompany { get; set; }
        public List<EmployeeDetailsViewModel> Results { get; set; } = new();
    }
}
