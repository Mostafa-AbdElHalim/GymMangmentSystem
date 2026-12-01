using GymMangmentSystem.Context;
using GymMangmentSystem.Entities;
using GymMangmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangmentSystem.Repositories.classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDbContext _context;

        public MemberShipRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<bool> GetAllMemberShipsAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.MemberShips.AnyAsync(predicate, ct);
        }
    }
}
