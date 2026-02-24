using Avalonia.Controls;

namespace ConstructionOrgApp
{
    public partial class ReportsMainWindow : Window
    {
        public ReportsMainWindow()
        {
            InitializeComponent();
        }

        private void BtnStaffLoad_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var win = new StaffLoadReportWindow();
             win.Show(this);
        }

        private void BtnEquipmentUsage_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var win = new EquipmentUsageReportWindow();
            win.Show(this);
        }

        private void BtnFinancialSummary_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var win = new FinancialSummaryReportWindow();
            win.Show(this);
        }
    }
}