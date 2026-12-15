using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Application.Abstraction
{
    public interface IMedicalRecordAppService
    {
        Task<IEnumerable<MedicalRecord>> SelectAll();
        Task<MedicalRecordViewModel?> SelectViewModelById(int id);
        Task Create(MedicalRecordViewModel model);
        Task<bool> Edit(MedicalRecordViewModel model);
        Task<bool> Delete(int id);
        Task<IEnumerable<MedicalRecord>> SelectByPatientId(int patientId);
    }
}