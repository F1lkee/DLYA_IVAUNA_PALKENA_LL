using ConstructionLib.Models;
using System;
using System.Windows;

namespace ConstructionWPF.Dialogs
{
    public partial class MaterialEditDialog : Window
    {
        private readonly Material? _material;

        public MaterialEditDialog()
        {
            InitializeComponent();
            LoadCategories();
        }

        public MaterialEditDialog(Material material) : this()
        {
            _material = material;
            DialogTitle.Text = "Редактирование материала";
            FillForm();
        }

        private void LoadCategories()
        {
            CategoryComboBox.ItemsSource = new[]
            {
                new { Id = 1, Name = "Бетон и раствор" },
                new { Id = 2, Name = "Кирпич и блоки" },
                new { Id = 3, Name = "Арматура" },
                new { Id = 4, Name = "Древесина" },
                new { Id = 5, Name = "Отделочные материалы" },
                new { Id = 6, Name = "Электрика" },
                new { Id = 7, Name = "Сантехника" }
            };
            CategoryComboBox.DisplayMemberPath = "Name";
            CategoryComboBox.SelectedValuePath = "Id";
            CategoryComboBox.SelectedIndex = 0;

            SupplierComboBox.ItemsSource = new[]
            {
                new { Id = 1, Name = "ООО СтройСнаб" },
                new { Id = 2, Name = "ИП Петров" },
                new { Id = 3, Name = "ООО МеталлТорг" },
                new { Id = 4, Name = "ЗАО БетонСервис" }
            };
            SupplierComboBox.DisplayMemberPath = "Name";
            SupplierComboBox.SelectedValuePath = "Id";
            SupplierComboBox.SelectedIndex = -1;
        }

        private void FillForm()
        {
            if (_material == null) return;

            NameTextBox.Text = _material.Name;
            ArticleTextBox.Text = _material.Article;
            DescriptionTextBox.Text = _material.Description;

            if (_material.CategoryId > 0)
            {
                CategoryComboBox.SelectedValue = _material.CategoryId;
            }

            UnitTextBox.Text = _material.Unit ?? "";
            StockTextBox.Text = _material.StockQuantity.ToString();
            MinStockTextBox.Text = _material.MinStockLevel.ToString();
            PriceTextBox.Text = _material.UnitPrice.ToString();

            if (_material.SupplierId.HasValue && _material.SupplierId > 0)
            {
                SupplierComboBox.SelectedValue = _material.SupplierId.Value;
            }
            else
            {
                SupplierComboBox.SelectedIndex = -1;
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Название материала обязательно", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(ArticleTextBox.Text))
            {
                MessageBox.Show("Артикул материала обязателен", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        public Material GetMaterial()
        {
            var material = _material ?? new Material();

            material.Name = NameTextBox.Text.Trim();
            material.Article = ArticleTextBox.Text.Trim();
            material.Description = DescriptionTextBox.Text?.Trim();

            material.CategoryId = CategoryComboBox.SelectedValue != null
                ? (int)CategoryComboBox.SelectedValue
                : 1;

            material.Unit = UnitTextBox.Text?.Trim();

            material.StockQuantity = int.TryParse(StockTextBox.Text, out var stock)
                ? stock
                : 0;

            material.MinStockLevel = int.TryParse(MinStockTextBox.Text, out var min)
                ? min
                : 0;

            material.UnitPrice = decimal.TryParse(PriceTextBox.Text, out var price)
                ? price
                : 0;

            // ✅ Исправлено: надёжное получение SupplierId
            var selectedSupplier = SupplierComboBox.SelectedValue;
            if (selectedSupplier is int supplierId)
            {
                material.SupplierId = supplierId;
            }
            else if (selectedSupplier != null && int.TryParse(selectedSupplier.ToString(), out var parsedId))
            {
                material.SupplierId = parsedId;
            }
            else
            {
                material.SupplierId = null;
            }

            return material;
        }
    }
}