using ConstructionLib.Models;
using ConstructionLib.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Services
{
    /// <summary>
    /// Сервис для работы с сотрудниками
    /// </summary>
    public class EmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            return await _employeeRepository.GetAllAsync();
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _employeeRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Employee>> GetActiveEmployeesAsync()
        {
            return await _employeeRepository.GetActiveAsync();
        }

        public async Task<IEnumerable<Employee>> GetEmployeesByPositionAsync(int positionId)
        {
            return await _employeeRepository.GetByPositionAsync(positionId);
        }

        /// <summary>
        /// ✅ ИСПРАВЛЕНО: Создание сотрудника
        /// </summary>
        public async Task<Employee> CreateEmployeeAsync(Employee employee)
        {
            // ✅ Не перезаписываем HireDate - берём из диалога (уже в UTC)
            // employee.HireDate = DateTime.Now;  // ❌ УДАЛИТЬ ЭТУ СТРОКУ!

            // ✅ Устанавливаем статус по умолчанию, если не выбран
            if (employee.Status == default)
            {
                employee.Status = EmployeeStatus.Active;
            }

            // ✅ Гарантируем UTC для HireDate, если вдруг не установлен
            if (employee.HireDate == default || employee.HireDate == DateTime.MinValue)
            {
                employee.HireDate = DateTime.UtcNow.Date;
            }

            return await _employeeRepository.AddAsync(employee);
        }

        /// <summary>
        /// ✅ ИСПРАВЛЕНО: Обновление сотрудника
        /// </summary>
        public async Task<Employee> UpdateEmployeeAsync(Employee employee)
        {
            // ✅ Если меняем статус на "Уволен" и нет даты увольнения - ставим сегодня
            if (employee.Status == EmployeeStatus.Terminated && !employee.TerminationDate.HasValue)
            {
                employee.TerminationDate = DateTime.UtcNow.Date;
            }

            return await _employeeRepository.UpdateAsync(employee);
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            await _employeeRepository.DeleteAsync(id);
        }

        /// <summary>
        /// Уволить сотрудника
        /// </summary>
        public async Task TerminateEmployeeAsync(int employeeId)
        {
            var employee = await _employeeRepository.GetByIdAsync(employeeId);
            if (employee != null)
            {
                employee.Status = EmployeeStatus.Terminated;
                // ✅ ИСПРАВЛЕНО: UtcNow вместо Now
                employee.TerminationDate = DateTime.UtcNow.Date;
                await _employeeRepository.UpdateAsync(employee);
            }
        }

        /// <summary>
        /// Изменить статус сотрудника
        /// </summary>
        public async Task ChangeStatusAsync(int employeeId, EmployeeStatus newStatus)
        {
            var employee = await _employeeRepository.GetByIdAsync(employeeId);
            if (employee != null)
            {
                employee.Status = newStatus;

                // ✅ Если увольняем - ставим дату увольнения
                if (newStatus == EmployeeStatus.Terminated && !employee.TerminationDate.HasValue)
                {
                    employee.TerminationDate = DateTime.UtcNow.Date;
                }

                await _employeeRepository.UpdateAsync(employee);
            }
        }
    }
}