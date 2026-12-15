using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Service.Contracts;
using GymManagementSystem.Repositories;
using GymManagementSystem.ViewModels.MemberShipViewModels;
using AutoMapper;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Service
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembership _membershiprepository ;
        private readonly IMapper _mapper ;



        private readonly IPlanRepository _planrepository;
        private readonly IMemberRepository _memberRepository;

        public MembershipService(IMembership memberShipRepository , IMapper mapper , IMemberRepository memberRepository , IPlanRepository Planrepository)
            
        {
            _membershiprepository = memberShipRepository;
            _mapper = mapper;
            _memberRepository = memberRepository;
            _planrepository = Planrepository;

        }



        public async Task<IEnumerable<MemberShipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var memberships = await _membershiprepository.GetMembershipsWithPlanAndMembersAsync(ct);
            return _mapper.Map < IEnumerable<Membership> ,  IEnumerable < MemberShipViewModel > >(memberships);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForDropDownAsync(CancellationToken ct = default)
        {
            var Plans = await _planrepository.GetAllAsync( p =>p.IsActive ==true , ct);

            return _mapper.Map<IEnumerable<Plan>, IEnumerable<PlanSelectListViewModel>>(Plans);

        }


        public async Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct))
                return false;
            var plan = await _planrepository.FirstOrDefaultAsync(p => p.Id == model.PlanId , ct:ct);
            if (plan is null || ! plan.IsActive  )
            {
                return false;
            }

            if(model.StartDate < DateTime.Today)
            {
                return false;
            }
            var latest = await _membershiprepository.GetLatestMemberShipEndDate(model.MemberId, ct: ct);
            if (latest.HasValue && model.StartDate < latest)
            {
                model.StartDate = latest.Value;

            }
            var membershipTocreate = new Membership()
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = model.StartDate,
                EndDate = model.StartDate.AddDays(plan.DurationDays)
            };
            return await _membershiprepository.AddAsync(membershipTocreate, ct) > 0;
        }

        public async Task<bool> CancelMemberShipAsync(int id, CancellationToken ct)
        {
            var membership = await  _membershiprepository.FirstOrDefaultAsync(ms => ms.Id == id && ms.EndDate > DateTime.UtcNow, true, ct);
            if (membership is null) return false;

            if(membership.StartDate > DateTime.Now)// upcomming
            {
                await _membershiprepository.DeleteAsync(membership, ct);

            }
            else //active
            {
                membership.EndDate = DateTime.Now;

            }
            membership.UpdatedAt = DateTime.Now;
            return await _membershiprepository.UpdateAsync(ct) > 0;


        }
    }
}
