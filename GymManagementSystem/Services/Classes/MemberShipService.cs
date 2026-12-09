using AutoMapper;
using GymManagementSystem.Reposatories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberShips;

namespace GymManagementSystem.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberRepository _memberRepository;

        public MemberShipService(IMemberShipRepository memberShipRepository, IMapper mapper, IPlanRepository planRepository,IMemberRepository memberRepository)
        {
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
            _planRepository = planRepository;
            _memberRepository = memberRepository;
        }

        public async Task<bool> CancelMemberShipsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var memberShip = await _memberShipRepository.FirstOrDefaultAsync(ms => ms.MemberId == memberId && ms.EndDate > now,tracking:true, ct:ct);
            if (memberShip is null)
            {
                return false;
            }
            int affected;
           if (memberShip.StartDate > now)
            {
                affected = await _memberShipRepository.DeleteAsync(memberShip, ct);
            }
            else
            {
                memberShip.EndDate = now;
                memberShip.UpdatedAt = now;
                affected = await _memberShipRepository.UpdateAsync(ct);
            }
            return affected > 0;
        }

        public async Task<bool> CreateMemberShipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct))
            {
                return false;
            }
            var plan = await _planRepository.GetPlanByIdAsync(model.PlanId, ct);
            if(plan is null || !plan.IsActive)
            {
                return false;
            }

            var now = DateTime.Now;
            var startDate = model.StartDate ?? now;
            if(startDate.Date < now.Date)
            {
                return false;
            }
            var latestEndDate = await _memberShipRepository.GetLatestEndDateAsync(model.MemberId, now, ct);
            if(latestEndDate.HasValue && startDate < latestEndDate.Value)
            {
               startDate= latestEndDate.Value;
            }
            var entity = new Entities.MemberShip
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                CreatedAt = now,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
          return await _memberShipRepository.AddAsync(entity, ct) > 0;   

        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default)
        {
            var memberShips = await _memberShipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberShips);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAll(p=> p.IsActive,ct );
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
