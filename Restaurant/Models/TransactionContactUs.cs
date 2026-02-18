using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models;

public   class TransactionContactUs : TransBaseEntity
{
    public int TransactionContactUsId { get; set; }
    [Required]
    public string TransactionContactUsFullName { get; set; }
    [Required]

    public string TransactionContactUsEmail { get; set; }
    [Required]

    public string TransactionContactUsSubject { get; set; }
    [Required]

    public string TransactionContactUsMessage { get; set; }  
    //Done
}
