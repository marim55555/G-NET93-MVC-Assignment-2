using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>();

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src =>
                    src.MemberSubscriptions != null && src.MemberSubscriptions.Any()
                        ? src.MemberSubscriptions.First().plan.Name
                        : null))


                .ForMember(dest => dest.MembershipStatus, opt => opt.MapFrom(src =>
                    src.MemberSubscriptions != null && src.MemberSubscriptions.Any()
                        ? src.MemberSubscriptions.First().Status
                        : null))


                .ForMember(dest => dest.MembershipStartDate, opt => opt.MapFrom(src =>
                    src.MemberSubscriptions != null && src.MemberSubscriptions.Any()
                        ? src.MemberSubscriptions.First().StartDate.ToShortDateString()
                        : null))


                .ForMember(dest => dest.MembershipEndDate, opt => opt.MapFrom(src =>
                    src.MemberSubscriptions != null && src.MemberSubscriptions.Any()
                        ? src.MemberSubscriptions.First().EndDate.ToShortDateString()
                        : null));
        }
    }
}