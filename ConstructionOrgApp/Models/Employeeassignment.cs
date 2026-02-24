using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConstructionOrgApp.Models;

[Table("employeeassignments")]
public partial class Employeeassignment
{
    [Key]
    [Column("assignmentid")]
    public int Assignmentid { get; set; }

    [Column("employeeid")]
    public int Employeeid { get; set; }

    [Column("projectid")]
    public int Projectid { get; set; }

    [Column("assignedfrom")]
    public DateOnly? Assignedfrom { get; set; }

    [Column("assignedto")]
    public DateOnly? Assignedto { get; set; }

    [Column("hoursworked")]
    [Precision(6, 2)]
    public decimal? Hoursworked { get; set; }

    [ForeignKey("Employeeid")]
    [InverseProperty("Employeeassignments")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("Projectid")]
    [InverseProperty("Employeeassignments")]
    public virtual Project Project { get; set; } = null!;
}
