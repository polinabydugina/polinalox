using Avalonia.Controls;
using ConstructionOrgApp.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionOrgApp
{
    public partial class PurchaseMaterialWindow : Window
    {
        private readonly ConstructionOrgDbContext _context;
        private decimal _unitPrice = 0;

        public PurchaseMaterialWindow()
        {
            InitializeComponent();
            _context = new ConstructionOrgDbContext();
            LoadMaterials();
            LoadProjects();
            TxtQuantity.Text = "0";
        }

        private void LoadMaterials()
        {
            var materials = _context.Materials.ToList();
            ComboMaterials.ItemsSource = materials; 
            ComboMaterials.DisplayMemberBinding = new Avalonia.Data.Binding("Name");
            ComboMaterials.SelectionChanged += (s, e) =>
            {
                if (ComboMaterials.SelectedItem is Material m)
                {
                    _unitPrice = m.Unitprice; 
                    UpdateTotal();
                }
            };
        }

        private void LoadProjects()
        {
            var projects = _context.Projects.Select(p => new { p.ProjectId, p.Name }).ToList();
            ComboProjects.ItemsSource = projects; 
            ComboProjects.DisplayMemberBinding = new Avalonia.Data.Binding("Name");
        }

        private void UpdateTotal()
        {
            if (decimal.TryParse(TxtQuantity.Text, out var qty))
            {
                var total = qty * _unitPrice;
                TxtTotalCost.Text = $"Итого: {total:F2} ₽";
            }
        }

        private async void BtnPurchase_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (ComboMaterials.SelectedItem == null)
            {
                await ShowError("Выберите материал.");
                return;
            }

            if (!decimal.TryParse(TxtQuantity.Text, out var quantity) || quantity <= 0)
            {
                await ShowError("Укажите корректное количество (>0).");
                return;
            }

            var material = (Material)ComboMaterials.SelectedItem;
            var projectId = (ComboProjects.SelectedItem as dynamic)?.ProjectId as int?;

            var totalCost = quantity * material.Unitprice;

            try
            {
                var purchase = new Purchase
                {
                    Materialid = material.Materialid,
                    Projectid = projectId,
                    Quantity = quantity,
                    Totalcost = totalCost,
                    Purchasedate = DateOnly.FromDateTime(DateTime.Today)
                };

                _context.Purchases.Add(purchase);
                await _context.SaveChangesAsync();

                // Обновим склад
                var stock = await _context.Warehousestocks
                    .FirstOrDefaultAsync(s => s.Materialid == material.Materialid);
                if (stock != null)
                {
                    stock.Quantity += quantity;
                }
                else
                {
                    _context.Warehousestocks.Add(new Warehousestock
                    {
                        Materialid = material.Materialid,
                        Quantity = quantity
                    });
                }
                await _context.SaveChangesAsync();

                var msg = MessageBoxManager.GetMessageBoxStandard(
                    "Успех", "Закупка оформлена, остатки обновлены.",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok,
                    MsBox.Avalonia.Enums.Icon.Info);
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