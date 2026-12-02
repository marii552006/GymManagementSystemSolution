using AutoMapper;
using GymManagementSystem.ViewModels.Member;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.MemberSubscriptions.Select(mp => mp.Plan.Name).FirstOrDefault()))
                .ForMember(d => d.MembershipStartDate,
                    o => o.MapFrom(s => s.MemberSubscriptions.Any()
                        ? s.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipEndDate,
                    o => o.MapFrom(s => s.MemberSubscriptions.Any()
                        ? s.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipStatus, o => o.Ignore());
        }
    }
}
