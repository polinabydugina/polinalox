using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConstructionOrgApp.Models;

[Table("projectstages")]
public partial class Projectstage
{
    [Key]
    [Column("stageid")]
    public int Stageid { get; set; }

    [Column("projectid")]
    public int Projectid { get; set; }

    [Column("name")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Column("description")]
    public string? Description { get; set; }

    [Column("plannedstartdate")]
    public DateOnly? Plannedstartdate { get; set; }

    [Column("plannedenddate")]
    public DateOnly? Plannedenddate { get; set; }

    [Column("actualstartdate")]
    public DateOnly? Actualstartdate { get; set; }

    [Column("actualenddate")]
    public DateOnly? Actualenddate { get; set; }

    [Column("status")]
    [StringLength(50)]
    public string? Status { get; set; }

    [ForeignKey("Projectid")]
    [InverseProperty("Projectstages")]
    public virtual Project Project { get; set; } = null!;
}
