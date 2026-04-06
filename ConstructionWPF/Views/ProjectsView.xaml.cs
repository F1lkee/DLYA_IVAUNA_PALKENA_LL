using ConstructionLib.Models;
using ConstructionLib.Services;
using ConstructionWPF.Dialogs;
using System.Windows;
using System.Windows.Controls;

namespace ConstructionWPF.Views
{
    public partial class ProjectsView : UserControl
    {
        private readonly ProjectService _projectService;
        private readonly ClientService? _clientService;
        private readonly ContractorService? _contractorService;
        private readonly EmployeeService? _employeeService;

        public ProjectsView(ProjectService projectService,
            ClientService? clientService = null,
            ContractorService? contractorService = null,
            EmployeeService? employeeService = null)
        {
            InitializeComponent();
            _projectService = projectService;
            _clientService = clientService;
            _contractorService = contractorService;
            _employeeService = employeeService;
            LoadProjects();
        }

        private async void LoadProjects()
        {
            try
            {
                var projects = await _projectService.GetAllProjectsAsync();
                ProjectsGrid.ItemsSource = projects;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки проектов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new ProjectEditDialog(_projectService, _clientService, _contractorService, _employeeService);
                if (dialog.ShowDialog() == true)
                {
                    var newProject = dialog.GetProject();
                    await _projectService.CreateProjectAsync(newProject);
                    MessageBox.Show("✅ Проект успешно добавлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadProjects();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления проекта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedProject = ProjectsGrid.SelectedItem as Project;
                if (selectedProject == null)
                {
                    MessageBox.Show("Выберите проект для редактирования", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dialog = new ProjectEditDialog(selectedProject, _projectService, _clientService, _contractorService, _employeeService);
                if (dialog.ShowDialog() == true)
                {
                    var updatedProject = dialog.GetProject();
                    await _projectService.UpdateProjectAsync(updatedProject);
                    MessageBox.Show("✅ Проект успешно обновлён!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadProjects();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления проекта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedProject = ProjectsGrid.SelectedItem as Project;
            if (selectedProject == null)
            {
                MessageBox.Show("Выберите проект для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить проект '{selectedProject.Name}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _projectService.DeleteProjectAsync(selectedProject.Id);
                    LoadProjects();
                    MessageBox.Show("✅ Проект успешно удалён", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления проекта: {ex.Message}", "Ошибка",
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
                    LoadProjects();
                    return;
                }

                var projects = await _projectService.GetAllProjectsAsync();
                var filtered = projects.Where(p =>
                    p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    p.Client?.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true);

                ProjectsGrid.ItemsSource = filtered;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadProjects();
        }
    }
}