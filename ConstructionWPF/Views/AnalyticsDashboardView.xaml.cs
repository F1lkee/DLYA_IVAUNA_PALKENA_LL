using ConstructionLib.Models;
using ConstructionLib.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ConstructionWPF.Views
{
    public partial class AnalyticsDashboardView : UserControl
    {
        private readonly VarianceAnalysisService _varianceService;
        private readonly ForecastService _forecastService;
        private readonly ProjectService _projectService;
        private readonly ReportService _reportService;

        public AnalyticsDashboardView()
        {
            InitializeComponent();
            _varianceService = App.ServiceProvider.GetRequiredService<VarianceAnalysisService>();
            _forecastService = App.ServiceProvider.GetRequiredService<ForecastService>();
            _projectService = App.ServiceProvider.GetRequiredService<ProjectService>();
            _reportService = App.ServiceProvider.GetRequiredService<ReportService>();
            Loaded += AnalyticsDashboardView_Loaded;
        }

        private async void AnalyticsDashboardView_Loaded(object sender, RoutedEventArgs e)
        {
            var projects = (await _projectService.GetAllProjectsAsync()).ToList();
            ProjectCombo.ItemsSource = projects;
        }

        private async void ProjectCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProjectCombo.SelectedValue is int projectId && projectId > 0)
                await LoadAnalyticsAsync(projectId);
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProjectCombo.SelectedValue is int projectId && projectId > 0)
                await LoadAnalyticsAsync(projectId);
        }

        private async System.Threading.Tasks.Task LoadAnalyticsAsync(int projectId)
        {
            try
            {
                // EVM метрики
                var report = await _varianceService.AnalyzeProjectAsync(projectId);

                SpiText.Text = report.SPI.ToString("F2");
                SpiStatusText.Text = report.SPI >= 1m ? "✅ В графике" : report.SPI >= 0.8m ? "⚠️ Отставание" : "❌ Критическое отставание";
                SpiStatusText.Foreground = report.SPI >= 1m ? Brushes.Green : report.SPI >= 0.8m ? Brushes.Orange : Brushes.Red;

                CpiText.Text = report.CPI.ToString("F2");
                CpiStatusText.Text = report.CPI >= 1m ? "✅ В бюджете" : report.CPI >= 0.8m ? "⚠️ Перерасход" : "❌ Критический перерасход";
                CpiStatusText.Foreground = report.CPI >= 1m ? Brushes.Green : report.CPI >= 0.8m ? Brushes.Orange : Brushes.Red;

                EacText.Text = report.EstimateAtCompletion.ToString("N0") + " ₽";
                BudgetVarText.Text = report.BudgetVariance >= 0 ? $"Перерасход: +{report.BudgetVariance:N0} ₽" : $"Экономия: {report.BudgetVariance:N0} ₽";
                BudgetVarText.Foreground = report.BudgetVariance <= 0 ? Brushes.Green : Brushes.Red;

                DaysLeftText.Text = report.EstimatedDaysToComplete.ToString();
                ConfidenceText.Text = $"Уверенность: {report.ConfidenceLevel}%";

                ProgressText.Text = $"{report.ProgressPercent}%";
                StagesText.Text = $"{report.CompletedStages}/{report.TotalStages} этапов";

                // Отклонения
                var variances = await _varianceService.GetVariancesByProjectAsync(projectId);
                VarianceGrid.ItemsSource = variances;

                // Прогноз по этапам
                var forecast = await _forecastService.ForecastProjectCompletionAsync(projectId);
                var stageForecasts = await Task.WhenAll(
                    forecast.AllStages?.Select(async s => await _forecastService.ForecastStageAsync(s.Id))
                    ?? Enumerable.Empty<Task<StageForecast>>()
                );
                ForecastGrid.ItemsSource = stageForecasts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки аналитики: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void SummaryReportButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = $"Сводка_проекты_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var path = await _reportService.GenerateAllProjectsSummaryAsync(dialog.FileName);
                    MessageBox.Show($"Отчёт сохранён: {path}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
