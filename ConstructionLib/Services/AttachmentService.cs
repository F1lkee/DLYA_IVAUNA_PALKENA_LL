using ConstructionLib.Data;
using ConstructionLib.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Services
{
    /// <summary>
    /// Управление вложениями (фото, акты, сертификаты)
    /// </summary>
    public class AttachmentService
    {
        private readonly ConstructionDbContext _context;
        private readonly string _storagePath;

        public AttachmentService(ConstructionDbContext context, string? storagePath = null)
        {
            _context = context;
            _storagePath = storagePath ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Attachments");
            Directory.CreateDirectory(_storagePath);
        }

        /// <summary>
        /// Сохранить вложение из файла
        /// </summary>
        public async Task<Attachment> UploadFileAsync(string filePath, Attachment attachment)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Файл не найден", filePath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(filePath)}";
            var destPath = Path.Combine(_storagePath, fileName);
            File.Copy(filePath, destPath);

            attachment.FileName = Path.GetFileName(filePath);
            attachment.FilePath = destPath;
            attachment.FileSize = new FileInfo(destPath).Length;
            attachment.ContentType = GetContentType(Path.GetExtension(filePath));
            attachment.UploadedAt = DateTime.Now;

            _context.Attachments.Add(attachment);
            await _context.SaveChangesAsync();
            return attachment;
        }

        /// <summary>
        /// Получить все вложения по проекту
        /// </summary>
        public async Task<List<Attachment>> GetByProjectAsync(int projectId)
        {
            return await _context.Attachments
                .Include(a => a.UploadedByEmployee)
                .Where(a => a.ProjectId == projectId)
                .OrderByDescending(a => a.UploadedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Получить все вложения по этапу
        /// </summary>
        public async Task<List<Attachment>> GetByStageAsync(int stageId)
        {
            return await _context.Attachments
                .Include(a => a.UploadedByEmployee)
                .Where(a => a.WorkStageId == stageId)
                .OrderByDescending(a => a.UploadedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Удалить вложение
        /// </summary>
        public async Task DeleteAttachmentAsync(int id)
        {
            var attachment = await _context.Attachments.FindAsync(id);
            if (attachment != null)
            {
                if (File.Exists(attachment.FilePath))
                    File.Delete(attachment.FilePath);

                _context.Attachments.Remove(attachment);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Статистика вложений по проекту
        /// </summary>
        public async Task<Dictionary<AttachmentType, int>> GetStatisticsByTypeAsync(int projectId)
        {
            return await _context.Attachments
                .Where(a => a.ProjectId == projectId)
                .GroupBy(a => a.Type)
                .ToDictionaryAsync(g => g.Key, g => g.Count());
        }

        private string GetContentType(string extension)
        {
            return extension.ToLower() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".dwg" => "application/acad",
                ".zip" => "application/zip",
                _ => "application/octet-stream"
            };
        }
    }
}
