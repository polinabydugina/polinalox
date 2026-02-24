using Avalonia.Controls;
using ConstructionOrgApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ConstructionOrgApp
{
    public partial class FinancialSummaryReportWindow : Window
    {
        public FinancialSummaryReportWindow()
        {
            InitializeComponent();
            LoadFinancialSummary();
        }

        private void LoadFinancialSummary()
        {
            using var context = new ConstructionOrgDbContext();

            var budgets = context.Budgets
                .Include(b => b.Project)
                .ThenInclude(p => p.Customer)
                .ToList();

            var expensesByProject = context.Expenses
                .GroupBy(e => e.Projectid)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));

            var report = budgets.Select(b => {
                var projectId = b.Projectid;
                var actual = expensesByProject.TryGetValue(projectId, out var exp) ? exp : 0m;
                var planned = b.Totalplannedbudget;
                var deviation = planned - actual;
                var profitability = planned > 0 ? (deviation / planned) * 100m : 0m;

                return new
                {
                    ProjectName = b.Project.Name,
                    CustomerName = b.Project.Customer.Name,
                    PlannedBudget = planned,
                    ActualExpenses = actual,
                    Deviation = deviation,
                    ProfitabilityPercent = profitability
                };
            }).ToList();

            DataGridFinancialSummary.ItemsSource = report;
        }
    }
}