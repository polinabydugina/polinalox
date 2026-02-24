using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConstructionOrgApp.Models;

[Table("employees")]
public partial class Employee
{
    [Key]
    [Column("employeeid")]
    public int Employeeid { get; set; }

    [Column("fullname")]
    [StringLength(100)]
    public string Fullname { get; set; } = null!;

    [Column("position")]
    [StringLength(100)]
    public string? Position { get; set; }

    [Column("qualification")]
    public string? Qualification { get; set; }

    [Column("hourlyrate")]
    [Precision(10, 2)]
    public decimal? Hourlyrate { get; set; }

    [InverseProperty("Employee")]
    public virtual ICollection<Employeeassignment> Employeeassignments { get; set; } = new List<Employeeassignment>();
}
