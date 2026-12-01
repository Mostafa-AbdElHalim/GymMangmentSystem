using GymMangmentSystem.Entities;
using System.Linq.Expressions;

namespace GymMangmentSystem.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

        Task<bool> Add(Member member, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);

        Task<Member?> GetMemberByIdAsync(int id, CancellationToken ct = default);
    }
}
