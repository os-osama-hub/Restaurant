using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models;

public   class MasterSlider : BaseEntity
{
    public int MasterSliderId { get; set; }
    [Required]
    [Display(Name = "Title")]

    public string MasterSliderTitle { get; set; }  
    [Required]
    [Display(Name = "Breef")]

    public string MasterSliderBreef { get; set; } 
    [Required]
    [Display(Name = "Desc")]

    public string MasterSliderDesc { get; set; } 
    [Required]
    [Display(Name = "Image")]

    public string? MasterSliderImageUrl { get; set; } 
}
//Done