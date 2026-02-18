using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models;

public   class MasterSocialMedia : BaseEntity
{
    public int MasterSocialMediaId { get; set; }
    [Required]
    [Display(Name ="Image")]
    public string MasterSocialMediaImageUrl { get; set; }  
    [Required]
    [Display(Name = "Social Media Url")]

    public string MasterSocialMediaUrl { get; set; } 
    //Done
}
