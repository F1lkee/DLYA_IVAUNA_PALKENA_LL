using ConstructionLib.Models;
using ConstructionLib.Services;
using ConstructionWPF.Dialogs;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ConstructionWPF.Views
{
    public partial class MaterialsView : UserControl
    {
        private readonly MaterialService _materialService;

        public MaterialsView(MaterialService materialService)
        {
            InitializeComponent();
            _materialService = materialService;
            LoadMaterials();
        }

        private async void LoadMaterials()
        {
            try
            {
                var materials = await _materialService.GetAllMaterialsAsync();
                MaterialsGrid.ItemsSource = materials;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материалов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ✅ ИСПРАВЛЕНО: Добавление материала
        private async void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new MaterialEditDialog();
                if (dialog.ShowDialog() == true)
                {
                    // Получаем данные из диалога
                    var newMaterial = dialog.GetMaterial();

                    // ✅ СОХРАНЯЕМ через сервис
                    await _materialService.CreateMaterialAsync(newMaterial);

                    MessageBox.Show("✅ Материал успешно добавлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем список
                    LoadMaterials();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления материала: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ✅ ИСПРАВЛЕНО: Редактирование материала
        private async void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedMaterial = MaterialsGrid.SelectedItem as Material;
                if (selectedMaterial == null)
                {
                    MessageBox.Show("Выберите материал для редактирования", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dialog = new MaterialEditDialog(selectedMaterial);
                if (dialog.ShowDialog() == true)
                {
                    // Получаем обновлённые данные
                    var updatedMaterial = dialog.GetMaterial();

                    // ✅ ОБНОВЛЯЕМ через сервис
                    await _materialService.UpdateMaterialAsync(updatedMaterial);

                    MessageBox.Show("✅ Материал успешно обновлён!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем список
                    LoadMaterials();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления материала: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ✅ Удаление материала
        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedMaterial = MaterialsGrid.SelectedItem as Material;
            if (selectedMaterial == null)
            {
                MessageBox.Show("Выберите материал для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить материал '{selectedMaterial.Name}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _materialService.DeleteMaterialAsync(selectedMaterial.Id);
                    LoadMaterials();
                    MessageBox.Show("✅ Материал успешно удалён", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления материала: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ✅ Фильтр: материалы с низким остатком
        private async void BtnLowStock_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var lowStockMaterials = await _materialService.GetLowStockMaterialsAsync();
                MaterialsGrid.ItemsSource = lowStockMaterials;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ✅ Поиск материалов
        private async void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var searchTerm = SearchTextBox.Text;
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    LoadMaterials();
                    return;
                }

                var materials = await _materialService.SearchMaterialsAsync(searchTerm);
                MaterialsGrid.ItemsSource = materials;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ✅ Обновление списка
        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadMaterials();
        }
    }
}