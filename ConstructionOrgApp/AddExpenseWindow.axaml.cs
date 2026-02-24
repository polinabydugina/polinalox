using Avalonia.Controls;
using ConstructionOrgApp.Models;
using MsBox.Avalonia.Enums;
using MsBox.Avalonia;
using System;
using System.Threading.Tasks;

namespace ConstructionOrgApp
{
    public partial class AddExpenseWindow : Window
    {
        private readonly int _projectId;
        private readonly ConstructionOrgDbContext _context;

        public AddExpenseWindow()
        {
            InitializeComponent();
            
        }
        public AddExpenseWindow(int projectId)
        {
            
            _projectId = projectId;
            _context = new ConstructionOrgDbContext();
            DatePicker.SelectedDate = DateTime.Today;
        }

        private async void BtnSave_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var type = (ComboType.SelectedItem as ComboBoxItem)?.Content?.ToString();
            var desc = TxtDescription.Text?.Trim();
            var amountText = TxtAmount.Text?.Trim();

            if (string.IsNullOrEmpty(type))
            {
                await ShowError("Выберите тип расхода.");
                return;
            }

            if (!decimal.TryParse(amountText, out var amount) || amount <= 0)
            {
                await ShowError("Укажите корректную сумму (>0).");
                return;
            }

            if (!DatePicker.SelectedDate.HasValue)
            {
                await ShowError("Укажите дату.");
                return;
            }

            try
            {
                var expense = new Expense
                {
                    Projectid = _projectId,
                    Expensetype = type,
                    Description = desc ?? "",
                    Amount = amount,
                    Expensedate = DateOnly.FromDateTime(DatePicker.SelectedDate.Value.DateTime)
                };

                _context.Expenses.Add(expense);
                await _context.SaveChangesAsync();

                Close();
            }
            catch (Exception ex)
            {
                await ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        private async Task ShowError(string message)
        {
            var msg = MessageBoxManager.GetMessageBoxStandard(
                "Ошибка", message, ButtonEnum.Ok);
            await msg.ShowWindowAsync();
        }
    }
}