using Avalonia.Controls;
using ConstructionOrgApp.Models;
using MsBox.Avalonia;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionOrgApp
{
    public partial class AssignEmployeeWindow : Window
    {
        private readonly int _employeeId;
        private readonly ConstructionOrgDbContext _context;

        public string EmployeeName { get; }
       
        public AssignEmployeeWindow()
        {
            InitializeComponent();
        }

        
        public AssignEmployeeWindow(int employeeId, string fullName) : this()
        {
            _employeeId = employeeId;
            EmployeeName = fullName;
            Title = $"Назначение: {fullName}";
            _context = new ConstructionOrgDbContext();
            LoadProjects();
        }

        private void LoadProjects()
        {
            var projects = _context.Projects.Select(p => new { p.ProjectId, p.Name }).ToList();
            ComboProjects.ItemsSource = projects;
            ComboProjects.DisplayMemberBinding = new Avalonia.Data.Binding("Name");
        }

        private async void BtnAssign_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (ComboProjects.SelectedItem == null)
            {
                await ShowError("Выберите проект.");
                return;
            }

            if (!DatePickerFrom.SelectedDate.HasValue || !DatePickerTo.SelectedDate.HasValue)
            {
                await ShowError("Укажите даты назначения.");
                return;
            }

          
            var from = DateOnly.FromDateTime(DatePickerFrom.SelectedDate.Value.DateTime);
            var to = DateOnly.FromDateTime(DatePickerTo.SelectedDate.Value.DateTime);

            var projectId = ((dynamic)ComboProjects.SelectedItem).ProjectId;
            

            if (from > to)
            {
                await ShowError("Дата начала не может быть позже даты окончания.");
                return;
            }

            try
            {
                var assignment = new Employeeassignment
                {
                    Employeeid = _employeeId,
                    Projectid = projectId,
                    Assignedfrom = from,
                    Assignedto = to,
                    Hoursworked = 0
                };

                _context.Employeeassignments.Add(assignment);
                await _context.SaveChangesAsync();

                var msg = MessageBoxManager.GetMessageBoxStandard(
                    "Успех", "Сотрудник успешно назначен на проект.",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Info);
                await msg.ShowWindowAsync();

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
                "Ошибка", message,
                MsBox.Avalonia.Enums.ButtonEnum.Ok,
                MsBox.Avalonia.Enums.Icon.Error);
            await msg.ShowWindowAsync();
        }
    }
}