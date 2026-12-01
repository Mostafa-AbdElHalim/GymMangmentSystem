using GymMangmentSystem.Context;
using GymMangmentSystem.Entities;
using GymMangmentSystem.Repositories.Interfaces;
using GymMangmentSystem.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Text;

namespace GymMangmentSystem.Repositories.classes
{
    public class PlanRepository : IPlanRepository


    {
        private readonly GymDbContext _GymDbContext;

        public PlanRepository( GymDbContext gymDbContext)
        {
            _GymDbContext = gymDbContext;
        }

        public async Task<int> ApplyUpdateAsync(CancellationToken ct = default)
        {
           return await _GymDbContext.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
            return await _GymDbContext.Plans.AsNoTracking().ToListAsync(ct);
             
        }

        public async Task<Plan> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _GymDbContext.Plans.FindAsync(id, ct);
        }
    }
}
