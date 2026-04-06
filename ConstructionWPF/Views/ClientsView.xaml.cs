using ConstructionLib.Models;
using ConstructionLib.Services;
using ConstructionWPF.Dialogs;
using System.Windows;
using System.Windows.Controls;

namespace ConstructionWPF.Views
{
    public partial class ClientsView : UserControl
    {
        private readonly ClientService _clientService;

        public ClientsView(ClientService clientService)
        {
            InitializeComponent();
            _clientService = clientService;
            LoadClients();
        }

        private async void LoadClients()
        {
            try
            {
                var clients = await _clientService.GetAllClientsAsync();
                ClientsGrid.ItemsSource = clients;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ✅ ИСПРАВЛЕНО: Добавление клиента
        private async void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new ClientEditDialog();
                if (dialog.ShowDialog() == true)
                {
                    // ✅ Получаем данные из диалога (метод GetClient())
                    var newClient = dialog.GetClient();

                    // ✅ СОХРАНЯЕМ через сервис
                    await _clientService.AddClientAsync(newClient);

                    MessageBox.Show("✅ Клиент успешно добавлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем список
                    LoadClients();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления клиента: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ✅ ИСПРАВЛЕНО: Редактирование клиента
        private async void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedClient = ClientsGrid.SelectedItem as Client;
                if (selectedClient == null)
                {
                    MessageBox.Show("Выберите клиента для редактирования", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dialog = new ClientEditDialog(selectedClient);
                if (dialog.ShowDialog() == true)
                {
                    // ✅ Получаем обновлённые данные (метод GetClient())
                    // ID уже сохранён внутри диалога, не нужно присваивать отдельно
                    var updatedClient = dialog.GetClient();

                    // ✅ ОБНОВЛЯЕМ через сервис
                    await _clientService.UpdateClientAsync(updatedClient);

                    MessageBox.Show("✅ Клиент успешно обновлён!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем список
                    LoadClients();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления клиента: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ✅ Удаление клиента (уже работало правильно)
        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedClient = ClientsGrid.SelectedItem as Client;
            if (selectedClient == null)
            {
                MessageBox.Show("Выберите клиента для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить клиента '{selectedClient.Name}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _clientService.DeleteClientAsync(selectedClient.Id);
                    LoadClients();
                    MessageBox.Show("✅ Клиент успешно удалён", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления клиента: {ex.Message}", "Ошибка",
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
                    LoadClients();
                    return;
                }

                var clients = await _clientService.SearchClientsAsync(searchTerm);
                ClientsGrid.ItemsSource = clients;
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
            LoadClients();
        }
    }
}