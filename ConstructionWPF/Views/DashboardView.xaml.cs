using ConstructionLib.Models;
using ConstructionLib.Services;
using ConstructionWPF.Dialogs;
using System.Windows;
using System.Windows.Controls;

namespace ConstructionWPF.Views
{
    public partial class DashboardView : UserControl
    {
        private readonly ProjectService _projectService;
        private readonly MaterialService _materialService;

        public DashboardView(ProjectService projectService, MaterialService materialService)
        {
            InitializeComponent();
            _projectService = projectService;
            _materialService = materialService;
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                // Загрузка статистики
                var stats = await _projectService.GetStatisticsAsync();
                TotalProjectsText.Text = stats.TotalProjects.ToString();
                ActiveProjectsText.Text = stats.ActiveProjects.ToString();
                TotalBudgetText.Text = $"{stats.TotalBudget:N0} ₽";

                // Критические остатки
                var lowStockMaterials = await _materialService.GetLowStockMaterialsAsync();
                LowStockText.Text = lowStockMaterials.Count().ToString();

                // Активные проекты
                var activeProjects = await _projectService.GetActiveProjectsAsync();
                ActiveProjectsGrid.ItemsSource = activeProjects;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddProject_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ProjectEditDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void BtnAddClient_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ClientEditDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void BtnAddMaterial_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new MaterialEditDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }
    }
}
