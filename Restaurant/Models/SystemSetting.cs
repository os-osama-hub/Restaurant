using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models;

public   class SystemSetting : BaseEntity
{
    public int SystemSettingId { get; set; }
    [Required]
    [Display(Name = "Logo")]

    public string? SystemSettingLogoImageUrl { get; set; }
    [Required]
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
    [Required]
    [Display(Name = "Welcome Note Image")]

    public string? SystemSettingWelcomeNoteImageUrl { get; set; }
    //Done
    [Display(Name = "Location")]


    public string SystemSettingMapLocation { get; set; }

     public string SystemSettingContactUsAddress { get; set; }
    public string SystemSettingContactUsPhone { get; set; }
    public string SystemSettingContactUsPhone2 { get; set; }
     public string SystemSettingContactUsEmail { get; set; }

}
