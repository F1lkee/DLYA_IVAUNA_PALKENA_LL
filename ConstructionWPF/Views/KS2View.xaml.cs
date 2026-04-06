using ConstructionLib.Models;
using ConstructionLib.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ConstructionWPF.Views
{
    public partial class KS2View : UserControl
    {
        private readonly KS2Service _ks2Service;
        private readonly ProjectService _projectService;
        private readonly ReportService _reportService;

        public KS2View()
        {
            InitializeComponent();
            _ks2Service = App.ServiceProvider.GetRequiredService<KS2Service>();
            _projectService = App.ServiceProvider.GetRequiredService<ProjectService>();
            _reportService = App.ServiceProvider.GetRequiredService<ReportService>();
            Loaded += KS2View_Loaded;
        }

        private async void KS2View_Loaded(object sender, RoutedEventArgs e)
        {
            var projects = (await _projectService.GetAllProjectsAsync()).ToList();
            ProjectCombo.ItemsSource = projects;
        }

        private async void ProjectCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProjectCombo.SelectedValue is int projectId && projectId > 0)
                await LoadKS2DataAsync(projectId);
        }

        private async Task LoadKS2DataAsync(int projectId)
        {
            var ks2List = await _ks2Service.GetKS2ByProjectAsync(projectId);
            KS2Grid.ItemsSource = ks2List;

            // Загрузить КС-3 (нужно через контекст, но упростим — покажем только если связаны)
        }

        private async void SignButton_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is int id)
            {
                await _ks2Service.SignKS2Async(id);
                if (ProjectCombo.SelectedValue is int projectId)
                    await LoadKS2DataAsync(projectId);
            }
        }

        private async void GenerateKS3Button_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is int id)
            {
                try
                {
                    await _ks2Service.GenerateKS3Async(id);
                    MessageBox.Show("КС-3 сформирована", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not int id) return;

            var dialog = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = $"КС-2_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var path = await _reportService.GenerateKS2ReportAsync(id, dialog.FileName);
                    MessageBox.Show($"Отчёт сохранён: {path}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void MarkPaidButton_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is int id)
            {
                try
                {
                    await _ks2Service.MarkPaidAsync(id);
                    MessageBox.Show("Оплата отмечена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void KS2Grid_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
    }
}
