using System.ComponentModel.DataAnnotations;

namespace školníklub.api.Dtos
{
    public class UpdateTeacherDtos
    {
        [Required(ErrorMessage = "Jméno je povinné.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Jméno musí mít 2 až 50 znaků.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Příjmení je povinné.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Příjmení musí mít 2 až 50 znaků.")]
        public string LastName { get; set; } = string.Empty;
    }
}
