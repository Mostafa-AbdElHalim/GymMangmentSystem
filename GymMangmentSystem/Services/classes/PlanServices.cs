using GymMangmentSystem.Entities;
using GymMangmentSystem.Repositories;
using GymMangmentSystem.Repositories.classes;
using GymMangmentSystem.Repositories.Interfaces;
using GymMangmentSystem.Services.Interfaces;
using GymMangmentSystem.ViewModels;
using GymMangmentSystem.ViewModels.Plan;
using System.Numerics;
using static System.Net.Mime.MediaTypeNames;


namespace GymMangmentSystem.Services.classes
{
    public class PlanServices : IPlanServices
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanServices(IPlanRepository planRepository , IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }

        public async Task<EditPlanViewModel> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);



            if (plan == null || !plan.IsActive) return null;


            var flag = await _memberShipRepository.GetAllMemberShipsAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (flag) return null;

            var editPlanViewModel = new EditPlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description
            };

            return editPlanViewModel;

        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {

            var plans = await _planRepository.GetAllPlansAsync(ct);

            var result = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                DurationDays = p.DurationDays,
                Description = p.Description,
                IsActive = p.IsActive
            });

            return result;
        }

        
        public async Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default)
        {
           var plan  = await  _planRepository.GetPlanByIdAsync(id, ct);

            if (plan is null) return false;

            if(plan.IsActive)
            {
        
            var flag = await _memberShipRepository.GetAllMemberShipsAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (flag) return false;
            }


            plan.IsActive = !plan.IsActive;

            return await _planRepository.ApplyUpdateAsync(ct) > 0;

        }

        
        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel editPlanViewModel, CancellationToken ct = default)
        {
            var planFromDb = await _planRepository.GetPlanByIdAsync(id, ct);

            if (planFromDb == null || !planFromDb.IsActive) return false;
            var flag = await _memberShipRepository.GetAllMemberShipsAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (flag) return false;

            planFromDb.Name = editPlanViewModel.Name;
            planFromDb.Price = editPlanViewModel.Price;
            planFromDb.DurationDays = editPlanViewModel.DurationDays;
            planFromDb.Description = editPlanViewModel.Description;

            var result = await _planRepository.ApplyUpdateAsync(ct);


            return result > 0;
        }
    }
}
