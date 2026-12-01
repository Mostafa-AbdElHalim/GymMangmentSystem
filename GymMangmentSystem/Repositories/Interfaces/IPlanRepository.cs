using GymMangmentSystem.Entities;



namespace GymMangmentSystem.Repositories
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default);

        Task<Plan> GetPlanByIdAsync(int id, CancellationToken ct = default);

        Task<int> ApplyUpdateAsync( CancellationToken ct = default);

    }
}
