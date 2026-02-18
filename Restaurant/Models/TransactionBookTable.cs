using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models;

public   class TransactionBookTable :TransBaseEntity
{
    public int TransactionBookTableId { get; set; }
    [Required]
    public string TransactionBookTableFullName { get; set; }
    [Required]

    public string TransactionBookTableEmail { get; set; }
    [Required]

    public string TransactionBookTableMobileNumber { get; set; }
    [Required]

    public DateTime TransactionBookTableDate { get; set; }
    //Done
}
