using Avalonia.Controls;
using ConstructionOrgApp.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia.Enums;
using MsBox.Avalonia;
using System.Collections.Generic;
using System.Linq;
using System;

namespace ConstructionOrgApp
{
    public partial class MainWindow : Window
    {
        private ConstructionOrgDbContext _context;
        private List<Project> _projects;

        public MainWindow()
        {
            InitializeComponent();
            _context = new ConstructionOrgDbContext();
            DataGridProjects.SelectionChanged += DataGridProjects_SelectionChanged;
            LoadProjects();
        }

        private void LoadProjects()
        {
            try
            {
                _projects = _context.Projects
                    .Include(p => p.Customer)
                    .ToList();

                DataGridProjects.ItemsSource = _projects;
            }
            catch (System.Exception ex)
            {
                var msgBox = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка загрузки",
                    $"Не удалось загрузить проекты:\n{ex.Message}",
                    ButtonEnum.Ok);
                _ = msgBox.ShowWindowAsync();
            }
        }

        private void DataGridProjects_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAssignedEmployees();
        }

        private void LoadAssignedEmployees()
        {
            var selected = DataGridProjects.SelectedItem as Project;
            if (selected == null)
            {
                DataGridAssignedEmployees.ItemsSource = null;
                return;
            }

            try
            {
                var employees = _context.Employeeassignments
                    .Where(a => a.Projectid == selected.ProjectId)
                    .Include(a => a.Employee)
                    .Select(a => new
                    {
                        FullName = a.Employee.Fullname,
                        Position = a.Employee.Position,
                        Qualification = a.Employee.Qualification,
                        HourlyRate = a.Employee.Hourlyrate,
                        AssignedFrom = a.Assignedfrom.HasValue ? (DateTime?)a.Assignedfrom.Value.ToDateTime(TimeOnly.MinValue) : null,
                        AssignedTo = a.Assignedto.HasValue ? (DateTime?)a.Assignedto.Value.ToDateTime(TimeOnly.MinValue) : null
                    })
                    .ToList();

                DataGridAssignedEmployees.ItemsSource = employees;
            }
            catch (System.Exception ex)
            {
                var msgBox = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка", $"Не удалось загрузить сотрудников:\n{ex.Message}",
                    ButtonEnum.Ok);
                _ = msgBox.ShowWindowAsync();
            }
        }

        // Обработчики кнопок (остаются без изменений)
        private void BtnShowStages_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = DataGridProjects.SelectedItem as Project;
            if (selected == null)
            {
                var msgBox = MessageBoxManager.GetMessageBoxStandard(
                    "Внимание", "Выберите проект в списке.", ButtonEnum.Ok);
                _ = msgBox.ShowWindowAsync();
                return;
            }
            var stageWindow = new ProjectStagesWindow(selected.ProjectId, selected.Name);
            stageWindow.Show();
        }

        private void BtnManageResources_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var resourcesWindow = new ResourcesMainWindow();
            resourcesWindow.Show();
        }

        private void BtnFinancials_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = DataGridProjects.SelectedItem as Project;
            if (selected == null)
            {
                var msg = MessageBoxManager.GetMessageBoxStandard("Внимание", "Выберите проект.", ButtonEnum.Ok);
                _ = msg.ShowWindowAsync();
                return;
            }
            var win = new FinancialReportWindow(selected.ProjectId, selected.Name);
            win.Show();
        }

        private void BtnDocuments_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = DataGridProjects.SelectedItem as Project;
            if (selected == null)
            {
                var msg = MessageBoxManager.GetMessageBoxStandard("Внимание", "Выберите проект.", ButtonEnum.Ok);
                _ = msg.ShowWindowAsync();
                return;
            }
            var win = new DocumentsWindow(selected.ProjectId, selected.Name);
            win.Show();
        }

        private void BtnScheduleControl_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = DataGridProjects.SelectedItem as Project;
            if (selected == null)
            {
                var msg = MessageBoxManager.GetMessageBoxStandard("Внимание", "Выберите проект.", ButtonEnum.Ok);
                _ = msg.ShowWindowAsync();
                return;
            }
            var win = new ScheduleControlWindow(selected.ProjectId, selected.Name);
            win.Show(this);
        }
    }
}