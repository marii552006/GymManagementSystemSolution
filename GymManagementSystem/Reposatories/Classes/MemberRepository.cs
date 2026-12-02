using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Reposatories.Classes
{
    public class MemberRepository: IMemberRepository
    {
        private readonly GymDbContext _dbContext;
    public MemberRepository(GymDbContext dbContext){
            _dbContext = dbContext;
    }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
        IQueryable<Member> query = tracking? _dbContext.Members: _dbContext.Members.AsNoTracking();
        return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m => m.MemberSubscriptions.Where(ms => ms.EndDate >= now)
                .OrderBy(ms => ms.StartDate).Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(ms => ms.Id == memberId, ct);
        }
    }
}
