using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.ViewModels;

namespace UTB.Nemocnice.Application.Abstraction
{
    public interface IUserAppService
    {
        Task<IList<UserViewModel>> SelectAll();
        Task<EditUserViewModel?> SelectById(int id);
        Task<string[]?> Create(CreateUserViewModel model);
        Task<string[]?> Edit(EditUserViewModel model);
        Task<string[]?> Delete(int id);
    }
}