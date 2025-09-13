using System.ComponentModel.DataAnnotations;

namespace hope2025.Models
{
    public class StudentModel
    {

        [Required (AllowEmptyStrings = false, ErrorMessage ="this field is required")]
        public string firstname { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "this field is required")]
        public string secondname { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "this field is required")]
        public string lastname { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "this field is required")]
        public string email { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "this field is required")]
        public DateOnly dateofbirth { get; set; }
    }
}
