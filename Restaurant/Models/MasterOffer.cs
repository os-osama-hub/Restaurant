using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models;

public   class MasterOffer : BaseEntity
{
    public int MasterOfferId { get; set; }
    [Required]
    [Display(Name = "Title")]

    public string MasterOfferTitle { get; set; }
    [Required]
    [Display(Name = "Breef")]

    public string MasterOfferBreef { get; set; }
    [Required]
    [Display(Name = "Desc")]

    public string MasterOfferDesc { get; set; }
    [Required]
    [Display(Name = "Image")]

    public string MasterOfferImageUrl { get; set; }  
    //Done
}
