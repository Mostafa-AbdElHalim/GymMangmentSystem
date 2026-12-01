using GymMangmentSystem.Repositories.Interfaces;
using GymMangmentSystem.Services.Interfaces;
using GymMangmentSystem.ViewModels;
using GymMangmentSystem.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanServices _planServices;
        private readonly IMemberShipRepository _memberShipRepository;
        public PlanController(IPlanServices planServices , IMemberShipRepository memberShipRepository)
        {
            _planServices = planServices;
            _memberShipRepository = memberShipRepository;
        }



        [HttpGet]
        public async Task<IActionResult> Test(CancellationToken ct = default)
        {
            var plans = await _planServices.GetAllPlansAsync(ct);
            return View(plans);
        }




        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var editPlanViewModel = await _planServices.Edit(id, ct);

            if (editPlanViewModel is null)

            {
                TempData["Error"] = "Cannot edit this plan. It may be inactive or has active memberships.";
                return RedirectToAction(nameof(Test));
            }

            return View(editPlanViewModel);
        }





        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var result = await _planServices.UpdatePlanAsync(id, plan, ct);

            if (!result)
            {
                TempData["Error"] = "An error occurred while updating the plan. Please try again.";
                return RedirectToAction(nameof(Test));
            }
            TempData["Success"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Test));
        }

        [HttpPost]
        public async Task<IActionResult> Toggle([FromRoute] int id, CancellationToken ct = default)
        {
            var result = await _planServices.TogglePlanStatusAsync(id, ct);
            if (!result)
            {
                TempData["Error"] = "An error occurred while toggling the plan status.";
            }
            else
            {
                TempData["Success"] = "Plan status changed successfully.";
            }

            return RedirectToAction(nameof(Test));
        }
    }
    
}
