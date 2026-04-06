using ConstructionLib.Data;
using ConstructionLib.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Services
{
    /// <summary>
    /// Управление движением материалов (приход/расход/склад)
    /// </summary>
    public class MaterialTransactionService
    {
        private readonly ConstructionDbContext _context;

        public MaterialTransactionService(ConstructionDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Провести закупку (приход на склад)
        /// </summary>
        public async Task<MaterialTransaction> RecordPurchaseAsync(MaterialTransaction transaction)
        {
            transaction.Type = TransactionType.Purchase;
            transaction.Quantity = Math.Abs(transaction.Quantity);
            transaction.TotalAmount = transaction.Quantity * transaction.UnitPrice;

            // Обновить остаток материала
            var material = await _context.Materials.FindAsync(transaction.MaterialId);
            if (material != null)
            {
                material.StockQuantity += transaction.Quantity;
                transaction.StockAfter = material.StockQuantity;
            }

            _context.MaterialTransactions.Add(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        /// <summary>
        /// Выдать материал в работу (расход)
        /// </summary>
        public async Task<MaterialTransaction> RecordIssueAsync(MaterialTransaction transaction)
        {
            var material = await _context.Materials.FindAsync(transaction.MaterialId);
            if (material == null) throw new ArgumentException("Материал не найден");

            var quantity = Math.Abs(transaction.Quantity);
            if (material.StockQuantity < quantity)
                throw new InvalidOperationException($"Недостаточно материала. Остаток: {material.StockQuantity}");

            transaction.Type = TransactionType.Issue;
            transaction.Quantity = -quantity;
            transaction.UnitPrice = material.UnitPrice;
            transaction.TotalAmount = quantity * material.UnitPrice;

            material.StockQuantity -= quantity;
            transaction.StockAfter = material.StockQuantity;

            _context.MaterialTransactions.Add(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        /// <summary>
        /// Списание (брак, потеря)
        /// </summary>
        public async Task<MaterialTransaction> RecordWriteOffAsync(MaterialTransaction transaction)
        {
            var material = await _context.Materials.FindAsync(transaction.MaterialId);
            if (material == null) throw new ArgumentException("Материал не найден");

            var quantity = Math.Abs(transaction.Quantity);
            if (material.StockQuantity < quantity)
                throw new InvalidOperationException($"Недостаточно материала. Остаток: {material.StockQuantity}");

            transaction.Type = TransactionType.WriteOff;
            transaction.Quantity = -quantity;
            transaction.TotalAmount = quantity * material.UnitPrice;

            material.StockQuantity -= quantity;
            transaction.StockAfter = material.StockQuantity;

            _context.MaterialTransactions.Add(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        /// <summary>
        /// Инвентаризация (корректировка остатка)
        /// </summary>
        public async Task<MaterialTransaction> RecordInventoryAsync(MaterialTransaction transaction)
        {
            var material = await _context.Materials.FindAsync(transaction.MaterialId);
            if (material == null) throw new ArgumentException("Материал не найден");

            var diff = transaction.Quantity - material.StockQuantity;
            transaction.Type = TransactionType.Inventory;
            transaction.Quantity = diff;
            transaction.TotalAmount = diff * material.UnitPrice;

            material.StockQuantity = transaction.Quantity;
            transaction.StockAfter = material.StockQuantity;

            _context.MaterialTransactions.Add(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        /// <summary>
        /// История операций по материалу
        /// </summary>
        public async Task<List<MaterialTransaction>> GetByMaterialAsync(int materialId)
        {
            return await _context.MaterialTransactions
                .Include(t => t.Material)
                .Include(t => t.PerformedByEmployee)
                .Where(t => t.MaterialId == materialId)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
        }

        /// <summary>
        /// История операций по проекту
        /// </summary>
        public async Task<List<MaterialTransaction>> GetByProjectAsync(int projectId)
        {
            return await _context.MaterialTransactions
                .Include(t => t.Material)
                .Include(t => t.PerformedByEmployee)
                .Where(t => t.ProjectId == projectId)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
        }

        /// <summary>
        /// Проверить материалы с критическим остатком
        /// </summary>
        public async Task<List<MaterialAlert>> GetCriticalStockAlertsAsync()
        {
            return await _context.Materials
                .Where(m => m.StockQuantity <= m.MinStockLevel)
                .Select(m => new MaterialAlert
                {
                    MaterialId = m.Id,
                    MaterialName = m.Name,
                    CurrentStock = m.StockQuantity,
                    CriticalLevel = m.MinStockLevel,
                    UnitOfMeasure = m.Unit ?? ""
                })
                .ToListAsync();
        }

        /// <summary>
        /// Потребность в материалах по проекту (план — факт)
        /// </summary>
        public async Task<List<MaterialRequirement>> GetMaterialRequirementsAsync(int projectId)
        {
            var plannedMaterials = await _context.ProjectMaterials
                .Include(pm => pm.Material)
                .Where(pm => pm.ProjectId == projectId)
                .ToListAsync();

            var requirements = new List<MaterialRequirement>();
            foreach (var pm in plannedMaterials)
            {
                var issued = await _context.MaterialTransactions
                    .Where(t => t.ProjectId == projectId && t.MaterialId == pm.MaterialId && t.Type == TransactionType.Issue)
                    .SumAsync(t => Math.Abs(t.Quantity));

                requirements.Add(new MaterialRequirement
                {
                    MaterialId = pm.MaterialId,
                    MaterialName = pm.Material?.Name ?? "Неизвестно",
                    PlannedQuantity = pm.PlannedQuantity,
                    IssuedQuantity = issued,
                    Remaining = pm.PlannedQuantity - issued,
                    UnitOfMeasure = pm.Material?.Unit ?? "",
                    UnitCost = pm.Material?.UnitPrice ?? 0,
                    TotalCost = (pm.PlannedQuantity - issued) * (pm.Material?.UnitPrice ?? 0)
                });
            }

            return requirements;
        }
    }

    public class MaterialAlert
    {
        public int MaterialId { get; set; }
        public string MaterialName { get; set; } = string.Empty;
        public decimal CurrentStock { get; set; }
        public decimal CriticalLevel { get; set; }
        public string UnitOfMeasure { get; set; } = string.Empty;
    }

    public class MaterialRequirement
    {
        public int MaterialId { get; set; }
        public string MaterialName { get; set; } = string.Empty;
        public decimal PlannedQuantity { get; set; }
        public decimal IssuedQuantity { get; set; }
        public decimal Remaining { get; set; }
        public string UnitOfMeasure { get; set; } = string.Empty;
        public decimal UnitCost { get; set; }
        public decimal TotalCost { get; set; }
    }
}
