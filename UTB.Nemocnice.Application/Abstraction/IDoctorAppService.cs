using System.Collections.Generic;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Application.Abstraction
{
    public interface IDoctorAppService
    {
        Task<IEnumerable<Doctor>> SelectAll();
    }
}
