using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models;

public class MasterItemMenu : BaseEntity
{

    public int MasterItemMenuId { get; set; }
    [Required]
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

    [Display(Name = "Image")]

    public string? MasterItemMenuImageUrl { get; set; }
    [Required]
    [Display(Name = "Date")]

    public DateTime MasterItemMenuDate { get; set; }
 

    public MasterCategoryMenu MasterCategoryMenu { get; set; }  
    //Done
}
