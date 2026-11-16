using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Repository;

namespace UTB.Nemocnice.Application.Implementation
{
    public class DoctorAppService : IDoctorAppService
    {
        private readonly IDoctorRepository _doctorRepository;

        public DoctorAppService(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        public async Task<IEnumerable<Doctor>> SelectAll()
        {
            return await _doctorRepository.GetAllAsync();
        }
    }
}