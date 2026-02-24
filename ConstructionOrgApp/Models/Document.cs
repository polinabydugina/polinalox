using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConstructionOrgApp.Models;

[Table("documents")]
public partial class Document
{
    [Key]
    [Column("documentid")]
    public int Documentid { get; set; }

    [Column("projectid")]
    public int Projectid { get; set; }

    [Column("title")]
    [StringLength(150)]
    public string Title { get; set; } = null!;

    [Column("documenttype")]
    [StringLength(50)]
    public string? Documenttype { get; set; }

    [Column("filepath")]
    [StringLength(300)]
    public string? Filepath { get; set; }

    [Column("uploaddate")]
    public DateOnly Uploaddate { get; set; }

    [ForeignKey("Projectid")]
    [InverseProperty("Documents")]
    public virtual Project Project { get; set; } = null!;
}
