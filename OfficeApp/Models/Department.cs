using System.ComponentModel.DataAnnotations;

namespace OfficeApp.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }


        [DataType(DataType.Text)]
        [Display(Name = "Department Name")]
        [MaxLength(20, ErrorMessage = "Length exceded")]
        [MinLength(5, ErrorMessage = "Required length 5 must be fulfilled")]
        [Required(ErrorMessage = "Department name is required.")]
        public string Name { get; set; }
    }
}
