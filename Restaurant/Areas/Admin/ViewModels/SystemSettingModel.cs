using Restaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class SystemSettingModel : BaseEntity
    {
        public int SystemSettingId { get; set; }
        //[Required]
        [Display(Name = "Logo")]

        public string? SystemSettingLogoImageUrl { get; set; }
        //[Required]
        [Display(Name = "Logo 2")]

        public string? SystemSettingLogoImageUrl2 { get; set; }
        [Required]
        [Display(Name = "Copyright")]

        public string SystemSettingCopyright { get; set; }
        [Required]
        [Display(Name = "Welcome Note Title")]

        public string SystemSettingWelcomeNoteTitle { get; set; }
        [Required]
        [Display(Name = "Welcome Note Breef")]

        public string SystemSettingWelcomeNoteBreef { get; set; }
        [Required]
        [Display(Name = "Welcome Note Desc")]

        public string SystemSettingWelcomeNoteDesc { get; set; }
        [Required]
        [Display(Name = "Welcome Note Url")]

        public string SystemSettingWelcomeNoteUrl { get; set; }
        //[Required]
        [Display(Name = "Welcome Note Image")]

        public string? SystemSettingWelcomeNoteImageUrl { get; set; }
        //Done
        [Display(Name = "Location")]

        public string SystemSettingMapLocation { get; set; }
        [Required]

        [Display(Name = "Write Your Address")]
        public string SystemSettingContactUsAddress { get; set; }
        [Display(Name = "Phone")]
        [Required]

        public string SystemSettingContactUsPhone { get; set; }
        [Display(Name = "Phone 2")]
        [Required]

        public string SystemSettingContactUsPhone2 { get; set; }
        [Display(Name = "Write Your Email")]
        [Required]

        public string SystemSettingContactUsEmail { get; set; }
        [Display(Name = "Logo")]

        public IFormFile? FileLogoImageUrl { get; set; }
        [Display(Name = "Logo 2")]

 
        public IFormFile? FileLogoImageUrl2 { get; set; }
        [Display(Name = "Welcome Note Image")]

 
        public IFormFile? FileWelcomeNoteImageUrl { get; set; }
        
    }

}
