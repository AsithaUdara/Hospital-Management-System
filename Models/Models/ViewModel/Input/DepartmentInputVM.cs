using System.ComponentModel.DataAnnotations;

namespace Models.Models.ViewModel.Input
{
    // SC-INP-E01: Dedicated input model to prevent over-posting.
    public class DepartmentInputVM
    {
        public int Id { get; set; }

        [Display(Name = "Department Name")]
        [Required]
        public string Name { get; set; } = string.Empty;
    }
}
