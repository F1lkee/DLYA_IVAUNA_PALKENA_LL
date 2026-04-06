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
    /// Управление актами КС-2 и справками КС-3
    /// </summary>
    public class KS2Service
    {
        private readonly ConstructionDbContext _context;

        public KS2Service(ConstructionDbContext context)
        {
            _context = context;
        }

        public async Task<KS2Document> CreateKS2Async(KS2Document document)
        {
            _context.KS2Documents.Add(document);
            await _context.SaveChangesAsync();
            return document;
        }

        public async Task<KS2Document?> GetKS2ByIdAsync(int id)
        {
            return await _context.KS2Documents
                .Include(k => k.Lines)
                .ThenInclude(l => l.WorkStage)
                .Include(k => k.Project)
                .Include(k => k.Contractor)
                .FirstOrDefaultAsync(k => k.Id == id);
        }

        public async Task<List<KS2Document>> GetKS2ByProjectAsync(int projectId)
        {
            return await _context.KS2Documents
                .Include(k => k.Lines)
                .Where(k => k.ProjectId == projectId)
                .OrderByDescending(k => k.DocumentDate)
                .ToListAsync();
        }

        public async Task<KS2Document> UpdateKS2Async(KS2Document document)
        {
            // Пересчитать итоги
            document.TotalAmount = document.Lines.Sum(l => l.TotalAmount);
            document.VatAmount = document.TotalAmount * document.VatPercent / 100;
            document.TotalWithVat = document.TotalAmount + document.VatAmount;

            _context.KS2Documents.Update(document);
            await _context.SaveChangesAsync();
            return document;
        }

        public async Task<KS2Line> AddLineAsync(KS2Line line)
        {
            line.TotalAmount = line.CurrentQuantity * line.UnitPrice;
            _context.KS2Lines.Add(line);
            await _context.SaveChangesAsync();

            // Пересчитать итог документа
            await RecalculateKs2TotalAsync(line.KS2DocumentId);
            return line;
        }

        public async Task DeleteLineAsync(int lineId)
        {
            var line = await _context.KS2Lines.FindAsync(lineId);
            if (line != null)
            {
                var docId = line.KS2DocumentId;
                _context.KS2Lines.Remove(line);
                await _context.SaveChangesAsync();
                await RecalculateKs2TotalAsync(docId);
            }
        }

        /// <summary>
        /// Подписать акт заказчиком
        /// </summary>
        public async Task SignKS2Async(int ks2Id)
        {
            var doc = await _context.KS2Documents.FindAsync(ks2Id);
            if (doc != null)
            {
                doc.IsSignedByClient = true;
                doc.SignedDate = DateTime.Now;
                doc.Status = KS2Status.Signed;
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Создать КС-3 на основе КС-2
        /// </summary>
        public async Task<KS3Document> GenerateKS3Async(int ks2Id)
        {
            var ks2 = await GetKS2ByIdAsync(ks2Id);
            if (ks2 == null) throw new ArgumentException("Акт КС-2 не найден");

            var existing = await _context.KS3Documents.FirstOrDefaultAsync(k => k.KS2DocumentId == ks2Id);
            if (existing != null) return existing;

            // Накопительный итог — все предыдущие подписанные КС-3
            var cumulativeTotal = await _context.KS3Documents
                .Where(k => k.ProjectId == ks2.ProjectId && k.PaymentStatus == PaymentStatus.Paid)
                .SumAsync(k => k.TotalWithVat);

            var ks3 = new KS3Document
            {
                DocumentNumber = $"КС-3-{ks2.DocumentNumber}",
                DocumentDate = ks2.DocumentDate,
                KS2DocumentId = ks2.Id,
                ProjectId = ks2.ProjectId,
                TotalAmount = ks2.TotalAmount,
                VatPercent = ks2.VatPercent,
                VatAmount = ks2.VatAmount,
                TotalWithVat = ks2.TotalWithVat,
                CumulativeTotal = cumulativeTotal + ks2.TotalWithVat,
                Deductions = 0,
                ToPay = ks2.TotalWithVat,
                PaymentStatus = PaymentStatus.NotPaid
            };

            _context.KS3Documents.Add(ks3);
            await _context.SaveChangesAsync();
            return ks3;
        }

        /// <summary>
        /// Отметить оплату
        /// </summary>
        public async Task MarkPaidAsync(int ks3Id)
        {
            var ks3 = await _context.KS3Documents.FindAsync(ks3Id);
            if (ks3 != null)
            {
                ks3.PaymentStatus = PaymentStatus.Paid;
                ks3.PaymentDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        private async Task RecalculateKs2TotalAsync(int ks2Id)
        {
            var total = await _context.KS2Lines
                .Where(l => l.KS2DocumentId == ks2Id)
                .SumAsync(l => l.TotalAmount);

            var doc = await _context.KS2Documents.FindAsync(ks2Id);
            if (doc != null)
            {
                doc.TotalAmount = total;
                doc.VatAmount = total * doc.VatPercent / 100;
                doc.TotalWithVat = total + doc.VatAmount;
                await _context.SaveChangesAsync();
            }
        }
    }
}
