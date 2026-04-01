using System.ComponentModel.DataAnnotations;

namespace MetacortexITAdminPanel.ViewModels
{
    public class BlogCategoryViewModel
    {
        public int BlogCategoryId { get; set; }
        [Required]
        [RegularExpression("^[a-zA-Z]+$", ErrorMessage = "Numbers and special charecters are not allowed")]
        public string CategoryName { get; set; }
        [Required]
        [RegularExpression("^\\d+(\\.\\d+)?$")]
        public int? Sequence {  get; set; }
    }
}
