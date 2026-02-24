using Avalonia.Controls;

namespace ConstructionOrgApp
{
    public partial class ResourcesMainWindow : Window
    {
        public ResourcesMainWindow()
        {
            InitializeComponent();
        }

        private void BtnEmployees_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var win = new EmployeesWindow();
            win.Show(this);
        }

        private void BtnEquipment_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var win = new EquipmentWindow();
            win.Show(this);
        }

        private void BtnMaterials_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var win = new MaterialsWindow();
            win.Show(this);
        }
    }
}