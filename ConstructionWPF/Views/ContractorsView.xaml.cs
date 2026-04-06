using ConstructionLib.Models;
using ConstructionLib.Services;
using ConstructionWPF.Dialogs;
using System.Windows;
using System.Windows.Controls;

namespace ConstructionWPF.Views
{
    public partial class ContractorsView : UserControl
    {
        private readonly ContractorService _contractorService;

        public ContractorsView(ContractorService contractorService)
        {
            InitializeComponent();
            _contractorService = contractorService;
            LoadContractors();
        }

        private async void LoadContractors()
        {
            try
            {
                var contractors = await _contractorService.GetAllContractorsAsync();
                ContractorsGrid.ItemsSource = contractors;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки подрядчиков: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ✅ ИСПРАВЛЕНО: Добавление подрядчика
        private async void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new ContractorEditDialog();
                if (dialog.ShowDialog() == true)
                {
                    // Получаем данные из диалога
                    var newContractor = dialog.GetContractor();

                    // ✅ СОХРАНЯЕМ через сервис
                    await _contractorService.AddContractorAsync(newContractor);

                    MessageBox.Show("✅ Подрядчик успешно добавлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем список
                    LoadContractors();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления подрядчика: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ✅ ИСПРАВЛЕНО: Редактирование подрядчика
        private async void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedContractor = ContractorsGrid.SelectedItem as Contractor;
                if (selectedContractor == null)
                {
                    MessageBox.Show("Выберите подрядчика для редактирования", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dialog = new ContractorEditDialog(selectedContractor);
                if (dialog.ShowDialog() == true)
                {
                    // Получаем обновлённые данные
                    var updatedContractor = dialog.GetContractor();
                    // ID уже сохранён внутри диалога

                    // ✅ ОБНОВЛЯЕМ через сервис
                    await _contractorService.UpdateContractorAsync(updatedContractor);

                    MessageBox.Show("✅ Подрядчик успешно обновлён!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем список
                    LoadContractors();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления подрядчика: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ✅ Удаление подрядчика (уже работало правильно)
        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedContractor = ContractorsGrid.SelectedItem as Contractor;
            if (selectedContractor == null)
            {
                MessageBox.Show("Выберите подрядчика для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить подрядчика '{selectedContractor.Name}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _contractorService.DeleteContractorAsync(selectedContractor.Id);
                    LoadContractors();
                    MessageBox.Show("✅ Подрядчик успешно удалён", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления подрядчика: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ✅ Поиск (уже работал правильно)
        private async void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var searchTerm = SearchTextBox.Text;
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    LoadContractors();
                    return;
                }

                var contractors = await _contractorService.SearchContractorsAsync(searchTerm);
                ContractorsGrid.ItemsSource = contractors;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ✅ Обновление (уже работало правильно)
        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadContractors();
        }
    }
}