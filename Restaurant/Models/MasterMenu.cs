using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models;

public   class MasterMenu : BaseEntity
{

    public int MasterMenuId { get; set; }
    [Required]
    [Display(Name ="Name")]
    public string MasterMenuName { get; set; }
    [Required]
    [Display(Name = "Url")]

    public string MasterMenuUrl { get; set; }  
    //Done
}
