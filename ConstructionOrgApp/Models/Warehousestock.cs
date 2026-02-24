using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConstructionOrgApp.Models;

[Table("warehousestock")]
public partial class Warehousestock
{
    [Key]
    [Column("stockid")]
    public int Stockid { get; set; }

    [Column("materialid")]
    public int Materialid { get; set; }

    [Column("quantity")]
    [Precision(10, 3)]
    public decimal Quantity { get; set; }

    [ForeignKey("Materialid")]
    [InverseProperty("Warehousestocks")]
    public virtual Material Material { get; set; } = null!;
}
