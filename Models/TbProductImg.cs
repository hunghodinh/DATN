using System;
using System.Collections.Generic;

namespace DA.Models;

public partial class TbProductImg
{
    public int ProductImageId { get; set; }

    public bool IsDefault { get; set; }

    public int ProductId { get; set; }

    public string? Image { get; set; }

    public virtual TbProduct Product { get; set; } = null!;
}
