using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberShipViewModels;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberShip();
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

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(d=>d.Address, opt => opt.MapFrom(s=> new Address()
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City,
             
                }
                
                ));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(d => d.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(d => d.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(d => d.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<UpdateMemberViewModel, Member>()
                .AfterMap((src, des) =>

                {
                    des.Address.BuildingNumber = src.BuildingNumber;
                    des.Address.Street = src.Street;
                    des.Address.City = src.City;

                });
                
        }

        private void MapMemberShip()
        {
            CreateMap<Membership, MemberShipViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
            CreateMap<Member, MemberSelectListViewModel>();

        }
    }
}