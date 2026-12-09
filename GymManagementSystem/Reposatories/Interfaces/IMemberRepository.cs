using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Reposatories.Interfaces
{
    public interface IMemberRepository: IGenericRepository<Member>
    {
    Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default);
   Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
