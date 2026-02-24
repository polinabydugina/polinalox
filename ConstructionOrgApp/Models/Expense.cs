using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConstructionOrgApp.Models;

[Table("expenses")]
public partial class Expense
{
    [Key]
    [Column("expenseid")]
    public int Expenseid { get; set; }

    [Column("projectid")]
    public int Projectid { get; set; }

    [Column("expensetype")]
    [StringLength(50)]
    public string Expensetype { get; set; } = null!;

    [Column("description")]
    public string? Description { get; set; }

    [Column("amount")]
    [Precision(12, 2)]
    public decimal Amount { get; set; }

    [Column("expensedate")]
    public DateOnly Expensedate { get; set; }

    [ForeignKey("Projectid")]
    [InverseProperty("Expenses")]
    public virtual Project Project { get; set; } = null!;
}
