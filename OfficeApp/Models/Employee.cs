using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OfficeApp.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [DataType(DataType.Text)]
        [Display(Name = "First Name")]
        [MaxLength(10, ErrorMessage = "Length exceded")]
        [MinLength(5, ErrorMessage = "Required length 5 must be fulfilled")]
        [Required(ErrorMessage = "Employee first name is required.")]
        public string FirstName { get; set; }

        [DataType(DataType.Text)]
        [Display(Name = "Last Name")]
        [MaxLength(10, ErrorMessage = "Length exceded")]
        [MinLength(5, ErrorMessage = "Required length 5 must be fulfilled")]
        [Required(ErrorMessage = "Employee last name is required.")]
        public string LastName { get; set; }

        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email")]
        [Required(ErrorMessage = "Employee email is required.")]
        public string Email { get; set; } = string.Empty;

        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Contact")]
        [Length(10, 10, ErrorMessage = "Contact number has to be exactly of 10 digits.")]
        [Required(ErrorMessage = "Employee contact number is required.")]
        public string Contact { get; set; }

        [Display(Name = "Address")]
        public string? Address { get; set; }

        [Required]
        public string PhotoPath { get; set; }

        [ForeignKey(nameof(Department))]
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
    }
}
