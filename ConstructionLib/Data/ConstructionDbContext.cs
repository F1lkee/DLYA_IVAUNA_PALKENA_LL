using ConstructionLib.Models;
using Microsoft.EntityFrameworkCore;

namespace ConstructionLib.Data
{
    /// <summary>
    /// Контекст базы данных для системы управления строительными проектами
    /// </summary>
    public class ConstructionDbContext : DbContext
    {
        public ConstructionDbContext(DbContextOptions<ConstructionDbContext> options) : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; } = null!;
        public DbSet<ProjectType> ProjectTypes { get; set; } = null!;
        public DbSet<Client> Clients { get; set; } = null!;
        public DbSet<Contractor> Contractors { get; set; } = null!;
        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<Position> Positions { get; set; } = null!;
        public DbSet<WorkStage> WorkStages { get; set; } = null!;
        public DbSet<WorkType> WorkTypes { get; set; } = null!;
        public DbSet<WorkReport> WorkReports { get; set; } = null!;
        public DbSet<WorkReportDocument> WorkReportDocuments { get; set; } = null!;
        public DbSet<Material> Materials { get; set; } = null!;
        public DbSet<MaterialCategory> MaterialCategories { get; set; } = null!;
        public DbSet<MaterialSupplier> MaterialSuppliers { get; set; } = null!;
        public DbSet<ProjectMaterial> ProjectMaterials { get; set; } = null!;
        public DbSet<ProjectDocument> ProjectDocuments { get; set; } = null!;
        public DbSet<ProjectExpense> ProjectExpenses { get; set; } = null!;
        public DbSet<ProjectEmployee> ProjectEmployees { get; set; } = null!;

