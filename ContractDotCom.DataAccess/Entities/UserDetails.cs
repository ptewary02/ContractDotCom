using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContractDotCom.DataAccess.Entities
{
    /// <summary>
    /// Maps to dbo.User_Details table.
    /// </summary>
    [Table("User_Details")]
    public class UserDetails
    {
        [Key]
        public int User_ID { get; set; }

        [Required]
        [MaxLength(50)]
        public string User_First_Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string User_Last_Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string User_Emaild { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string User_Password { get; set; } = string.Empty;
    }
}
