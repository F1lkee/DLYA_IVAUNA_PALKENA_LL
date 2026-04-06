using ConstructionLib.Models;
using ConstructionLib.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ConstructionWPF.Views
{
    public partial class StatisticsView : UserControl
    {
        private readonly ProjectService _projectService;

        public StatisticsView(ProjectService projectService)
        {
            InitializeComponent();
            _projectService = projectService ?? throw new ArgumentNullException(nameof(projectService));
            LoadStatistics();
        }

        private async void LoadStatistics()
        {
            try
            {
                var stats = await _projectService.GetStatisticsAsync();

                TotalProjectsText.Text = stats.TotalProjects.ToString();
                ActiveProjectsText.Text = stats.ActiveProjects.ToString();
                CompletedProjectsText.Text = stats.CompletedProjects.ToString();
                TotalBudgetText.Text = $"{stats.TotalBudget:N0} ₽";

                var allProjects = await _projectService.GetAllProjectsAsync();
                var avgBudget = allProjects.Any() ? allProjects.Average(p => p.TotalBudget) : 0;
                AvgBudgetText.Text = $"{avgBudget:N0} ₽";
                AvgCompletionText.Text = $"{stats.AverageCompletion:F1}%";

                // Заполняем статусы
                StatusStackPanel.Children.Clear();
                var statusGroups = allProjects.GroupBy(p => p.Status)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count);

                foreach (var group in statusGroups)
                {
                    var statusName = GetStatusName(group.Status);
                    var color = GetStatusColor(group.Status);

                    var grid = new Grid { Margin = new Thickness(0, 5, 0, 5) };
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                    var nameText = new TextBlock
                    {
                        Text = statusName,
                        FontSize = 14,
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    Grid.SetColumn(nameText, 0);

                    var countBorder = new Border
                    {
                        Background = color,
                        CornerRadius = new CornerRadius(10),
                        Padding = new Thickness(10, 3, 10, 3),
                        Child = new TextBlock
                        {
                            Text = group.Count.ToString(),
                            Foreground = Brushes.White,
                            FontWeight = FontWeights.Bold
                        }
                    };
                    Grid.SetColumn(countBorder, 1);

                    grid.Children.Add(nameText);
                    grid.Children.Add(countBorder);
                    StatusStackPanel.Children.Add(grid);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetStatusName(ProjectStatus status)
        {
            return status switch
            {
                ProjectStatus.Planning => "Планирование",
                ProjectStatus.InProgress => "В работе",
                ProjectStatus.OnHold => "Приостановлен",
                ProjectStatus.Completed => "Завершён",
                ProjectStatus.Cancelled => "Отменён",
                _ => status.ToString()
            };
        }

        private Brush GetStatusColor(ProjectStatus status)
        {
            return status switch
            {
                ProjectStatus.Planning => new SolidColorBrush(Color.FromRgb(52, 152, 219)),
                ProjectStatus.InProgress => new SolidColorBrush(Color.FromRgb(39, 174, 96)),
                ProjectStatus.OnHold => new SolidColorBrush(Color.FromRgb(243, 156, 18)),
                ProjectStatus.Completed => new SolidColorBrush(Color.FromRgb(127, 140, 141)),
                ProjectStatus.Cancelled => new SolidColorBrush(Color.FromRgb(231, 76, 60)),
                _ => Brushes.Gray
            };
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadStatistics();
        }
    }
}