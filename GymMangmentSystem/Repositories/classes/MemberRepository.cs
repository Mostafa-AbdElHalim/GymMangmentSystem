using GymMangmentSystem.Context;
using GymMangmentSystem.Entities;
using GymMangmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Linq.Expressions;

namespace GymMangmentSystem.Repositories.classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _GymDbContext;

        public MemberRepository(  GymDbContext gymDbContext)
        {
            _GymDbContext = gymDbContext;
        }

        public async Task<bool> Add(Member member, CancellationToken ct = default)
        {
            
          
              _GymDbContext.Members.Add(member );
           return await SaveChangesAsync(ct) > 0;

        }

        public Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return _GymDbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await   _GymDbContext.Members.AsNoTracking().ToListAsync(ct);


        }

        public Task<Member?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            return _GymDbContext.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        private Task<int> SaveChangesAsync(CancellationToken ct)
        {
            return _GymDbContext.SaveChangesAsync(ct);
        }
    }
}
