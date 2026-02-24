using Avalonia.Controls;
using ConstructionOrgApp.Models;
using System.Linq;

namespace ConstructionOrgApp
{
    public partial class EquipmentUsageReportWindow : Window
    {
        public EquipmentUsageReportWindow()
        {
            InitializeComponent();
            LoadReport();
        }

        private void LoadReport()
        {
            using var context = new ConstructionOrgDbContext();

            var report = context.Equipment.Select(eq => new
            {
                eq.Name,
                eq.Type,
                eq.Status,
                eq.Location,
                ProjectName = (string?)eq.Equipmentassignments
                    .Where(a => a.Project != null)
                    .Select(a => a.Project.Name)
                    .FirstOrDefault() ?? "Не задействовано",
                TotalDaysUsed = eq.Equipmentassignments
                .Where(a => a.Assignedfrom.HasValue && a.Assignedto.HasValue)
                .Sum(a => a.Assignedto.Value.DayNumber - a.Assignedfrom.Value.DayNumber)
            }).ToList();

            DataGridEquipmentUsage.ItemsSource = report;
        }
    }
}