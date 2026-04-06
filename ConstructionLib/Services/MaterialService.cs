using ConstructionLib.Models;
using ConstructionLib.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Services
{
    /// <summary>
    /// Сервис для работы с материалами
    /// </summary>
    public class MaterialService
    {
        private readonly IMaterialRepository _materialRepository;

        public MaterialService(IMaterialRepository materialRepository)
        {
            _materialRepository = materialRepository;
        }

        /// <summary>
        /// Получить все материалы
        /// </summary>
        public async Task<IEnumerable<Material>> GetAllMaterialsAsync()
        {
            return await _materialRepository.GetAllAsync();
        }

        /// <summary>
        /// Получить материал по ID
        /// </summary>
        public async Task<Material?> GetMaterialByIdAsync(int id)
        {
            return await _materialRepository.GetByIdAsync(id);
        }

        /// <summary>
        /// Получить материалы по категории
        /// </summary>
        public async Task<IEnumerable<Material>> GetMaterialsByCategoryAsync(int categoryId)
        {
            return await _materialRepository.GetByCategoryAsync(categoryId);
        }

        /// <summary>
        /// Материалы с низким остатком
        /// </summary>
        public async Task<IEnumerable<Material>> GetLowStockMaterialsAsync()
        {
            var materials = await _materialRepository.GetAllAsync();
            return materials.Where(m => m.StockQuantity <= m.MinStockLevel);
        }

        /// <summary>
        /// Поиск материалов
        /// </summary>
        public async Task<IEnumerable<Material>> SearchMaterialsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllMaterialsAsync();

            var materials = await _materialRepository.GetAllAsync();
            return materials.Where(m =>
                m.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                m.Article.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                (m.Category?.Name != null && m.Category.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)));
        }

        /// <summary>
        /// Материалы в наличии
        /// </summary>
        public async Task<IEnumerable<Material>> GetInStockMaterialsAsync()
        {
            return await _materialRepository.GetInStockAsync();
        }

        /// <summary>
        /// Добавление нового материала
        /// </summary>
        public async Task<Material> CreateMaterialAsync(Material material)
        {
            if (material == null)
                throw new ArgumentNullException(nameof(material));

            if (string.IsNullOrWhiteSpace(material.Name))
                throw new ArgumentException("Название материала обязательно", nameof(material));

            if (string.IsNullOrWhiteSpace(material.Article))
                throw new ArgumentException("Артикул материала обязателен", nameof(material));

            // Гарантируем корректные значения
            if (material.StockQuantity < 0) material.StockQuantity = 0;
            if (material.MinStockLevel < 0) material.MinStockLevel = 0;
            if (material.UnitPrice < 0) material.UnitPrice = 0;

            return await _materialRepository.AddAsync(material);
        }

        /// <summary>
        /// Обновление существующего материала
        /// </summary>
        public async Task<Material> UpdateMaterialAsync(Material material)
        {
            if (material == null)
                throw new ArgumentNullException(nameof(material));

            if (material.Id == 0)
                throw new ArgumentException("ID материала должен быть установлен", nameof(material));

            // Гарантируем корректные значения
            if (material.StockQuantity < 0) material.StockQuantity = 0;
            if (material.MinStockLevel < 0) material.MinStockLevel = 0;
            if (material.UnitPrice < 0) material.UnitPrice = 0;

            return await _materialRepository.UpdateAsync(material);
        }

        /// <summary>
        /// Удаление материала по ID
        /// </summary>
        public async Task DeleteMaterialAsync(int id)
        {
            await _materialRepository.DeleteAsync(id);
        }

        /// <summary>
        /// Обновить остаток материала
        /// </summary>
        public async Task UpdateStockAsync(int materialId, int quantity)
        {
            var material = await _materialRepository.GetByIdAsync(materialId);
            if (material != null)
            {
                material.StockQuantity += quantity;
                if (material.StockQuantity < 0)
                {
                    material.StockQuantity = 0;
                }
                await _materialRepository.UpdateAsync(material);
            }
        }

        /// <summary>
        /// Проверить наличие критических остатков
        /// </summary>
        public async Task<bool> HasCriticalStockAsync(int materialId)
        {
            var material = await _materialRepository.GetByIdAsync(materialId);
            return material != null && material.StockQuantity <= material.MinStockLevel;
        }

        /// <summary>
        /// Получить общую стоимость материалов на складе
        /// </summary>
        public async Task<decimal> GetTotalStockValueAsync()
        {
            return await _materialRepository.GetTotalStockValueAsync();
        }

        /// <summary>
        /// Проверить существование материала по артикулу
        /// </summary>
        public async Task<bool> MaterialExistsByArticleAsync(string article)
        {
            return await _materialRepository.ExistsByArticleAsync(article);
        }
    }
}