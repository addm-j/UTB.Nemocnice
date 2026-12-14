using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Application.Abstraction
{
    public interface IMedicalRecordAppService
    {
        Task<IEnumerable<MedicalRecord>> SelectAll();
        Task<MedicalRecord?> SelectById(int id);
        Task Create(MedicalRecord medicalRecord);
        Task<bool> Edit(MedicalRecord medicalRecord);
        Task<bool> Delete(int id);
        Task<IEnumerable<MedicalRecord>> SelectByPatientId(int patientId);
    }
}