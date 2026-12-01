using GymMangmentSystem.Entities;
using System.Linq.Expressions;

namespace GymMangmentSystem.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> GetAllMemberShipsAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
    }
}
