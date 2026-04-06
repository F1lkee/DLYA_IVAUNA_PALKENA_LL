using ConstructionLib.Services;
using ConstructionWPF.Views;
using System.Windows;
using System.Windows.Controls;

namespace ConstructionWPF
{
    public partial class MainWindow : Window
    {
        private readonly ProjectService _projectService;
        private readonly ClientService _clientService;
        private readonly ContractorService _contractorService;
        private readonly EmployeeService _employeeService;
        private readonly MaterialService _materialService;

        public string CurrentDate => DateTime.Now.ToString("dd.MM.yyyy");

        public MainWindow(
            ProjectService projectService,
            ClientService clientService,
            ContractorService contractorService,
            EmployeeService employeeService,
            MaterialService materialService)
        {
            InitializeComponent();
            DataContext = this;

            _projectService = projectService;
            _clientService = clientService;
            _contractorService = contractorService;
            _employeeService = employeeService;
            _materialService = materialService;

            LoadDashboard();
        }

        private void LoadDashboard()
        {
            PageTitle.Text = "Панель управления";
            var dashboard = new DashboardView(_projectService, _materialService);
            MainContent.Content = dashboard;
        }

        private void BtnProjects_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Управление проектами";
            var projectsView = new ProjectsView(_projectService, _clientService, _contractorService, _employeeService);
            MainContent.Content = projectsView;
        }

        private void BtnClients_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Клиенты";
            var clientsView = new ClientsView(_clientService);
            MainContent.Content = clientsView;
        }

        private void BtnContractors_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Подрядчики";
            var contractorsView = new ContractorsView(_contractorService);
            MainContent.Content = contractorsView;
        }

        private void BtnEmployees_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Сотрудники";
            var employeesView = new EmployeesView(_employeeService);
            MainContent.Content = employeesView;
        }

        private void BtnMaterials_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Материалы";
            var materialsView = new MaterialsView(_materialService);
            MainContent.Content = materialsView;
        }

        // --- Новые разделы ---

        private void BtnGantt_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Диаграмма Ганта";
            MainContent.Content = new GanttChartView();
        }

        private void BtnDependencies_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Зависимости между этапами";
            MainContent.Content = new DependenciesView();
        }

        private void BtnKS2_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Акты выполненных работ (КС-2/КС-3)";
            MainContent.Content = new KS2View();
        }

        private void BtnMaterialMovements_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Движение материалов";
            MainContent.Content = new MaterialMovementsView();
        }

        private void BtnAnalytics_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Аналитика и прогнозы";
            MainContent.Content = new AnalyticsDashboardView();
        }

        private void BtnStatistics_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Статистика";
            var statisticsView = new StatisticsView(_projectService);
            MainContent.Content = statisticsView;
        }
    }
}
