using Avalonia.Controls;
using ConstructionOrgApp.Models;
using MsBox.Avalonia.Enums;
using MsBox.Avalonia;
using System;
using System.Threading.Tasks;

namespace ConstructionOrgApp
{
    public partial class AddDocumentWindow : Window
    {
        private readonly int _projectId;
        private readonly ConstructionOrgDbContext _context;

        public AddDocumentWindow(int projectId)
        {
            InitializeComponent();
            _projectId = projectId;
            _context = new ConstructionOrgDbContext();
            DatePicker.SelectedDate = DateTime.Today;
        }

        private async void BtnSave_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var title = TxtTitle.Text?.Trim();
            var type = (ComboType.SelectedItem as ComboBoxItem)?.Content?.ToString();
            var path = TxtFilePath.Text?.Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(type))
            {
                await ShowError("”кажите название и тип документа.");
                return;
            }

            if (!DatePicker.SelectedDate.HasValue)
            {
                await ShowError("”кажите дату.");
                return;
            }

            try
            {
                var doc = new Document
                {
                    Projectid = _projectId,
                    Title = title,
                    Documenttype = type,
                    Filepath = path ?? "",
                    Uploaddate = DateOnly.FromDateTime(DatePicker.SelectedDate.Value.DateTime)
                };

                _context.Documents.Add(doc);
                await _context.SaveChangesAsync();

                Close();
            }
            catch (Exception ex)
            {
                await ShowError($"ќшибка сохранени€: {ex.Message}");
            }
        }

        private async Task ShowError(string message)
        {
            var msg = MessageBoxManager.GetMessageBoxStandard(
                "ќшибка", message, ButtonEnum.Ok);
            await msg.ShowWindowAsync();
        }
    }
}