using Restaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class MasterPartnerModel : BaseEntity
    {
        public int MasterPartnerId { get; set; }
        [Required]
        [Display(Name = "Name")]

        public string MasterPartnerName { get; set; }
  
        [Display(Name = "Image")]

        public string? MasterPartnerLogoImageUrl { get; set; }
        [Required]
        [Display(Name = "Website Url")]
        public string MasterPartnerWebsiteUrl { get; set; }
        [Display(Name = "Image")]

        public IFormFile? File { get; set; }
    }
}
