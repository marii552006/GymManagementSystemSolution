using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Reposatories.Classes
{
    public class MemberShipRepository :GenericRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;
    public MemberShipRepository(GymDbContext dbContext): base(dbContext)
    {
            _dbContext = dbContext;
    }
      public async Task<List<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.Memberships.AsNoTracking()
                .Include(ms => ms.Member)
                .Include(ms => ms.Plan);

            if (predicate != null) query = query.Where(predicate);
            return await query.OrderBy(ms => ms.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Memberships
                 .Where(ms => ms.MemberId == memberId && ms.EndDate > now)
                 .MaxAsync(ms => (DateTime?)ms.EndDate, ct);
        }
    }
}
