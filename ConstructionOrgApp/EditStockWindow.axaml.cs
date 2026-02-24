using Avalonia.Controls;
using ConstructionOrgApp.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionOrgApp
{
    public partial class EditStockWindow : Window
    {
        private readonly int _materialId;
        private readonly ConstructionOrgDbContext _context;

        public EditStockWindow(int materialId, string materialName, decimal currentQty)
        {
            InitializeComponent();
            _materialId = materialId;
            _context = new ConstructionOrgDbContext();
            TxtMaterialName.Text = $"Материал: {materialName}";
            TxtQuantity.Text = currentQty.ToString();
        }

        private async void BtnSave_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (!decimal.TryParse(TxtQuantity.Text, out var newQty) || newQty < 0)
            {
                await ShowError("Укажите корректное количество (≥0).");
                return;
            }

            try
            {
                var stock = await _context.Warehousestocks
                    .FirstOrDefaultAsync(s => s.Materialid == _materialId);
                if (stock != null)
                {
                    stock.Quantity = newQty;
                }
                else
                {
                    _context.Warehousestocks.Add(new Warehousestock
                    {
                        Materialid = _materialId,
                        Quantity = newQty
                    });
                }
                await _context.SaveChangesAsync();

                var msg = MessageBoxManager.GetMessageBoxStandard(
                    "Успех", "Остаток обновлён.", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Info);
                await msg.ShowWindowAsync();
                Close();
            }
            catch (Exception ex)
            {
                await ShowError($"Ошибка: {ex.Message}");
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