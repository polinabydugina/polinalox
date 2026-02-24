using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConstructionOrgApp.Models;

[Table("budgets")]
public partial class Budget
{
    [Key]
    [Column("budgetid")]
    public int Budgetid { get; set; }

    [Column("projectid")]
    public int Projectid { get; set; }

    [Column("plannedlaborcost")]
    [Precision(12, 2)]
    public decimal? Plannedlaborcost { get; set; }

    [Column("plannedmaterialcost")]
    [Precision(12, 2)]
    public decimal? Plannedmaterialcost { get; set; }

    [Column("plannedequipmentcost")]
    [Precision(12, 2)]
    public decimal? Plannedequipmentcost { get; set; }

    [Column("plannedothercost")]
    [Precision(12, 2)]
    public decimal? Plannedothercost { get; set; }

    [Column("totalplannedbudget")]
    [Precision(12, 2)]
    public decimal? Totalplannedbudget { get; set; }

    [ForeignKey("Projectid")]
    [InverseProperty("Budgets")]
    public virtual Project Project { get; set; } = null!;
}