        // --- Новые сущности ---
        public DbSet<WorkStageDependency> WorkStageDependencies { get; set; } = null!;
        public DbSet<ProductionCalendar> ProductionCalendars { get; set; } = null!;
        public DbSet<KS2Document> KS2Documents { get; set; } = null!;
        public DbSet<KS2Line> KS2Lines { get; set; } = null!;
        public DbSet<KS3Document> KS3Documents { get; set; } = null!;
        public DbSet<Attachment> Attachments { get; set; } = null!;
        public DbSet<VarianceRecord> VarianceRecords { get; set; } = null!;
        public DbSet<SystemUser> SystemUsers { get; set; } = null!;
        public DbSet<MaterialTransaction> MaterialTransactions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка связей Project
            modelBuilder.Entity<Project>()
                .HasOne(p => p.ProjectType)
                .WithMany(pt => pt.Projects)
                .HasForeignKey(p => p.ProjectTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Project>()
                .HasOne(p => p.Client)
                .WithMany(c => c.Projects)
                .HasForeignKey(p => p.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Project>()
                .HasOne(p => p.GeneralContractor)
                .WithMany(c => c.Projects)
                .HasForeignKey(p => p.GeneralContractorId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Project>()
                .HasOne(p => p.ProjectManager)
                .WithMany(e => e.ManagedProjects)
                .HasForeignKey(p => p.ProjectManagerId)
                .OnDelete(DeleteBehavior.SetNull);

            // Настройка связей WorkStage (иерархия)
            modelBuilder.Entity<WorkStage>()
                .HasOne(ws => ws.ParentStage)
                .WithMany(ws => ws.SubStages)
                .HasForeignKey(ws => ws.ParentStageId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkStage>()
                .HasOne(ws => ws.Contractor)
                .WithMany(c => c.WorkStages)
                .HasForeignKey(ws => ws.ContractorId)
                .OnDelete(DeleteBehavior.SetNull);

            // Настройка связей Employee
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Position)
                .WithMany(p => p.Employees)
                .HasForeignKey(e => e.PositionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Настройка связей Material
            modelBuilder.Entity<Material>()
                .HasOne(m => m.Category)
                .WithMany(mc => mc.Materials)
                .HasForeignKey(m => m.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Настройка связи с поставщиком
            modelBuilder.Entity<Material>()
                .HasOne(m => m.Supplier)
                .WithMany(s => s.Materials)
                .HasForeignKey(m => m.SupplierId)
                .OnDelete(DeleteBehavior.SetNull);

            // Настройка связей ProjectEmployee (многие-ко-многим)
            modelBuilder.Entity<ProjectEmployee>()
                .HasOne(pe => pe.Project)
                .WithMany(p => p.ProjectEmployees)
                .HasForeignKey(pe => pe.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProjectEmployee>()
                .HasOne(pe => pe.Employee)
                .WithMany(e => e.ProjectAssignments)
                .HasForeignKey(pe => pe.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Настройка связей ProjectMaterial
            modelBuilder.Entity<ProjectMaterial>()
                .HasOne(pm => pm.Project)
                .WithMany(p => p.ProjectMaterials)
                .HasForeignKey(pm => pm.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProjectMaterial>()
                .HasOne(pm => pm.Material)
                .WithMany(m => m.ProjectMaterials)
                .HasForeignKey(pm => pm.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            // Настройка связей ProjectDocument
            modelBuilder.Entity<ProjectDocument>()
                .HasOne(pd => pd.Project)
                .WithMany(p => p.Documents)
                .HasForeignKey(pd => pd.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Настройка связей ProjectExpense
            modelBuilder.Entity<ProjectExpense>()
                .HasOne(pe => pe.Project)
                .WithMany(p => p.Expenses)
                .HasForeignKey(pe => pe.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Настройка связей WorkReport
            modelBuilder.Entity<WorkReport>()
                .HasOne(wr => wr.WorkStage)
                .WithMany(ws => ws.WorkReports)
                .HasForeignKey(wr => wr.WorkStageId)
                .OnDelete(DeleteBehavior.Cascade);

            // Настройка связей WorkReportDocument
            modelBuilder.Entity<WorkReportDocument>()
                .HasOne(wrd => wrd.WorkReport)
                .WithMany(wr => wr.Documents)
                .HasForeignKey(wrd => wrd.WorkReportId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- Конфигурация новых сущностей ---

            // WorkStageDependency
            modelBuilder.Entity<WorkStageDependency>()
                .HasOne(d => d.PredecessorStage)
                .WithMany(ws => ws.PredecessorDependencies)
                .HasForeignKey(d => d.PredecessorStageId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkStageDependency>()
                .HasOne(d => d.SuccessorStage)
                .WithMany(ws => ws.SuccessorDependencies)
                .HasForeignKey(d => d.SuccessorStageId)
                .OnDelete(DeleteBehavior.Restrict);

            // KS2Document
            modelBuilder.Entity<KS2Document>()
                .HasOne(k => k.Project)
                .WithMany(p => p.KS2Documents)
                .HasForeignKey(k => k.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<KS2Document>()
                .HasOne(k => k.Contractor)
                .WithMany(c => c.KS2Documents)
                .HasForeignKey(k => k.ContractorId)
                .OnDelete(DeleteBehavior.Restrict);

            // KS2Line
            modelBuilder.Entity<KS2Line>()
                .HasOne(l => l.Document)
                .WithMany(d => d.Lines)
                .HasForeignKey(l => l.KS2DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<KS2Line>()
                .HasOne(l => l.WorkStage)
                .WithMany()
                .HasForeignKey(l => l.WorkStageId)
                .OnDelete(DeleteBehavior.SetNull);

            // KS3Document
            modelBuilder.Entity<KS3Document>()
                .HasOne(k => k.KS2Document)
                .WithOne()
                .HasForeignKey<KS3Document>(k => k.KS2DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<KS3Document>()
                .HasOne(k => k.Project)
                .WithMany(p => p.KS3Documents)
                .HasForeignKey(k => k.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // Attachment
            modelBuilder.Entity<Attachment>()
                .HasOne(a => a.Project)
                .WithMany(p => p.Attachments)
                .HasForeignKey(a => a.ProjectId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Attachment>()
                .HasOne(a => a.WorkStage)
                .WithMany(ws => ws.Attachments)
                .HasForeignKey(a => a.WorkStageId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Attachment>()
                .HasOne(a => a.WorkReport)
                .WithMany()
                .HasForeignKey(a => a.WorkReportId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Attachment>()
                .HasOne(a => a.KS2Document)
                .WithMany()
                .HasForeignKey(a => a.KS2DocumentId)
                .OnDelete(DeleteBehavior.SetNull);

            // SystemUser
            modelBuilder.Entity<SystemUser>()
                .HasOne(u => u.Employee)
                .WithOne()
                .HasForeignKey<SystemUser>(u => u.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            // MaterialTransaction
            modelBuilder.Entity<MaterialTransaction>()
                .HasOne(t => t.Material)
                .WithMany()
                .HasForeignKey(t => t.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MaterialTransaction>()
                .HasOne(t => t.Project)
                .WithMany(p => p.MaterialTransactions)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<MaterialTransaction>()
                .HasOne(t => t.PerformedByEmployee)
                .WithMany()
                .HasForeignKey(t => t.PerformedByEmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            // VarianceRecord
            modelBuilder.Entity<VarianceRecord>()
                .HasOne(v => v.Project)
                .WithMany(p => p.VarianceRecords)
                .HasForeignKey(v => v.ProjectId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<VarianceRecord>()
                .HasOne(v => v.WorkStage)
                .WithMany()
                .HasForeignKey(v => v.WorkStageId)
                .OnDelete(DeleteBehavior.SetNull);

            // Seed данные для справочников
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Типы проектов
            modelBuilder.Entity<ProjectType>().HasData(
                new ProjectType { Id = 1, Name = "Жилое здание", Description = "Жилые дома и квартиры" },
                new ProjectType { Id = 2, Name = "Офисное здание", Description = "Офисные помещения" },
                new ProjectType { Id = 3, Name = "Торговый центр", Description = "Торговые и развлекательные комплексы" },
                new ProjectType { Id = 4, Name = "Производственное здание", Description = "Заводы и фабрики" },
                new ProjectType { Id = 5, Name = "Инфраструктура", Description = "Дороги, мосты, коммуникации" },
                new ProjectType { Id = 6, Name = "Другое", Description = "Прочие объекты" }
            );

            // Должности
            modelBuilder.Entity<Position>().HasData(
                new Position { Id = 1, Name = "Руководитель проекта", Description = "Главный инженер проекта", BaseSalary = 150000 },
                new Position { Id = 2, Name = "Инженер ПТО", Description = "Инженер производственно-технического отдела", BaseSalary = 80000 },
                new Position { Id = 3, Name = "Прораб", Description = "Производитель работ", BaseSalary = 90000 },
                new Position { Id = 4, Name = "Сметчик", Description = "Составитель смет", BaseSalary = 70000 },
                new Position { Id = 5, Name = "Бухгалтер", Description = "Бухгалтер проекта", BaseSalary = 65000 },
                new Position { Id = 6, Name = "Кладовщик", Description = "Ответственный за склад", BaseSalary = 50000 }
            );

            // Типы работ
            modelBuilder.Entity<WorkType>().HasData(
                new WorkType { Id = 1, Name = "Земляные работы", UnitOfMeasure = "м³", BaseCostPerUnit = 500 },
                new WorkType { Id = 2, Name = "Бетонные работы", UnitOfMeasure = "м³", BaseCostPerUnit = 8000 },
                new WorkType { Id = 3, Name = "Кладочные работы", UnitOfMeasure = "м³", BaseCostPerUnit = 3500 },
                new WorkType { Id = 4, Name = "Отделочные работы", UnitOfMeasure = "м²", BaseCostPerUnit = 2500 },
                new WorkType { Id = 5, Name = "Кровельные работы", UnitOfMeasure = "м²", BaseCostPerUnit = 1800 },
                new WorkType { Id = 6, Name = "Электромонтажные работы", UnitOfMeasure = "м²", BaseCostPerUnit = 1200 },
                new WorkType { Id = 7, Name = "Сантехнические работы", UnitOfMeasure = "точка", BaseCostPerUnit = 5000 }
            );

            // Категории материалов
            modelBuilder.Entity<MaterialCategory>().HasData(
                new MaterialCategory { Id = 1, Name = "Бетон и раствор", Description = "Бетон, цемент, растворы" },
                new MaterialCategory { Id = 2, Name = "Кирпич и блоки", Description = "Стеновые материалы" },
                new MaterialCategory { Id = 3, Name = "Арматура", Description = "Стальная арматура" },
                new MaterialCategory { Id = 4, Name = "Древесина", Description = "Пиломатериалы" },
                new MaterialCategory { Id = 5, Name = "Отделочные материалы", Description = "Краски, обои, плитка" },
                new MaterialCategory { Id = 6, Name = "Электрика", Description = "Кабели, выключатели" },
                new MaterialCategory { Id = 7, Name = "Сантехника", Description = "Трубы, fittings" }
            );

            // Поставщики материалов
            modelBuilder.Entity<MaterialSupplier>().HasData(
                new MaterialSupplier { Id = 1, Name = "ООО СтройСнаб", ContactPerson = "Иванов И.И.", Phone = "+7 (495) 123-45-67", Email = "info@stroysnab.ru" },
                new MaterialSupplier { Id = 2, Name = "ИП Петров", ContactPerson = "Петров П.П.", Phone = "+7 (916) 234-56-78", Email = "petrov@mail.ru" },
                new MaterialSupplier { Id = 3, Name = "ООО МеталлТорг", ContactPerson = "Сидоров С.С.", Phone = "+7 (495) 345-67-89", Email = "sales@metalltorg.ru" },
                new MaterialSupplier { Id = 4, Name = "ЗАО БетонСервис", ContactPerson = "Козлов К.К.", Phone = "+7 (495) 456-78-90", Email = "info@betonservice.ru" }
            );
        }
    }
}