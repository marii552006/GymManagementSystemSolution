using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Classes;
using System.Linq.Expressions;

namespace GymManagementSystem.Reposatories.Interfaces
{
    public interface IMemberShipRepository: IGenericRepository<MemberShip>
    {
        Task<List<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId,DateTime now ,CancellationToken ct = default);
    }
}
