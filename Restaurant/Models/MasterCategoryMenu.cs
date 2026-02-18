using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models;

public   class MasterCategoryMenu : BaseEntity
{
    public int MasterCategoryMenuId { get; set; }
    //[Required]
    //[Display(Name = "Menu")]

    //public int MasterMenuId { get; set; }
    [Required]
    [Display(Name = "Category Name")]
    public string MasterCategoryMenuName { get; set; } = null!;
    //Done
    //public MasterMenu MasterMenu { get; set; } = null!;
 }
