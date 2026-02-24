using Avalonia.Controls;
using ConstructionOrgApp.Models;
using MsBox.Avalonia;
using System.Linq;

namespace ConstructionOrgApp
{
    public partial class ProjectStagesWindow : Window
    {
        private readonly int _projectId;
        private readonly ConstructionOrgDbContext _context;

        public string ProjectName { get; }

        public ProjectStagesWindow(int projectId, string projectName)
        {
            InitializeComponent();
            _projectId = projectId;
            ProjectName = projectName;
            Title = $"Этапы проекта: {projectName}";
            _context = new ConstructionOrgDbContext();
            LoadStages();
        }

        private void LoadStages()
        {
            try
            {
                var stages = _context.Projectstages
                    .Where(s => s.Projectid == _projectId)
                    .ToList();

                DataGridStages.ItemsSource = stages;
            }
            catch (System.Exception ex)
            {
                var msgBox = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка", $"Не удалось загрузить этапы:\n{ex.Message}",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                _ = msgBox.ShowWindowAsync();
            }
        }
    }
}