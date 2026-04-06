using ConstructionLib.Models;
using ConstructionLib.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Services
{
    /// <summary>
    /// Сервис для работы с подрядчиками
    /// </summary>
    public class ContractorService
    {
        private readonly IContractorRepository _contractorRepository;

        public ContractorService(IContractorRepository contractorRepository)
        {
            _contractorRepository = contractorRepository;
        }

        /// <summary>
        /// Получить всех подрядчиков
        /// </summary>
        public async Task<IEnumerable<Contractor>> GetAllContractorsAsync()
        {
            return await _contractorRepository.GetAllAsync();
        }

        /// <summary>
        /// Получить подрядчика по ID
        /// </summary>
        public async Task<Contractor?> GetContractorByIdAsync(int id)
        {
            return await _contractorRepository.GetByIdAsync(id);
        }

        /// <summary>
        /// ✅ Добавление нового подрядчика
        /// </summary>
        public async Task AddContractorAsync(Contractor contractor)
        {
            if (contractor == null)
                throw new ArgumentNullException(nameof(contractor));

            if (string.IsNullOrWhiteSpace(contractor.Name))
                throw new ArgumentException("Название подрядчика обязательно", nameof(contractor));

            await _contractorRepository.AddAsync(contractor);
        }

        /// <summary>
        /// ✅ Обновление существующего подрядчика
        /// </summary>
        public async Task UpdateContractorAsync(Contractor contractor)
        {
            if (contractor == null)
                throw new ArgumentNullException(nameof(contractor));

            if (contractor.Id == 0)
                throw new ArgumentException("ID подрядчика должен быть установлен", nameof(contractor));

            await _contractorRepository.UpdateAsync(contractor);
        }

        /// <summary>
        /// ✅ Удаление подрядчика по ID
        /// </summary>
        public async Task DeleteContractorAsync(int id)
        {
            await _contractorRepository.DeleteAsync(id);
        }

        /// <summary>
        /// ✅ Поиск подрядчиков
        /// </summary>
        public async Task<IEnumerable<Contractor>> SearchContractorsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllContractorsAsync();

            var contractors = await _contractorRepository.GetAllAsync();
            return contractors.Where(c =>
                c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                c.Inn.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                c.ContactPerson.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Получить подрядчиков по рейтингу
        /// </summary>
        public async Task<IEnumerable<Contractor>> GetContractorsByRatingAsync(int minRating)
        {
            var contractors = await _contractorRepository.GetAllAsync();
            return contractors.Where(c => c.Rating >= minRating);
        }
    }
}