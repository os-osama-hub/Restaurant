using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models;

public   class MasterWorkingHours : BaseEntity
{
    public int MasterWorkingHoursId { get; set; }
    [Required]
    [Display(Name = "Day")]

    public string MasterWorkingHoursName { get; set; }
    [Required]
    [Display(Name = "Working Hours")]

    public string MasterWorkingHoursTimeFormTo { get; set; }  
    //Done
}
