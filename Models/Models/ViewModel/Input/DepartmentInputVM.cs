using System.ComponentModel.DataAnnotations;
using Models.Models.Validation;

namespace Models.Models.ViewModel.Input
{
    // SC-INP-E01: Dedicated input model to prevent over-posting.
    // SC-INP-E03: Enforce server-side input validation.
    public class DepartmentInputVM
    {
        public int Id { get; set; }

        [Display(Name = "Department Name")]
        [Required(ErrorMessage = "Department name is required.")]
        [StringLength(100, ErrorMessage = "Department name cannot exceed 100 characters.")]
        [ServerRegex(@"\A(?=.*\p{L})[\p{L}\p{M}0-9 .,'’&()/\-]+\z",
            ErrorMessage = "Enter a valid department name.")]
        public string Name { get; set; } = string.Empty;
    }
}