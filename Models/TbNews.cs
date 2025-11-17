using System;
using System.Collections.Generic;

namespace DA.Models;

public partial class TbNews
{
    public int NewsId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? Detail { get; set; }

    public string? Image { get; set; }

    public int CategoryPostId { get; set; }

    public string? SeoTitle { get; set; }

    public string? SeoDescription { get; set; }

    public string? SeoKeywords { get; set; }

    public string? Modifiedby { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime ModifiedDate { get; set; }

    public bool IsActive { get; set; }

    public string? Alias { get; set; }

    public virtual TbCategoryPost CategoryPost { get; set; } = null!;
}
