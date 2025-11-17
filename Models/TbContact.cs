using System;
using System.Collections.Generic;

namespace DA.Models;

public partial class TbContact
{
    public int ContactId { get; set; }

    public string? Name { get; set; } 

    public string? Email { get; set; }

    public string? Message { get; set; }

    public bool IsRead { get; set; } 

    public string? Modifiedby { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
