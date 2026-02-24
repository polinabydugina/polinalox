using Avalonia.Controls;
using ConstructionOrgApp.Models;
using MsBox.Avalonia;
using System.Linq;

namespace ConstructionOrgApp
{
    public partial class EquipmentWindow : Window
    {
        private readonly ConstructionOrgDbContext _context;

        public EquipmentWindow()
        {
            InitializeComponent();
            _context = new ConstructionOrgDbContext();
            LoadEquipment();
        }

        private void LoadEquipment()
        {
            try
            {
                var equipment = _context.Equipment.ToList();
                DataGridEquipment.ItemsSource = equipment;
            }
            catch (System.Exception ex)
            {
                var msg = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка", $"Не удалось загрузить оборудование:\n{ex.Message}",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                _ = msg.ShowWindowAsync();
            }
        }
    }
}