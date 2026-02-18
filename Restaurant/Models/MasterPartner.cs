using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models;

public class MasterPartner : BaseEntity
{
    public int MasterPartnerId { get; set; }
    [Required]
    [Display(Name = "Name")]

    public string MasterPartnerName { get; set; }
    [Required]
    [Display(Name = "Image")]

    public string MasterPartnerLogoImageUrl { get; set; }
    [Required]
    [Display(Name = "Website Url")]

    public string MasterPartnerWebsiteUrl { get; set; }  
}
