using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConstructionOrgApp.Models;

[Table("equipmentassignments")]
public partial class Equipmentassignment
{
    [Key]
    [Column("assignmentid")]
    public int Assignmentid { get; set; }

    [Column("equipmentid")]
    public int Equipmentid { get; set; }

    [Column("projectid")]
    public int Projectid { get; set; }

    [Column("assignedfrom")]
    public DateOnly? Assignedfrom { get; set; }

    [Column("assignedto")]
    public DateOnly? Assignedto { get; set; }

    [ForeignKey("Equipmentid")]
    [InverseProperty("Equipmentassignments")]
    public virtual Equipment Equipment { get; set; } = null!;

    [ForeignKey("Projectid")]
    [InverseProperty("Equipmentassignments")]
    public virtual Project Project { get; set; } = null!;
}
