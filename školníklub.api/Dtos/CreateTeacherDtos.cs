using System.ComponentModel.DataAnnotations;

namespace školníklub.api.Dtos
{
    public class CreateTeacherDtos
    {
        [Required(ErrorMessage = "povinný")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "2-50 znnaku")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "povibby")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "3-50 znakuu")]
        public string LastName { get; set; } = string.Empty;
    }
}
