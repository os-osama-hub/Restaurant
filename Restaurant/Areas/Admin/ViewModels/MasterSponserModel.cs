using Restaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class MasterSponserModel:BaseEntity
    {
        public int MasterSponserId { get; set; }
        public string? MasterSponserImageUrl { get; set; }
        [Display(Name = "Sponser Image")]
    
        public IFormFile? File { get; set; }
    }
}
