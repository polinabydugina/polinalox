using Avalonia.Controls;
using ConstructionOrgApp.Models;
using System.Linq;
using System.Collections.Generic;
using MsBox.Avalonia.Enums;
using MsBox.Avalonia;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ConstructionOrgApp
{
    public partial class DocumentsWindow : Window
    {
        private readonly int _projectId;
        private readonly ConstructionOrgDbContext _context;
        private List<Document> _allDocuments;

        public DocumentsWindow(int projectId, string projectName)
        {
            InitializeComponent();
            _projectId = projectId;
            _context = new ConstructionOrgDbContext();
            TxtProjectName.Text = projectName;
            LoadDocuments();
        }

        private async void LoadDocuments()
        {
            try
            {
                _allDocuments = await _context.Documents
                    .Where(d => d.Projectid == _projectId)
                    .ToListAsync();
                DataGridDocuments.ItemsSource = _allDocuments;
            }
            catch (System.Exception ex)
            {
                await ShowError($"Ошибка загрузки документов: {ex.Message}");
            }
        }

        private void TxtSearchDoc_TextChanged(object sender, Avalonia.Controls.TextChangedEventArgs e)
        {
            var query = TxtSearchDoc.Text?.ToLower() ?? "";
            var filtered = string.IsNullOrWhiteSpace(query)
                ? _allDocuments
                : _allDocuments.Where(d =>
                    d.Title.ToLower().Contains(query) ||
                    d.Documenttype.ToLower().Contains(query))
                  .ToList();
            DataGridDocuments.ItemsSource = filtered;
        }

        private void BtnAddDoc_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var addWin = new AddDocumentWindow(_projectId);
            addWin.Closed += (s, args) => LoadDocuments();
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