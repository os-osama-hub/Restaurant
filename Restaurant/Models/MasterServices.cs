 using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models;

public   class MasterServices : BaseEntity
{
    public int MasterServicesId { get; set; }
    [Required]
    [Display(Name = "Title")]

    public string MasterServicesTitle { get; set; }
    [Required]
    [Display(Name = "Desc")]

    public string MasterServicesDesc { get; set; }
    [Required]
    [Display(Name = "Image")]

    public string MasterServicesImage { get; set; }  
    //Done
}
