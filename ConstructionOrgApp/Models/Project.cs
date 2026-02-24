using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConstructionOrgApp.Models;

[Table("projects")]
public partial class Project
{
    public Project() { }
    [Key]
    [Column("projectid")]
    public int ProjectId { get; set; }

    [Column("customerid")]
    public int Customerid { get; set; }

    [Column("name")]
    [StringLength(150)]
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

    [InverseProperty("Project")]
    public virtual ICollection<Budget> Budgets { get; set; } = new List<Budget>();

    [ForeignKey("Customerid")]
    [InverseProperty("Projects")]
    public virtual Customer Customer { get; set; } = null!;

    [InverseProperty("Project")]
    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    [InverseProperty("Project")]
    public virtual ICollection<Employeeassignment> Employeeassignments { get; set; } = new List<Employeeassignment>();

    [InverseProperty("Project")]
    public virtual ICollection<Equipmentassignment> Equipmentassignments { get; set; } = new List<Equipmentassignment>();

    [InverseProperty("Project")]
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();

    [InverseProperty("Project")]
    public virtual ICollection<Projectstage> Projectstages { get; set; } = new List<Projectstage>();

    [InverseProperty("Project")]
    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
