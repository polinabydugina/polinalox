using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConstructionOrgApp.Models;

[Table("materials")]
public partial class Material
{
    [Key]
    [Column("materialid")]
    public int Materialid { get; set; }

    [Column("name")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Column("unit")]
    [StringLength(20)]
    public string? Unit { get; set; }

    [Column("unitprice")]
    [Precision(10, 2)]
    public decimal Unitprice { get; set; }

    [InverseProperty("Material")]
    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();

    [InverseProperty("Material")]
    public virtual ICollection<Warehousestock> Warehousestocks { get; set; } = new List<Warehousestock>();
}
