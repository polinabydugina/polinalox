using Avalonia.Controls;
using ConstructionOrgApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ConstructionOrgApp
{
    public partial class StaffLoadReportWindow : Window
    {
        public StaffLoadReportWindow()
        {
            InitializeComponent();
            LoadReport();
        }

        private void LoadReport()
        {
            using var context = new ConstructionOrgDbContext();

            // «агружаем сотрудников с назначени€ми
            var employees = context.Employees
                .Include(e => e.Employeeassignments)
                .ToList();

            var report = employees.Select(emp => new
            {
                emp.Fullname,
                emp.Position,
                ProjectCount = emp.Employeeassignments.Count,
                TotalHoursAssigned = emp.Employeeassignments
                    .Where(a => a.Assignedfrom.HasValue && a.Assignedto.HasValue)
                    .Sum(a =>
                    {
                        // ¬ычисл€ем разницу в дн€х через DayNumber
                        var days = a.Assignedto.Value.DayNumber - a.Assignedfrom.Value.DayNumber;
                        return (decimal)(days * 8); // 8 часов в день
                    })
            }).ToList();

            DataGridStaff.ItemsSource = report;
        }
    }
}