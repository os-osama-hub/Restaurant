using Restaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class MasterServicesModel : BaseEntity
    {
        public int MasterServicesId { get; set; }
        [Required]
        [Display(Name = "Title")]

        public string MasterServicesTitle { get; set; }
        [Required]
        [Display(Name = "Desc")]

        public string MasterServicesDesc { get; set; }
        

        public string? MasterServicesImage { get; set; }// here we but ? to make create done
        [Display(Name = "Image")]
        public IFormFile? File {  get; set; } // here we but ? to make edit done
    }
}
