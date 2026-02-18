using Restaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class MasterSliderModel : BaseEntity
    {
        public int MasterSliderId { get; set; }
        [Required]
        [Display(Name = "Title")]

        public string MasterSliderTitle { get; set; }
        [Required]
        [Display(Name = "Breef")]

        public string MasterSliderBreef { get; set; }
        [Required]
        [Display(Name = "Desc")]

        public string MasterSliderDesc { get; set; }
 

        public string? MasterSliderImageUrl { get; set; } = null!;
        [Display(Name = "Image")]
        public IFormFile? File { get; set; }
    }
}
