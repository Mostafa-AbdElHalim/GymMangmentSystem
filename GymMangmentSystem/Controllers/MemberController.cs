using GymManagement.ViewModels.Members;
using GymMangmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _memberService.GetAllAsync();
            return View(result);
        }

        public async Task<IActionResult> Create()
        {
            return  View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel createMemberViewModel , CancellationToken ct = default)
        {
            
           var result = await _memberService.AddAsync(createMemberViewModel, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Email or Phone number already exists.";
                return View(createMemberViewModel);
            }
            TempData["SuccessMessage"] = "Member added successfully.";
            return RedirectToAction(nameof(Index));

        }


        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var memberDetails = await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberDetails is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberDetails);
        }
    }
}
