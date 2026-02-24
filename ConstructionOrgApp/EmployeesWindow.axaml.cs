using Avalonia.Controls;
using ConstructionOrgApp.Models;
using MsBox.Avalonia;
using System.Linq;

namespace ConstructionOrgApp
{
    public partial class EmployeesWindow : Window
    {
        private readonly ConstructionOrgDbContext _context;
        private System.Collections.Generic.List<Employee> _employees;

        public EmployeesWindow()
        {
            InitializeComponent();
            _context = new ConstructionOrgDbContext();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                _employees = _context.Employees.ToList();
                DataGridEmployees.ItemsSource = _employees;
            }
            catch (System.Exception ex)
            {
                var msg = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка", $"Не удалось загрузить сотрудников:\n{ex.Message}",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                _ = msg.ShowWindowAsync();
            }
        }

        
        private void BtnAssignToProject_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = DataGridEmployees.SelectedItem as Employee;
            if (selected == null)
            {
                var msg = MessageBoxManager.GetMessageBoxStandard(
                    "Внимание", "Выберите сотрудника.", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Info);
                _ = msg.ShowWindowAsync();
                return;
            }

            var assignWindow = new AssignEmployeeWindow(selected.Employeeid, selected.Fullname);
            assignWindow.Show(this);
        }
        private void TxtSearchEmployee_TextChanged(object sender, Avalonia.Controls.TextChangedEventArgs e)
        {
            var query = TxtSearchEmployee.Text?.ToLower() ?? "";
            var filtered = string.IsNullOrWhiteSpace(query)
                ? _employees
                : _employees.Where(emp => emp.Fullname.ToLower().Contains(query)).ToList();
            DataGridEmployees.ItemsSource = filtered;
        }
    }
}