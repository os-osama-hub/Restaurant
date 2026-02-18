using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models
{
    public class MasterSponser:BaseEntity
    {
        public int MasterSponserId { get; set; }
        [Display(Name = "Sponser Image")]

        public string? MasterSponserImageUrl { get; set; }
    }
}
