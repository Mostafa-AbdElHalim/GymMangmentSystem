


using GymMangmentSystem.ViewModels.Plan;

namespace GymMangmentSystem.Services.Interfaces

{
    public interface IPlanServices
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

        Task<EditPlanViewModel> Edit(int id, CancellationToken ct = default);

        Task<bool> UpdatePlanAsync(int id, EditPlanViewModel editPlanViewModel, CancellationToken ct = default);

        Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default);

    }
}
