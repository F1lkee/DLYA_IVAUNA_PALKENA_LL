using ConstructionLib.Models;
using ConstructionLib.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ConstructionWPF.Views
{
    public partial class GanttChartView : UserControl
    {
        private readonly ProjectService _projectService;
        private readonly CriticalPathService _criticalPathService;
        private readonly ReportService _reportService;
        private List<WorkStage> _stages = new();
        private DateTime _timelineStart;
        private DateTime _timelineEnd;
        private const double DayWidth = 25.0;
        private const double RowHeight = 35.0;

        public GanttChartView()
        {
            InitializeComponent();
            _projectService = App.ServiceProvider.GetRequiredService<ProjectService>();
            _criticalPathService = App.ServiceProvider.GetRequiredService<CriticalPathService>();
            _reportService = App.ServiceProvider.GetRequiredService<ReportService>();
            Loaded += GanttChartView_Loaded;
        }

        private async void GanttChartView_Loaded(object sender, RoutedEventArgs e)
        {
            var projects = (await _projectService.GetAllProjectsAsync()).ToList();
            ProjectCombo.ItemsSource = projects;
            if (projects.Any())
                ProjectCombo.SelectedIndex = 0;
        }

        private async void ProjectCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProjectCombo.SelectedValue is int projectId && projectId > 0)
                await LoadGanttDataAsync(projectId);
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProjectCombo.SelectedValue is int projectId && projectId > 0)
                await LoadGanttDataAsync(projectId);
        }

        private async void CriticalPathButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProjectCombo.SelectedValue is not int projectId) return;

            try
            {
                var result = await _criticalPathService.CalculateCriticalPathAsync(projectId);
                if (result.CriticalPath.Count > 0)
                {
                    var names = string.Join("\n", result.CriticalPath.Select(s => s.Name));
                    MessageBox.Show($"Критический путь ({result.TotalDurationDays} дн.):\n\n{names}",
                        "Критический путь", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Не удалось определить критический путь", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчёта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProjectCombo.SelectedValue is not int projectId) return;

            var dialog = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = $"Проект_Отчет_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var path = await _reportService.GenerateProjectReportAsync(projectId, dialog.FileName);
                    MessageBox.Show($"Отчёт сохранён: {path}", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async System.Threading.Tasks.Task LoadGanttDataAsync(int projectId)
        {
            try
            {
                var project = await _projectService.GetProjectByIdAsync(projectId);
                if (project == null) return;

                _stages = project.WorkStages.OrderBy(s => s.PlannedStartDate).ToList();
                if (_stages.Count == 0)
                {
                    TaskListPanel.Children.Clear();
                    GanttBarsCanvas.Children.Clear();
                    TimelineHeader.Children.Clear();
                    return;
                }

                // Определяем временной диапазон
                _timelineStart = _stages.Min(s => s.PlannedStartDate).AddDays(-3);
                _timelineEnd = _stages.Max(s => s.PlannedEndDate).AddDays(7);

                // Рисуем шапку времени
                DrawTimelineHeader();

                // Рисуем список задач
                DrawTaskList();

                // Рисуем полоски Ганта
                DrawGanttBars();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DrawTimelineHeader()
        {
            TimelineHeader.Children.Clear();
            var totalDays = (_timelineEnd - _timelineStart).Days;
            TimelineHeader.Width = totalDays * DayWidth;

            for (int i = 0; i <= totalDays; i++)
            {
                var date = _timelineStart.AddDays(i);
                var x = i * DayWidth;

                // Вертикальная линия
                var line = new Line
                {
                    X1 = x, Y1 = 20, X2 = x, Y2 = 35,
                    Stroke = new SolidColorBrush(Color.FromRgb(0xE0, 0xE0, 0xE0)),
                    StrokeThickness = 1
                };
                TimelineHeader.Children.Add(line);

                // Метка дня
                if (i % 7 == 0 || DayWidth >= 20)
                {
                    var text = new TextBlock
                    {
                        Text = date.ToString("dd.MM"),
                        FontSize = 9,
                        Foreground = new SolidColorBrush(Colors.Gray)
                    };
                    Canvas.SetLeft(text, x + 2);
                    Canvas.SetTop(text, 2);
                    TimelineHeader.Children.Add(text);
                }
            }
        }

        private void DrawTaskList()
        {
            TaskListPanel.Children.Clear();

            for (int i = 0; i < _stages.Count; i++)
            {
                var stage = _stages[i];
                var border = new Border
                {
                    Height = RowHeight,
                    BorderThickness = new Thickness(0, 0, 0, 1),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(0xE0, 0xE0, 0xE0)),
                    Background = i % 2 == 0 ? new SolidColorBrush(Colors.White) : new SolidColorBrush(Color.FromRgb(0xF5, 0xF5, 0xF5))
                };

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(40) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(60) });

                var numText = new TextBlock
                {
                    Text = (i + 1).ToString(),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontSize = 11
                };
                Grid.SetColumn(numText, 0);
                grid.Children.Add(numText);

                var nameText = new TextBlock
                {
                    Text = stage.Name,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(5, 0, 5, 0),
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    FontSize = 11
                };
                Grid.SetColumn(nameText, 1);
                grid.Children.Add(nameText);

                var progressText = new TextBlock
                {
                    Text = $"{(int)stage.CompletionPercentage}%",
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontSize = 11,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(progressText, 2);
                grid.Children.Add(progressText);

                border.Child = grid;
                TaskListPanel.Children.Add(border);
            }
        }

        private void DrawGanttBars()
        {
            GanttBarsCanvas.Children.Clear();
            var totalDays = (_timelineEnd - _timelineStart).Days;
            GanttBarsCanvas.Width = totalDays * DayWidth;
            GanttBarsCanvas.Height = _stages.Count * RowHeight;

            // Фоновые линии по дням
            for (int i = 0; i <= totalDays; i++)
            {
                var date = _timelineStart.AddDays(i);
                if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                {
                    var rect = new Rectangle
                    {
                        Width = DayWidth,
                        Height = GanttBarsCanvas.Height,
                        Fill = new SolidColorBrush(Color.FromRgb(0xF8, 0xF8, 0xF8))
                    };
                    Canvas.SetLeft(rect, i * DayWidth);
                    Canvas.SetTop(rect, 0);
                    GanttBarsCanvas.Children.Add(rect);
                }

                // Вертикальные линии
                var line = new Line
                {
                    X1 = i * DayWidth, Y1 = 0, X2 = i * DayWidth, Y2 = GanttBarsCanvas.Height,
                    Stroke = new SolidColorBrush(Color.FromRgb(0xE8, 0xE8, 0xE8)),
                    StrokeThickness = 0.5
                };
                GanttBarsCanvas.Children.Add(line);
            }

            // Полоски задач
            var criticalPathIds = new HashSet<int>();
            if (ShowCriticalPathCheck.IsChecked == true)
            {
                try
                {
                    if (ProjectCombo.SelectedValue is int projectId)
                    {
                        var cp = App.ServiceProvider.GetRequiredService<CriticalPathService>();
                        // Синхронно не вызвать — пометим позже
                    }
                }
                catch { }
            }

            for (int i = 0; i < _stages.Count; i++)
            {
                var stage = _stages[i];
                var y = i * RowHeight + 6;
                var barHeight = RowHeight - 12;

                var startX = (stage.PlannedStartDate - _timelineStart).TotalDays * DayWidth;
                var duration = (stage.PlannedEndDate - stage.PlannedStartDate).TotalDays;
                var barWidth = Math.Max(5, duration * DayWidth);

                // Основная полоска (план)
                var planBar = new Rectangle
                {
                    Width = barWidth,
                    Height = barHeight,
                    Fill = GetStatusBrush(stage.Status),
                    RadiusX = 3,
                    RadiusY = 3,
                    Opacity = 0.7
                };
                Canvas.SetLeft(planBar, startX);
                Canvas.SetTop(planBar, y);
                GanttBarsCanvas.Children.Add(planBar);

                // Полоска прогресса (факт)
                if (stage.CompletionPercentage > 0)
                {
                    var progressWidth = barWidth * (double)stage.CompletionPercentage / 100;
                    var progressBar = new Rectangle
                    {
                        Width = progressWidth,
                        Height = barHeight,
                        Fill = GetStatusBrush(stage.Status),
                        RadiusX = 3,
                        RadiusY = 3
                    };
                    Canvas.SetLeft(progressBar, startX);
                    Canvas.SetTop(progressBar, y);
                    GanttBarsCanvas.Children.Add(progressBar);
                }

                // Фактическая полоска (если есть фактические даты)
                if (stage.ActualStartDate.HasValue && stage.ActualEndDate.HasValue)
                {
                    var actualStartX = (stage.ActualStartDate.Value - _timelineStart).TotalDays * DayWidth;
                    var actualDuration = (stage.ActualEndDate.Value - stage.ActualStartDate.Value).TotalDays;
                    var actualBarWidth = Math.Max(5, actualDuration * DayWidth);

                    var actualBar = new Rectangle
                    {
                        Width = actualBarWidth,
                        Height = 4,
                        Fill = new SolidColorBrush(Colors.Black)
                    };
                    Canvas.SetLeft(actualBar, actualStartX);
                    Canvas.SetTop(actualBar, y + barHeight / 2 - 2);
                    GanttBarsCanvas.Children.Add(actualBar);
                }

                // Подпись названия
                var label = new TextBlock
                {
                    Text = stage.Name,
                    FontSize = 9,
                    Foreground = new SolidColorBrush(Colors.DarkGray)
                };
                Canvas.SetLeft(label, startX + barWidth + 4);
                Canvas.SetTop(label, y + 2);
                GanttBarsCanvas.Children.Add(label);
            }
        }

        private SolidColorBrush GetStatusBrush(WorkStageStatus status)
        {
            return status switch
            {
                WorkStageStatus.NotStarted => new SolidColorBrush(Color.FromRgb(0x90, 0xA4, 0xAE)),
                WorkStageStatus.InProgress => new SolidColorBrush(Color.FromRgb(0x42, 0xA5, 0xF5)),
                WorkStageStatus.Completed => new SolidColorBrush(Color.FromRgb(0x66, 0xBB, 0x6A)),
                WorkStageStatus.Delayed => new SolidColorBrush(Color.FromRgb(0xEF, 0x53, 0x50)),
                WorkStageStatus.Cancelled => new SolidColorBrush(Color.FromRgb(0xBD, 0xBD, 0xBD)),
                _ => new SolidColorBrush(Colors.Gray)
            };
        }
    }
}
