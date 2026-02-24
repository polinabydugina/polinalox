using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ConstructionOrgApp.Models;

public partial class ConstructionOrgDbContext : DbContext
{
    public ConstructionOrgDbContext()
    {
    }

    public ConstructionOrgDbContext(DbContextOptions<ConstructionOrgDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Budget> Budgets { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Employeeassignment> Employeeassignments { get; set; }

    public virtual DbSet<Equipment> Equipment { get; set; }

    public virtual DbSet<Equipmentassignment> Equipmentassignments { get; set; }

    public virtual DbSet<Expense> Expenses { get; set; }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<Projectstage> Projectstages { get; set; }

    public virtual DbSet<Purchase> Purchases { get; set; }

    public virtual DbSet<Warehousestock> Warehousestocks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=construction_org_db;Username=postgres;Password=123");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Budget>(entity =>
        {
            entity.HasKey(e => e.Budgetid).HasName("budgets_pkey");

            entity.Property(e => e.Plannedequipmentcost).HasDefaultValueSql("0.00");
            entity.Property(e => e.Plannedlaborcost).HasDefaultValueSql("0.00");
            entity.Property(e => e.Plannedmaterialcost).HasDefaultValueSql("0.00");
            entity.Property(e => e.Plannedothercost).HasDefaultValueSql("0.00");
            entity.Property(e => e.Totalplannedbudget).HasComputedColumnSql("(((plannedlaborcost + plannedmaterialcost) + plannedequipmentcost) + plannedothercost)", true);

            entity.HasOne(d => d.Project).WithMany(p => p.Budgets).HasConstraintName("budgets_projectid_fkey");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Customerid).HasName("customers_pkey");
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Documentid).HasName("documents_pkey");

            entity.Property(e => e.Uploaddate).HasDefaultValueSql("CURRENT_DATE");

            entity.HasOne(d => d.Project).WithMany(p => p.Documents).HasConstraintName("documents_projectid_fkey");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Employeeid).HasName("employees_pkey");
        });

        modelBuilder.Entity<Employeeassignment>(entity =>
        {
            entity.HasKey(e => e.Assignmentid).HasName("employeeassignments_pkey");

            entity.Property(e => e.Hoursworked).HasDefaultValueSql("0.00");

            entity.HasOne(d => d.Employee).WithMany(p => p.Employeeassignments).HasConstraintName("employeeassignments_employeeid_fkey");

            entity.HasOne(d => d.Project).WithMany(p => p.Employeeassignments).HasConstraintName("employeeassignments_projectid_fkey");
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Equipmentid).HasName("equipment_pkey");

            entity.Property(e => e.Status).HasDefaultValueSql("'Available'::character varying");
        });

        modelBuilder.Entity<Equipmentassignment>(entity =>
        {
            entity.HasKey(e => e.Assignmentid).HasName("equipmentassignments_pkey");

            entity.HasOne(d => d.Equipment).WithMany(p => p.Equipmentassignments).HasConstraintName("equipmentassignments_equipmentid_fkey");

            entity.HasOne(d => d.Project).WithMany(p => p.Equipmentassignments).HasConstraintName("equipmentassignments_projectid_fkey");
        });

        modelBuilder.Entity<Expense>(entity =>
        {
            entity.HasKey(e => e.Expenseid).HasName("expenses_pkey");

            entity.Property(e => e.Expensedate).HasDefaultValueSql("CURRENT_DATE");

            entity.HasOne(d => d.Project).WithMany(p => p.Expenses).HasConstraintName("expenses_projectid_fkey");
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.Materialid).HasName("materials_pkey");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.ProjectId).HasName("projects_pkey");

            entity.Property(e => e.Status).HasDefaultValueSql("'Planned'::character varying");

            entity.HasOne(d => d.Customer).WithMany(p => p.Projects).HasConstraintName("projects_customerid_fkey");
        });

        modelBuilder.Entity<Projectstage>(entity =>
        {
            entity.HasKey(e => e.Stageid).HasName("projectstages_pkey");

            entity.Property(e => e.Status).HasDefaultValueSql("'Pending'::character varying");

            entity.HasOne(d => d.Project).WithMany(p => p.Projectstages).HasConstraintName("projectstages_projectid_fkey");
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.HasKey(e => e.Purchaseid).HasName("purchases_pkey");

            entity.Property(e => e.Purchasedate).HasDefaultValueSql("CURRENT_DATE");

            entity.HasOne(d => d.Material).WithMany(p => p.Purchases).HasConstraintName("purchases_materialid_fkey");

            entity.HasOne(d => d.Project).WithMany(p => p.Purchases)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("purchases_projectid_fkey");
        });

        modelBuilder.Entity<Warehousestock>(entity =>
        {
            entity.HasKey(e => e.Stockid).HasName("warehousestock_pkey");

            entity.Property(e => e.Quantity).HasDefaultValueSql("0.000");

            entity.HasOne(d => d.Material).WithMany(p => p.Warehousestocks).HasConstraintName("warehousestock_materialid_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
