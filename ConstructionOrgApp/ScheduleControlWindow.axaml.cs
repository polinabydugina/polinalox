using Avalonia.Controls;
using ConstructionOrgApp.Models;
using MsBox.Avalonia.Enums;
using MsBox.Avalonia;
using System;
using System.Linq;

namespace ConstructionOrgApp
{
    public partial class ScheduleControlWindow : Window
    {
        private readonly int _projectId;
        private readonly ConstructionOrgDbContext _context;

        public ScheduleControlWindow(int projectId, string projectName)
        {
            InitializeComponent();
            _projectId = projectId;
            _context = new ConstructionOrgDbContext();
            TxtProjectName.Text = projectName;
            LoadStages();
        }

        private void LoadStages()
        {
            try
            {
                var stages = _context.Projectstages
                    .Where(s => s.Projectid == _projectId)
                    .ToList();

                var today = DateOnly.FromDateTime(DateTime.Today);
                var report = stages.Select(s => {
                    // Расчёт задержки
                    int delayDays = 0;
                    if (s.Status != "Completed" && s.Plannedenddate.HasValue)
                    {
                        var plannedEnd = s.Plannedenddate.Value;
                        if (today > plannedEnd)
                            delayDays = today.DayNumber - plannedEnd.DayNumber;
                    }

                    // Цвет для "диаграммы Ганта"
                    Avalonia.Media.IBrush color;
                    if (s.Status == "Completed")
                        color = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Green);
                    else if (delayDays > 0)
                        color = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Red);
                    else if (s.Status == "InProgress")
                        color = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.LightBlue);
                    else
                        color = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.LightGray);

                    return new
                    {
                        s.Stageid,
                        s.Name,
                        s.Plannedstartdate,
                        s.Plannedenddate,
                        s.Actualstartdate,
                        s.Actualenddate,
                        s.Status,
                        DelayDays = delayDays,
                        GanttColor = color
                    };
                }).ToList();

                DataGridStages.ItemsSource = report;
            }
            catch (Exception ex)
            {
                var msg = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка", $"Не удалось загрузить этапы:\n{ex.Message}",
                    ButtonEnum.Ok);
                _ = msg.ShowWindowAsync();
            }
        }

        private void BtnNotifications_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var notifications = _context.Projectstages
                .Where(s => s.Projectid == _projectId && s.Status != "Completed" && s.Plannedenddate.HasValue)
                .ToList();

            var today = DateOnly.FromDateTime(DateTime.Today);
            var upcoming = notifications.Where(s => s.Plannedenddate.Value >= today && s.Plannedenddate.Value <= today.AddDays(3)).ToList();
            var overdue = notifications.Where(s => s.Plannedenddate.Value < today).ToList();

            string message = "";
            if (overdue.Any())
                message += $"⚠️ Просрочено этапов: {overdue.Count}\n";
            if (upcoming.Any())
                message += $"🔔 Ближайшие этапы (в течение 3 дней): {upcoming.Count}\n";

            if (string.IsNullOrEmpty(message))
                message = "Нет активных уведомлений.";

            var msgBox = MessageBoxManager.GetMessageBoxStandard(
                "Уведомления", message, ButtonEnum.Ok);
            _ = msgBox.ShowWindowAsync();
        }
    }
}