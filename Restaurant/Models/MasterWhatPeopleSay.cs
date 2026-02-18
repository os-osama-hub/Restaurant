using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models
{
    public class MasterWhatPeopleSay : BaseEntity
    {public int MasterWhatPeopleSayId { get; set; }

        //waht pepole say
        [Display(Name = "Person say")]

        public string MasterWhatPeopleSayDesc { get; set; }
        [Display(Name = "Person Name")]

        public string MasterWhatPeopleSayName { get; set; }

        [Required]
        [Display(Name = "Person Image")]
         public string? MasterWhatPeopleSayImageUrl { get; set; }


    }
}
