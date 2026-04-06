using ConstructionLib.Models;
using ConstructionLib.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ConstructionWPF.Views
{
    public partial class DependenciesView : UserControl
    {
        private readonly DependencyService _dependencyService;
        private readonly ProjectService _projectService;

        public DependenciesView()
        {
            InitializeComponent();
            _dependencyService = App.ServiceProvider.GetRequiredService<DependencyService>();
            _projectService = App.ServiceProvider.GetRequiredService<ProjectService>();
            Loaded += DependenciesView_Loaded;
        }

        private async void DependenciesView_Loaded(object sender, RoutedEventArgs e)
        {
            var projects = (await _projectService.GetAllProjectsAsync()).ToList();
            ProjectCombo.ItemsSource = projects;
        }

        private async void ProjectCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProjectCombo.SelectedValue is int projectId && projectId > 0)
            {
                var project = await _projectService.GetProjectByIdAsync(projectId);
                StageCombo.ItemsSource = project?.WorkStages.ToList();
                PredecessorCombo.ItemsSource = project?.WorkStages.ToList();
                SuccessorCombo.ItemsSource = project?.WorkStages.ToList();
            }
        }

        private async void StageCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StageCombo.SelectedValue is int stageId && stageId > 0)
                await LoadDependenciesAsync(stageId);
        }

        private async Task LoadDependenciesAsync(int stageId)
        {
            var incoming = await _dependencyService.GetIncomingDependenciesAsync(stageId);
            var outgoing = await _dependencyService.GetOutgoingDependenciesAsync(stageId);
            var all = incoming.Concat(outgoing).ToList();
            DependenciesGrid.ItemsSource = all;
        }

        private async void AddDependency_Click(object sender, RoutedEventArgs e)
        {
            if (PredecessorCombo.SelectedValue is not int predId || SuccessorCombo.SelectedValue is not int succId)
            {
                MessageBox.Show("Выберите оба этапа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var typeIndex = (TypeCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString();
            var dep = new WorkStageDependency
            {
                PredecessorStageId = predId,
                SuccessorStageId = succId,
                Type = int.TryParse(typeIndex, out var t) ? (DependencyType)t : DependencyType.FinishToStart,
                LagDays = int.TryParse(LagInput.Text, out var lag) ? lag : 0
            };

            try
            {
                await _dependencyService.CreateDependencyAsync(dep);
                await LoadDependenciesAsync(succId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void DeleteDependency_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is int id)
            {
                await _dependencyService.DeleteDependencyAsync(id);
                if (StageCombo.SelectedValue is int stageId)
                    await LoadDependenciesAsync(stageId);
            }
        }
    }
}
