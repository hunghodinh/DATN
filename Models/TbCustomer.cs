using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DA.Models;

[Table("Tb_Customer")]
public partial class TbCustomer
{
    [Key]
    [Column("CustomerID")]
    public int CustomerId { get; set; }

    [StringLength(50)]
    public string? UserName { get; set; }

    [StringLength(250)]
    public string? Password { get; set; }

    [StringLength(50)]
    public string? Name { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [StringLength(250)]
    public string? Email { get; set; }

    [StringLength(12)]
    public string? Phone { get; set; }

    [Column("image")]
    [StringLength(250)]
    public string? Image { get; set; }
}
