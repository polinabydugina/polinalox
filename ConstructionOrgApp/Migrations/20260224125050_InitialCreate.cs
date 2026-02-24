using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ConstructionOrgApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    customerid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    contactinfo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("customers_pkey", x => x.customerid);
                });

            migrationBuilder.CreateTable(
                name: "employees",
                columns: table => new
                {
                    employeeid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fullname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    position = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    qualification = table.Column<string>(type: "text", nullable: true),
                    hourlyrate = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("employees_pkey", x => x.employeeid);
                });

            migrationBuilder.CreateTable(
                name: "equipment",
                columns: table => new
                {
                    equipmentid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, defaultValueSql: "'Available'::character varying"),
                    location = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    lastmaintenancedate = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("equipment_pkey", x => x.equipmentid);
                });

            migrationBuilder.CreateTable(
                name: "materials",
                columns: table => new
                {
                    materialid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    unit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    unitprice = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("materials_pkey", x => x.materialid);
                });

            migrationBuilder.CreateTable(
                name: "projects",
                columns: table => new
                {
                    projectid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    customerid = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    plannedstartdate = table.Column<DateOnly>(type: "date", nullable: true),
                    plannedenddate = table.Column<DateOnly>(type: "date", nullable: true),
                    actualstartdate = table.Column<DateOnly>(type: "date", nullable: true),
                    actualenddate = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, defaultValueSql: "'Planned'::character varying")
                },
                constraints: table =>
                {
                    table.PrimaryKey("projects_pkey", x => x.projectid);
                    table.ForeignKey(
                        name: "projects_customerid_fkey",
                        column: x => x.customerid,
                        principalTable: "customers",
                        principalColumn: "customerid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "warehousestock",
                columns: table => new
                {
                    stockid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    materialid = table.Column<int>(type: "integer", nullable: false),
                    quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false, defaultValueSql: "0.000")
                },
                constraints: table =>
                {
                    table.PrimaryKey("warehousestock_pkey", x => x.stockid);
                    table.ForeignKey(
                        name: "warehousestock_materialid_fkey",
                        column: x => x.materialid,
                        principalTable: "materials",
                        principalColumn: "materialid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "budgets",
                columns: table => new
                {
                    budgetid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    projectid = table.Column<int>(type: "integer", nullable: false),
                    plannedlaborcost = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true, defaultValueSql: "0.00"),
                    plannedmaterialcost = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true, defaultValueSql: "0.00"),
                    plannedequipmentcost = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true, defaultValueSql: "0.00"),
                    plannedothercost = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true, defaultValueSql: "0.00"),
                    totalplannedbudget = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true, computedColumnSql: "(((plannedlaborcost + plannedmaterialcost) + plannedequipmentcost) + plannedothercost)", stored: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("budgets_pkey", x => x.budgetid);
                    table.ForeignKey(
                        name: "budgets_projectid_fkey",
                        column: x => x.projectid,
                        principalTable: "projects",
                        principalColumn: "projectid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "documents",
                columns: table => new
                {
                    documentid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    projectid = table.Column<int>(type: "integer", nullable: false),
                    title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    documenttype = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    filepath = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    uploaddate = table.Column<DateOnly>(type: "date", nullable: false, defaultValueSql: "CURRENT_DATE")
                },
                constraints: table =>
                {
                    table.PrimaryKey("documents_pkey", x => x.documentid);
                    table.ForeignKey(
                        name: "documents_projectid_fkey",
                        column: x => x.projectid,
                        principalTable: "projects",
                        principalColumn: "projectid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employeeassignments",
                columns: table => new
                {
                    assignmentid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    employeeid = table.Column<int>(type: "integer", nullable: false),
                    projectid = table.Column<int>(type: "integer", nullable: false),
                    assignedfrom = table.Column<DateOnly>(type: "date", nullable: true),
                    assignedto = table.Column<DateOnly>(type: "date", nullable: true),
                    hoursworked = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true, defaultValueSql: "0.00")
                },
                constraints: table =>
                {
                    table.PrimaryKey("employeeassignments_pkey", x => x.assignmentid);
                    table.ForeignKey(
                        name: "employeeassignments_employeeid_fkey",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "employeeid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "employeeassignments_projectid_fkey",
                        column: x => x.projectid,
                        principalTable: "projects",
                        principalColumn: "projectid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "equipmentassignments",
                columns: table => new
                {
                    assignmentid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    equipmentid = table.Column<int>(type: "integer", nullable: false),
                    projectid = table.Column<int>(type: "integer", nullable: false),
                    assignedfrom = table.Column<DateOnly>(type: "date", nullable: true),
                    assignedto = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("equipmentassignments_pkey", x => x.assignmentid);
                    table.ForeignKey(
                        name: "equipmentassignments_equipmentid_fkey",
                        column: x => x.equipmentid,
                        principalTable: "equipment",
                        principalColumn: "equipmentid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "equipmentassignments_projectid_fkey",
                        column: x => x.projectid,
                        principalTable: "projects",
                        principalColumn: "projectid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "expenses",
                columns: table => new
                {
                    expenseid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    projectid = table.Column<int>(type: "integer", nullable: false),
                    expensetype = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    amount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    expensedate = table.Column<DateOnly>(type: "date", nullable: false, defaultValueSql: "CURRENT_DATE")
                },
                constraints: table =>
                {
                    table.PrimaryKey("expenses_pkey", x => x.expenseid);
                    table.ForeignKey(
                        name: "expenses_projectid_fkey",
                        column: x => x.projectid,
                        principalTable: "projects",
                        principalColumn: "projectid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "projectstages",
                columns: table => new
                {
                    stageid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    projectid = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    plannedstartdate = table.Column<DateOnly>(type: "date", nullable: true),
                    plannedenddate = table.Column<DateOnly>(type: "date", nullable: true),
                    actualstartdate = table.Column<DateOnly>(type: "date", nullable: true),
                    actualenddate = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, defaultValueSql: "'Pending'::character varying")
                },
                constraints: table =>
                {
                    table.PrimaryKey("projectstages_pkey", x => x.stageid);
                    table.ForeignKey(
                        name: "projectstages_projectid_fkey",
                        column: x => x.projectid,
                        principalTable: "projects",
                        principalColumn: "projectid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "purchases",
                columns: table => new
                {
                    purchaseid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    materialid = table.Column<int>(type: "integer", nullable: false),
                    projectid = table.Column<int>(type: "integer", nullable: true),
                    quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    totalcost = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    purchasedate = table.Column<DateOnly>(type: "date", nullable: false, defaultValueSql: "CURRENT_DATE")
                },
                constraints: table =>
                {
                    table.PrimaryKey("purchases_pkey", x => x.purchaseid);
                    table.ForeignKey(
                        name: "purchases_materialid_fkey",
                        column: x => x.materialid,
                        principalTable: "materials",
                        principalColumn: "materialid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "purchases_projectid_fkey",
                        column: x => x.projectid,
                        principalTable: "projects",
                        principalColumn: "projectid",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_budgets_projectid",
                table: "budgets",
                column: "projectid");

            migrationBuilder.CreateIndex(
                name: "IX_documents_projectid",
                table: "documents",
                column: "projectid");

            migrationBuilder.CreateIndex(
                name: "IX_employeeassignments_employeeid",
                table: "employeeassignments",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "IX_employeeassignments_projectid",
                table: "employeeassignments",
                column: "projectid");

            migrationBuilder.CreateIndex(
                name: "IX_equipmentassignments_equipmentid",
                table: "equipmentassignments",
                column: "equipmentid");

            migrationBuilder.CreateIndex(
                name: "IX_equipmentassignments_projectid",
                table: "equipmentassignments",
                column: "projectid");

            migrationBuilder.CreateIndex(
                name: "IX_expenses_projectid",
                table: "expenses",
                column: "projectid");

            migrationBuilder.CreateIndex(
                name: "IX_projects_customerid",
                table: "projects",
                column: "customerid");

            migrationBuilder.CreateIndex(
                name: "IX_projectstages_projectid",
                table: "projectstages",
                column: "projectid");

            migrationBuilder.CreateIndex(
                name: "IX_purchases_materialid",
                table: "purchases",
                column: "materialid");

            migrationBuilder.CreateIndex(
                name: "IX_purchases_projectid",
                table: "purchases",
                column: "projectid");

            migrationBuilder.CreateIndex(
                name: "IX_warehousestock_materialid",
                table: "warehousestock",
                column: "materialid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "budgets");

            migrationBuilder.DropTable(
                name: "documents");

            migrationBuilder.DropTable(
                name: "employeeassignments");

            migrationBuilder.DropTable(
                name: "equipmentassignments");

            migrationBuilder.DropTable(
                name: "expenses");

            migrationBuilder.DropTable(
                name: "projectstages");

            migrationBuilder.DropTable(
                name: "purchases");

            migrationBuilder.DropTable(
                name: "warehousestock");

            migrationBuilder.DropTable(
                name: "employees");

            migrationBuilder.DropTable(
                name: "equipment");

            migrationBuilder.DropTable(
                name: "projects");

            migrationBuilder.DropTable(
                name: "materials");

            migrationBuilder.DropTable(
                name: "customers");
        }
    }
}
