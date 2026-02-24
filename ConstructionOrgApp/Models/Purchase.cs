using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConstructionOrgApp.Models;

[Table("purchases")]
public partial class Purchase
{
    [Key]
    [Column("purchaseid")]
    public int Purchaseid { get; set; }

    [Column("materialid")]
    public int Materialid { get; set; }

    [Column("projectid")]
    public int? Projectid { get; set; }

    [Column("quantity")]
    [Precision(10, 3)]
    public decimal Quantity { get; set; }

    [Column("totalcost")]
    [Precision(12, 2)]
    public decimal Totalcost { get; set; }

    [Column("purchasedate")]
    public DateOnly Purchasedate { get; set; }

    [ForeignKey("Materialid")]
    [InverseProperty("Purchases")]
    public virtual Material Material { get; set; } = null!;

    [ForeignKey("Projectid")]
    [InverseProperty("Purchases")]
    public virtual Project? Project { get; set; }
}
