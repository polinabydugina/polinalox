using Avalonia.Controls;
using ConstructionOrgApp.Models;
using System;
using System.Linq;

namespace ConstructionOrgApp
{
    public partial class DelaysAnalysisWindow : Window
    {
        public DelaysAnalysisWindow()
        {
            InitializeComponent();
            LoadDelays();
        }

        private void LoadDelays()
        {
            using var context = new ConstructionOrgDbContext();
            var today = DateOnly.FromDateTime(DateTime.Today);

            var delays = context.Projectstages
                .Where(s => s.Status != "Completed" && s.Plannedenddate.HasValue)
                .Select(s => new
                {
                    ProjectName = s.Project.Name,
                    StageName = s.Name,
                    PlannedEnd = s.Plannedenddate,
                    DelayDays = s.Plannedenddate > today
                        ? 0
                        : today.DayNumber - s.Plannedenddate.Value.DayNumber,
                    s.Status
                })
                .Where(x => x.DelayDays > 0)
                .OrderByDescending(x => x.DelayDays)
                .ToList();

            DataGridDelays.ItemsSource = delays;
        }
    }
}