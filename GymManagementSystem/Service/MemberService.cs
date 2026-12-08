using GymManagementSystem.Service.Contracts;
using GymManagementSystem.ViewModels.MemberViewModels;

using GymManagementSystem.Contexts;
using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories.Contract;
using AutoMapper;
namespace GymManagementSystem.Service
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;    
        private readonly IMapper _mapper;
        public MemberService(IMemberRepository memberRepository ,  IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct)
        {
            var Members = await _memberRepository.GetAllMemberAsync(ct);
            return _mapper.Map<IEnumerable<MemberViewModel>>(Members);



        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlanAsync(int id, CancellationToken ct)
        {
            var member= await _memberRepository.GetMemberByIdWithActiveOrUpcomingMembershipAsync(id, ct);

            if (member is null)
                return null;

 
            return _mapper.Map<MemberDetailsViewModel>(member);
        }
    }
}
