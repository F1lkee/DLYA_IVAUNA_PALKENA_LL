using ConstructionLib.Models;
using ConstructionLib.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Services
{
    /// <summary>
    /// Сервис для работы с клиентами
    /// </summary>
    public class ClientService
    {
        private readonly IClientRepository _clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        /// <summary>
        /// Получить всех клиентов
        /// </summary>
        public async Task<IEnumerable<Client>> GetAllClientsAsync()
        {
            return await _clientRepository.GetAllAsync();
        }

        /// <summary>
        /// Получить клиента по ID
        /// </summary>
        public async Task<Client?> GetClientByIdAsync(int id)
        {
            return await _clientRepository.GetByIdAsync(id);
        }

        /// <summary>
        /// ✅ Добавление нового клиента
        /// </summary>
        public async Task AddClientAsync(Client client)
        {
            if (client == null)
                throw new ArgumentNullException(nameof(client));

            if (string.IsNullOrWhiteSpace(client.Name))
                throw new ArgumentException("Название клиента обязательно", nameof(client));

            await _clientRepository.AddAsync(client);
        }

        /// <summary>
        /// ✅ Обновление существующего клиента
        /// </summary>
        public async Task UpdateClientAsync(Client client)
        {
            if (client == null)
                throw new ArgumentNullException(nameof(client));

            if (client.Id == 0)
                throw new ArgumentException("ID клиента должен быть установлен", nameof(client));

            await _clientRepository.UpdateAsync(client);
        }

        /// <summary>
        /// ✅ Удаление клиента по ID
        /// </summary>
        public async Task DeleteClientAsync(int id)
        {
            await _clientRepository.DeleteAsync(id);
        }

        /// <summary>
        /// ✅ Поиск клиентов
        /// </summary>
        public async Task<IEnumerable<Client>> SearchClientsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllClientsAsync();

            var clients = await _clientRepository.GetAllAsync();
            return clients.Where(c =>
                c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                c.Inn.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                c.ContactPerson.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Получить клиентов по типу
        /// </summary>
        public async Task<IEnumerable<Client>> GetClientsByTypeAsync(ClientType type)
        {
            var clients = await _clientRepository.GetAllAsync();
            return clients.Where(c => c.Type == type);
        }
    }
}