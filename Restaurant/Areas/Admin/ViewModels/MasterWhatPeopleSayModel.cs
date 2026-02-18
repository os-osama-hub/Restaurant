using Restaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class MasterWhatPeopleSayModel :BaseEntity
    {
        public int MasterWhatPeopleSayId { get; set; }
        [Display(Name = "Desc")]
        [Required]

        //waht pepole say
        public string MasterWhatPeopleSayDesc { get; set; }
        [Display(Name = "Name")]
        [Required]

        public string MasterWhatPeopleSayName { get; set; }
        public string? MasterWhatPeopleSayImageUrl { get; set; }
        [Display(Name = "Image")]
 
        public IFormFile? File { get; set; }
    }
}
