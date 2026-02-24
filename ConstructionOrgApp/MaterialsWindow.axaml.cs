using Avalonia.Controls;
using ConstructionOrgApp.Models;
using MsBox.Avalonia;
using System.Collections.Generic;
using System.Linq;

namespace ConstructionOrgApp
{
    public partial class MaterialsWindow : Window
    {
        private readonly ConstructionOrgDbContext _context;

        public MaterialsWindow()
        {
            InitializeComponent();
            _context = new ConstructionOrgDbContext();
            LoadMaterials();
        }

        private void LoadMaterials()
        {
            try
            {
                // Загружаем материалы и вручную присоединяем остатки
                var materials = _context.Materials.ToList();
                var stockDict = _context.Warehousestocks
                    .ToDictionary(s => s.Materialid, s => s);

                var combined = materials.Select(m => new
                {
                    m.Materialid,
                    m.Name,
                    m.Unit,
                    m.Unitprice,
                    Stock = stockDict.TryGetValue(m.Materialid, out var stock) ? stock : null
                }).ToList();

                DataGridMaterials.ItemsSource = combined;
            }
            catch (System.Exception ex)
            {
                var msg = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка", $"Не удалось загрузить материалы:\n{ex.Message}",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Error);
                _ = msg.ShowWindowAsync();
            }
        }
        private void BtnPurchase_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var win = new PurchaseMaterialWindow();
            win.Show(this);
        }
        private void BtnEditStock_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = DataGridMaterials.SelectedItem;
            if (selected == null)
            {
                var msg = MessageBoxManager.GetMessageBoxStandard("Внимание", "Выберите материал.", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Info);
                _ = msg.ShowWindowAsync();
                return;
            }

            // Извлекаем данные из анонимного объекта
            var materialId = (int)selected.GetType().GetProperty("MaterialId")?.GetValue(selected)!;
            var name = (string)selected.GetType().GetProperty("Name")?.GetValue(selected)!;
            var qty = (decimal?)selected.GetType().GetProperty("Stock")?.GetValue(selected)?.GetType().GetProperty("Quantity")?.GetValue(selected) ?? 0m;

            var editWin = new EditStockWindow(materialId, name, qty);
            editWin.Show(this);
        }
    }
}