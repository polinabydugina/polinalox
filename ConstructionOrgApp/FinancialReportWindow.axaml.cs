using Avalonia.Controls;
using ConstructionOrgApp.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia.Enums;
using MsBox.Avalonia;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionOrgApp
{
    public partial class FinancialReportWindow : Window
    {
        private readonly int _projectId;
        private readonly ConstructionOrgDbContext _context;

        public FinancialReportWindow(int projectId, string projectName)
        {
            InitializeComponent();
            _projectId = projectId;
            _context = new ConstructionOrgDbContext();
            TxtProjectName.Text = projectName;
            LoadFinancialData();
        }

        private async void LoadFinancialData()
        {
            try
            {
                // Бюджет
                var budget = await _context.Budgets
                    .FirstOrDefaultAsync(b => b.Projectid == _projectId);

                if (budget != null)
                {
                    TxtPlannedLabor.Text = $"Труд: {budget.Plannedlaborcost:N0} ₽";
                    TxtPlannedMaterials.Text = $"Материалы: {budget.Plannedmaterialcost:N0} ₽";
                    TxtPlannedEquipment.Text = $"Техника: {budget.Plannedequipmentcost:N0} ₽";
                    TxtPlannedOther.Text = $"Прочее: {budget.Plannedothercost:N0} ₽";
                    TxtTotalPlanned.Text = $"Итого план: {budget.Totalplannedbudget:N0} ₽";
                }
                else
                {
                    SetBudgetZero();
                }

                // Фактические расходы по типам
                var expenses = await _context.Expenses
                    .Where(e => e.Projectid == _projectId)
                    .ToListAsync();

                DataGridExpenses.ItemsSource = expenses;

                var labor = expenses.Where(e => e.Expensetype == "Labor").Sum(e => e.Amount);
                var materials = expenses.Where(e => e.Expensetype == "Material").Sum(e => e.Amount);
                var equipment = expenses.Where(e => e.Expensetype == "Equipment").Sum(e => e.Amount);
                var other = expenses.Where(e => e.Expensetype == "Other").Sum(e => e.Amount);
                var totalActual = labor + materials + equipment + other;

                TxtActualLabor.Text = $"Труд: {labor:N0} ₽";
                TxtActualMaterials.Text = $"Материалы: {materials:N0} ₽";
                TxtActualEquipment.Text = $"Техника: {equipment:N0} ₽";
                TxtActualOther.Text = $"Прочее: {other:N0} ₽";
                TxtTotalActual.Text = $"Итого факт: {totalActual:N0} ₽";

                // Отклонение
                var plannedTotal = budget?.Totalplannedbudget ?? 0m;
                var deviation = plannedTotal - totalActual;
                var deviationColor = deviation >= 0 ? "green" : "red";
                var deviationSign = deviation >= 0 ? "+" : "";
                TxtDeviation.Text = $"Отклонение: {deviationSign}{deviation:N0} ₽";
                TxtDeviation.Foreground = new Avalonia.Media.SolidColorBrush(
                    Avalonia.Media.Colors.Green);

                // Рентабельность (экономия)
                if (plannedTotal > 0)
                {
                    var profitability = (deviation / plannedTotal) * 100;
                    TxtProfitability.Text = $"Экономия: {profitability:F1}%";
                    TxtProfitability.Foreground = profitability >= 0
                        ? new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Green)
                        : new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Red);
                }
                else
                {
                    TxtProfitability.Text = "Нет данных по бюджету";
                }
            }
            catch (System.Exception ex)
            {
                await ShowError($"Ошибка загрузки финансов: {ex.Message}");
            }
        }

        private void SetBudgetZero()
        {
            TxtPlannedLabor.Text = "Труд: 0 ₽";
            TxtPlannedMaterials.Text = "Материалы: 0 ₽";
            TxtPlannedEquipment.Text = "Техника: 0 ₽";
            TxtPlannedOther.Text = "Прочее: 0 ₽";
            TxtTotalPlanned.Text = "Итого план: 0 ₽";
        }

        private void BtnAddExpense_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var addWin = new AddExpenseWindow(_projectId);
            addWin.Closed += (s, args) => LoadFinancialData(); // обновить после закрытия
            addWin.Show(this);
        }

        private async Task ShowError(string message)
        {
            var msg = MessageBoxManager.GetMessageBoxStandard(
                "Ошибка", message, ButtonEnum.Ok);
            await msg.ShowWindowAsync();
        }
    }
}