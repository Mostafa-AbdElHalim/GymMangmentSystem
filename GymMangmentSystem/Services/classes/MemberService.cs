using GymManagement.ViewModels.Members;
using GymMangmentSystem.Entities;
using GymMangmentSystem.Repositories.Interfaces;
using GymMangmentSystem.Services.Interfaces;

namespace GymMangmentSystem.Services.classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<bool> AddAsync(CreateMemberViewModel createMemberViewModel, CancellationToken ct = default)
        {
           var isEmailTaken = await _memberRepository.AnyAsync(m => m.Email == createMemberViewModel.Email, ct);
           var isPhoneTaken = await _memberRepository.AnyAsync(m => m.Phone == createMemberViewModel.Phone, ct);
            if (isEmailTaken) return false;
            if (isPhoneTaken) return false;

            var member = new Member
            {
                Name = createMemberViewModel.Name,
                Email = createMemberViewModel.Email,
                Phone = createMemberViewModel.Phone,
                Gender = createMemberViewModel.Gender,
                Address = new Address
                {
                    Street = createMemberViewModel.Street,
                    City = createMemberViewModel.City,

                    Building = createMemberViewModel.BuildingNumber,
                },
                DateOfBirth = createMemberViewModel.DateOfBirth.ToDateTime(TimeOnly.MinValue),
            };

            return await _memberRepository.Add(member, ct);


        }

        public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var memberViewModels = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString(),
            });
            return memberViewModels;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
           var member = await _memberRepository.GetMemberByIdAsync(id ,ct);

            if (member is null)
            {
                return null;
                
            }
            return new MemberDetailsViewModel
           {
               Id = member.Id,
               Name = member.Name,
               Email = member.Email,
               Phone = member.Phone,
               Gender = member.Gender.ToString(),
               DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
               Address = $"{member.Address.Street}, {member.Address.Building}, {member.Address.City}"
            };
        }
    }
  
}
