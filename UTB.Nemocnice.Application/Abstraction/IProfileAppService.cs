using System.Threading.Tasks;
using UTB.Nemocnice.Application.ViewModels;

namespace UTB.Nemocnice.Application.Abstraction
{
    public interface IProfileAppService
    {
        Task<ProfileViewModel?> GetProfileAsync(int userId);
        Task<string[]?> UpdateProfileAsync(int userId, ProfileViewModel model);
    }
}