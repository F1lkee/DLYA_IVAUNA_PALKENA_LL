using ConstructionLib.Models;
using ConstructionLib.Services;
using ConstructionWPF.Dialogs;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ConstructionWPF.Views
{
    public partial class EmployeesView : UserControl
    {
        private readonly EmployeeService _employeeService;

        public EmployeesView(EmployeeService employeeService)
        {
            InitializeComponent();
            _employeeService = employeeService;
            LoadEmployees();
        }

        private async void LoadEmployees()
        {
            try
            {
                var employees = await _employeeService.GetAllEmployeesAsync();
                EmployeesGrid.ItemsSource = employees;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new EmployeeEditDialog();
                if (dialog.ShowDialog() == true)
                {
                    var newEmployee = dialog.GetEmployee();
                    await _employeeService.CreateEmployeeAsync(newEmployee);
                    MessageBox.Show("✅ Сотрудник успешно добавлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadEmployees();
                }
            }
            catch (Exception ex)
            {
                string errorMessage = $"Ошибка добавления сотрудника: {ex.Message}";

                if (ex.InnerException != null)
                {
                    errorMessage += $"\n\nВнутренняя ошибка: {ex.InnerException.Message}";
                }

                MessageBox.Show(errorMessage, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedEmployee = EmployeesGrid.SelectedItem as Employee;
                if (selectedEmployee == null)
                {
                    MessageBox.Show("Выберите сотрудника для редактирования", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dialog = new EmployeeEditDialog(selectedEmployee);
                if (dialog.ShowDialog() == true)
                {
                    var updatedEmployee = dialog.GetEmployee();
                    await _employeeService.UpdateEmployeeAsync(updatedEmployee);
                    MessageBox.Show("✅ Сотрудник успешно обновлён!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadEmployees();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления сотрудника: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedEmployee = EmployeesGrid.SelectedItem as Employee;
            if (selectedEmployee == null)
            {
                MessageBox.Show("Выберите сотрудника для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить сотрудника '{selectedEmployee.FullName}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _employeeService.DeleteEmployeeAsync(selectedEmployee.Id);
                    LoadEmployees();
                    MessageBox.Show("✅ Сотрудник успешно удалён", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления сотрудника: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void BtnTerminate_Click(object sender, RoutedEventArgs e)
        {
            var selectedEmployee = EmployeesGrid.SelectedItem as Employee;
            if (selectedEmployee == null)
            {
                MessageBox.Show("Выберите сотрудника", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Уволить сотрудника '{selectedEmployee.FullName}'?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _employeeService.TerminateEmployeeAsync(selectedEmployee.Id);
                    LoadEmployees();
                    MessageBox.Show("✅ Сотрудник уволен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var searchTerm = SearchTextBox.Text;
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    LoadEmployees();
                    return;
                }

                var employees = await _employeeService.GetAllEmployeesAsync();
                var filtered = employees.Where(emp =>
                    emp.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    emp.Phone.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));

                EmployeesGrid.ItemsSource = filtered;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadEmployees();
        }
    }
}