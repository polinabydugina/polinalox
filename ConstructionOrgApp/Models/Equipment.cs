using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConstructionOrgApp.Models;

[Table("equipment")]
public partial class Equipment
{
    [Key]
    [Column("equipmentid")]
    public int Equipmentid { get; set; }

    [Column("name")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Column("type")]
    [StringLength(100)]
    public string? Type { get; set; }

    [Column("status")]
    [StringLength(50)]
    public string? Status { get; set; }

    [Column("location")]
    [StringLength(150)]
    public string? Location { get; set; }

    [Column("lastmaintenancedate")]
    public DateOnly? Lastmaintenancedate { get; set; }

    [InverseProperty("Equipment")]
    public virtual ICollection<Equipmentassignment> Equipmentassignments { get; set; } = new List<Equipmentassignment>();
}
