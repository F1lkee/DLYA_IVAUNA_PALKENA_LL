using ConstructionLib.Models;
using ConstructionLib.Services;
using System;
using System.Windows;

namespace ConstructionWPF.Dialogs
{
    public partial class ProjectEditDialog : Window
    {
        private readonly Project? _project;
        private readonly ProjectService? _projectService;
        private readonly ClientService? _clientService;
        private readonly ContractorService? _contractorService;
        private readonly EmployeeService? _employeeService;

        public ProjectEditDialog(ProjectService? projectService = null,
            ClientService? clientService = null,
            ContractorService? contractorService = null,
            EmployeeService? employeeService = null)
        {
            InitializeComponent();
            _projectService = projectService;
            _clientService = clientService;
            _contractorService = contractorService;
            _employeeService = employeeService;
            LoadTypes();
            LoadStatuses();
            LoadClients();
            LoadContractors();
            LoadManagers();
        }

        public ProjectEditDialog(Project project,
            ProjectService? projectService = null,
            ClientService? clientService = null,
            ContractorService? contractorService = null,
            EmployeeService? employeeService = null) : this(projectService, clientService, contractorService, employeeService)
        {
            _project = project;
            DialogTitle.Text = "Редактирование проекта";
            FillForm();
        }

        private void LoadTypes()
        {
            TypeComboBox.ItemsSource = new[]
            {
                new { Id = 1, Name = "Жилое здание" },
                new { Id = 2, Name = "Офисное здание" },
                new { Id = 3, Name = "Торговый центр" },
                new { Id = 4, Name = "Производственное здание" },
                new { Id = 5, Name = "Инфраструктура" },
                new { Id = 6, Name = "Другое" }
            };
            TypeComboBox.DisplayMemberPath = "Name";
            TypeComboBox.SelectedValuePath = "Id";
            TypeComboBox.SelectedIndex = 0;
        }

        private void LoadStatuses()
        {
            StatusComboBox.ItemsSource = new[]
            {
                new { Value = ProjectStatus.Planning, Name = "📋 Планирование" },
                new { Value = ProjectStatus.InProgress, Name = "🔨 В работе" },
                new { Value = ProjectStatus.Active, Name = "✓ Активен" },
                new { Value = ProjectStatus.OnHold, Name = "⏸ На паузе" },
                new { Value = ProjectStatus.Completed, Name = "✅ Завершён" },
                new { Value = ProjectStatus.Cancelled, Name = "✗ Отменён" }
            };
            StatusComboBox.DisplayMemberPath = "Name";
            StatusComboBox.SelectedValuePath = "Value";
            StatusComboBox.SelectedIndex = 0;
        }

        private async void LoadClients()
        {
            if (_clientService == null) return;

            try
            {
                var clients = await _clientService.GetAllClientsAsync();
                ClientComboBox.ItemsSource = clients;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Ошибка загрузки клиентов: {ex.Message}");
            }
        }

        private async void LoadContractors()
        {
            if (_contractorService == null) return;

            try
            {
                var contractors = await _contractorService.GetAllContractorsAsync();
                ContractorComboBox.ItemsSource = contractors;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Ошибка загрузки подрядчиков: {ex.Message}");
            }
        }

        private async void LoadManagers()
        {
            if (_employeeService == null) return;

            try
            {
                var employees = await _employeeService.GetAllEmployeesAsync();
                ManagerComboBox.ItemsSource = employees;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Ошибка загрузки менеджеров: {ex.Message}");
            }
        }

        private void FillForm()
        {
            if (_project == null) return;

            NameTextBox.Text = _project.Name;

            if (_project.ProjectTypeId > 0)
                TypeComboBox.SelectedValue = _project.ProjectTypeId;

            if (_project.ClientId > 0)
                ClientComboBox.SelectedValue = _project.ClientId;

            if (_project.GeneralContractorId.HasValue && _project.GeneralContractorId > 0)
                ContractorComboBox.SelectedValue = _project.GeneralContractorId;

            if (_project.ProjectManagerId.HasValue && _project.ProjectManagerId > 0)
                ManagerComboBox.SelectedValue = _project.ProjectManagerId;

            StartDatePicker.SelectedDate = _project.StartDate.Date;

            if (_project.EndDate.HasValue)
                EndDatePicker.SelectedDate = _project.EndDate.Value.Date;

            StatusComboBox.SelectedValue = _project.Status;
            DescriptionTextBox.Text = _project.Description;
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
                MessageBox.Show("Название проекта обязательно", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TypeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите тип проекта", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        public Project GetProject()
        {
            var project = _project ?? new Project();

            project.Name = NameTextBox.Text.Trim();
            project.ProjectTypeId = TypeComboBox.SelectedValue != null
                ? (int)TypeComboBox.SelectedValue
                : 1;

            project.ClientId = ClientComboBox.SelectedValue != null
                ? (int)ClientComboBox.SelectedValue
                : 1;

            project.GeneralContractorId = ContractorComboBox.SelectedValue != null
                ? (int?)ContractorComboBox.SelectedValue
                : null;

            project.ProjectManagerId = ManagerComboBox.SelectedValue != null
                ? (int?)ManagerComboBox.SelectedValue
                : null;

            if (StartDatePicker.SelectedDate.HasValue)
            {
                var date = StartDatePicker.SelectedDate.Value;
                project.StartDate = new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, DateTimeKind.Utc);
            }

            if (EndDatePicker.SelectedDate.HasValue)
            {
                var date = EndDatePicker.SelectedDate.Value;
                project.EndDate = new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, DateTimeKind.Utc);
            }
            else
            {
                project.EndDate = null;
            }

            project.Status = StatusComboBox.SelectedValue != null
                ? (ProjectStatus)StatusComboBox.SelectedValue
                : ProjectStatus.Active;

            project.Description = DescriptionTextBox.Text?.Trim();

            return project;
        }
    }
}