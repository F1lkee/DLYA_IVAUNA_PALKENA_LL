using ConstructionLib.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ConstructionWPF.Views
{
    public partial class MaterialMovementsView : UserControl
    {
        private readonly MaterialTransactionService _transactionService;
        private readonly ProjectService _projectService;

        public MaterialMovementsView()
        {
            InitializeComponent();
            _transactionService = App.ServiceProvider.GetRequiredService<MaterialTransactionService>();
            _projectService = App.ServiceProvider.GetRequiredService<ProjectService>();
            Loaded += MaterialMovementsView_Loaded;
        }

        private async void MaterialMovementsView_Loaded(object sender, RoutedEventArgs e)
        {
            var projects = (await _projectService.GetAllProjectsAsync()).ToList();
            ProjectCombo.ItemsSource = projects;
        }

        private async void ProjectCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProjectCombo.SelectedValue is int projectId && projectId > 0)
                await LoadTransactionsAsync(projectId);
        }

        private async Task LoadTransactionsAsync(int projectId)
        {
            var transactions = await _transactionService.GetByProjectAsync(projectId);
            TransactionsGrid.ItemsSource = transactions;
        }

        private async void ShowCriticalButton_Click(object sender, RoutedEventArgs e)
        {
            var alerts = await _transactionService.GetCriticalStockAlertsAsync();
            if (alerts.Count == 0)
            {
                MessageBox.Show("Все материалы в достатке", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var msg = "Критические остатки:\n\n";
            foreach (var a in alerts)
                msg += $"{a.MaterialName}: {a.CurrentStock} / {a.CriticalLevel} {a.UnitOfMeasure}\n";

            MessageBox.Show(msg, "⚠️ Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private async void ShowRequirementsButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProjectCombo.SelectedValue is not int projectId) return;

            var reqs = await _transactionService.GetMaterialRequirementsAsync(projectId);
            var msg = "Потребность в материалах:\n\n";
            foreach (var r in reqs)
                msg += $"{r.MaterialName}: {r.Remaining:N3} {r.UnitOfMeasure} (стоимость: {r.TotalCost:N2} ₽)\n";

            MessageBox.Show(msg, "Потребности", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
