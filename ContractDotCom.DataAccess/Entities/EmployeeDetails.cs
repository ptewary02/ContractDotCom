using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContractDotCom.DataAccess.Entities
{
    /// <summary>
    /// Maps to dbo.Employee_Details table.
    /// </summary>
    [Table("Employee_Details")]
    public class EmployeeDetails
    {
        [Key]
        public int Employee_ID { get; set; }

        [Required]
        [MaxLength(50)]
        public string Employee_Full_Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Employee_Address { get; set; } = string.Empty;

        [Required]
        [MaxLength(13)]
        public string Employee_Phone { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Employee_Company { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime Employee_Join_Date { get; set; }

        [Required]
        [Column(TypeName = "numeric(4,2)")]
        public decimal Employee_Experience { get; set; }

        [Required]
        [MaxLength(20)]
        public string Employee_Career_Level { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Employee_Skill { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime Off_Shore_Start_Date { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Off_Shore_End_Date { get; set; }
    }
}
