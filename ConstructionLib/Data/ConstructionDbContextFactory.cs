using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ConstructionLib.Data
{
    /// <summary>
    /// Фабрика для создания ConstructionDbContext во время разработки (для миграций)
    /// </summary>
    public class ConstructionDbContextFactory : IDesignTimeDbContextFactory<ConstructionDbContext>
    {
        public ConstructionDbContext CreateDbContext(string[] args)
        {
            // 🔧 Строка подключения — измените пароль под ваш PostgreSQL
            var connectionString = "Host=localhost;Database=construction_manager;Username=postgres;Password=postgres;Port=5432";

            var optionsBuilder = new DbContextOptionsBuilder<ConstructionDbContext>();
            optionsBuilder.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory");
            });

            return new ConstructionDbContext(optionsBuilder.Options);
        }
    }
}