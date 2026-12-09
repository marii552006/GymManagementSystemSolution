using GymManagementSystem.ViewModels.MemberShips;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberShipService
    {
    Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default);

    Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);

    Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);

    Task<bool> CreateMemberShipAsync(CreateMembershipViewModel model, CancellationToken ct = default);

    Task<bool> CancelMemberShipsAsync(int memberId, CancellationToken ct = default);
    }
}
