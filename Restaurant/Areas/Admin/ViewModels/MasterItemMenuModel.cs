using Restaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Areas.Admin.ViewModels
{
    public class MasterItemMenuModel : BaseEntity
    {
        public int MasterItemMenuId { get; set; }
        [Display(Name = "Category Menu")]
        public int MasterCategoryMenuId { get; set; }
        [Required]
        [Display(Name = "Title")]

        public string MasterItemMenuTitle { get; set; }
        [Required]
        [Display(Name = "Breef")]

        public string MasterItemMenuBreef { get; set; }
        [Required]
        [Display(Name = "Desc")]

        public string MasterItemMenuDesc { get; set; }
        [Required]
        [Display(Name = "Categories")]

        public string MasterItemMenuCategories { get; set; }
        [Required]
        [Display(Name = "Price")]

        public double MasterItemMenuPrice { get; set; }

        [Display(Name = " ")]

        public string? MasterItemMenuImageUrl { get; set; }
        [Required]
        [Display(Name = "Date")]
        public DateTime MasterItemMenuDate { get; set; }

        public MasterCategoryMenu? MasterCategoryMenu { get; set; }
        [Display(Name ="Image")]
        public IFormFile? File { get; set; }

    }
    //public class MasterItemMenuModel : BaseEntity
    //{
    //    public int MasterItemMenuId { get; set; }

    //    [Required(ErrorMessage = "الفئة مطلوبة")]
    //    public int MasterCategoryMenuId { get; set; }

    //    [Required(ErrorMessage = "العنوان مطلوب")]
    //    public string MasterItemMenuTitle { get; set; }

    //    public string? MasterItemMenuBreef { get; set; }
    //    public string? MasterItemMenuDesc { get; set; }

    //    [Required(ErrorMessage = "السعر مطلوب")]
    //    public double MasterItemMenuPrice { get; set; }

    //    public string? MasterItemMenuImageUrl { get; set; }

    //    public DateTime MasterItemMenuDate { get; set; }

    //    // ⚠️ هذا للعرض فقط، لا تبعته في الفورم
    //    public MasterCategoryMenu? MasterCategoryMenu { get; set; }

    //    // الصورة اختيارية
    //    public IFormFile? File { get; set; }
    //}
}
