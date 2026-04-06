using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionLib.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public int ProjectTypeId { get; set; }
        public virtual ProjectType? ProjectType { get; set; }

        public int ClientId { get; set; }
        public virtual Client? Client { get; set; }

        public int? GeneralContractorId { get; set; }
        public virtual Contractor? GeneralContractor { get; set; }

        public int? ProjectManagerId { get; set; }
        public virtual Employee? ProjectManager { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public ProjectStatus Status { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Budget { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalBudget { get; set; }

        [NotMapped]
        public decimal ActualExpenses { get; set; }

        public virtual ICollection<WorkStage> WorkStages { get; set; } = new List<WorkStage>();
        public virtual ICollection<ProjectMaterial> ProjectMaterials { get; set; } = new List<ProjectMaterial>();
        public virtual ICollection<ProjectDocument> Documents { get; set; } = new List<ProjectDocument>();
        public virtual ICollection<ProjectExpense> Expenses { get; set; } = new List<ProjectExpense>();
        public virtual ICollection<ProjectEmployee> ProjectEmployees { get; set; } = new List<ProjectEmployee>();

        /// <summary>
        /// Акты КС-2 по проекту
        /// </summary>
        public virtual ICollection<KS2Document> KS2Documents { get; set; } = new List<KS2Document>();

        /// <summary>
        /// Справки КС-3 по проекту
        /// </summary>
        public virtual ICollection<KS3Document> KS3Documents { get; set; } = new List<KS3Document>();

        /// <summary>
        /// Вложения по проекту
        /// </summary>
        public virtual ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();

        /// <summary>
        /// Журнал движения материалов
        /// </summary>
        public virtual ICollection<MaterialTransaction> MaterialTransactions { get; set; } = new List<MaterialTransaction>();

        /// <summary>
        /// План/факт отклонения
        /// </summary>
        public virtual ICollection<VarianceRecord> VarianceRecords { get; set; } = new List<VarianceRecord>();
    }

    public class ProjectType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
    }

    public enum ProjectStatus
    {
        Planning = 0,
        InProgress = 1,
        Active = 2,
        OnHold = 3,
        Completed = 4,
        Cancelled = 5
    }
}