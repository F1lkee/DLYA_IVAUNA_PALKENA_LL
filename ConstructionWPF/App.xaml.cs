using ConstructionLib.Data;
using ConstructionLib.Repositories;
using ConstructionLib.Repositories.Interfaces;
using ConstructionLib.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace ConstructionWPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();

            // Инициализация базы данных
            using var scope = ServiceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ConstructionDbContext>();
            context.Database.Migrate();

            // ✅ Создаём и показываем MainWindow
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // DbContext
            services.AddDbContext<ConstructionDbContext>(options =>
                options.UseNpgsql("Host=localhost;Database=construction_manager;Username=postgres;Password=postgres"));

            // Repositories
            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<IClientRepository, ClientRepository>();
            services.AddScoped<IContractorRepository, ContractorRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IWorkStageRepository, WorkStageRepository>();
            services.AddScoped<IMaterialRepository, MaterialRepository>();

            // Services
            services.AddScoped<ProjectService>();
            services.AddScoped<ClientService>();
            services.AddScoped<ContractorService>();
            services.AddScoped<EmployeeService>();
            services.AddScoped<WorkStageService>();
            services.AddScoped<MaterialService>();

            // Новые сервисы
            services.AddScoped<DependencyService>();
            services.AddScoped<CriticalPathService>();
            services.AddScoped<ProductionCalendarService>();
            services.AddScoped<KS2Service>();
            services.AddScoped<AttachmentService>();
            services.AddScoped<VarianceAnalysisService>();
            services.AddScoped<MaterialTransactionService>();
            services.AddScoped<ForecastService>();
            services.AddScoped<ReportService>();

            // Windows
            services.AddTransient<MainWindow>();
        }
    }
}