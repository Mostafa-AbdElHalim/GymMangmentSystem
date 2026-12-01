using GymManagement.ViewModels.Members;
using GymMangmentSystem.Entities;

namespace GymMangmentSystem.Services.Interfaces
{
    public interface IMemberService
    {

        Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct = default);

        Task<bool> AddAsync(CreateMemberViewModel createMemberViewModel, CancellationToken ct = default);

        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default);


    }
}
