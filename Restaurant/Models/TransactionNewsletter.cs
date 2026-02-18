using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models;

public   class TransactionNewsletter : TransBaseEntity
{
    public int TransactionNewsletterId { get; set; }
    [Required]
    public string TransactionNewsletterEmail { get; set; } 
    //Done
}
