using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Reposatories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
    }
}
