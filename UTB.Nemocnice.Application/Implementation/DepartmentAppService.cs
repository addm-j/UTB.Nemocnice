using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Repository;

namespace UTB.Nemocnice.Application.Implementation
{
    public class DepartmentAppService : IDepartmentAppService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentAppService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<IEnumerable<Department>> SelectAll()
        {
            return await _departmentRepository.GetAllAsync();
        }

        public async Task<Department?> SelectById(int id)
        {
            return await _departmentRepository.GetByIdAsync(id);
        }

        public async Task Create(Department department)
        {
            await _departmentRepository.AddAsync(department);
            await _departmentRepository.SaveChangesAsync();
        }

        public async Task<bool> Edit(Department department)
        {
            var existing = await _departmentRepository.GetByIdAsync(department.Id);
            if (existing == null)
            {
                return false;
            }

            existing.Name = department.Name;
            existing.Description = department.Description;

            return await _departmentRepository.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var department = await _departmentRepository.GetByIdAsync(id);
            if (department != null)
            {
                _departmentRepository.Delete(department);
                return await _departmentRepository.SaveChangesAsync();
            }
            return false;
        }
    }
}