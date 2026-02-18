using Restaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class MasterSocialMediaModel :BaseEntity
    {
        public int MasterSocialMediaId { get; set; }
         
        [Display(Name = "Image")]
        public string? MasterSocialMediaImageUrl { get; set; }
        [Required]
        public string MasterSocialMediaUrl { get; set; }
        [Display(Name = "Social Media Url")]
        public IFormFile? File { get; set; }
    }
}
