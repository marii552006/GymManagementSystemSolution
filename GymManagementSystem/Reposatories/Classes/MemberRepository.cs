using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Reposatories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
    private readonly GymDbContext _dbContext;
    public MemberRepository(GymDbContext dbContext):base(dbContext)
    {
            _dbContext = dbContext;
    }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m => m.MemberSubscriptions.Where(ms => ms.EndDate >= now).OrderBy(ms => ms.StartDate).Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(ms => ms.Id == memberId, ct);
        }

        public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return _set.AsNoTracking().Where(m => m.Id == memberId).Select(m => m.Photo).FirstOrDefaultAsync(ct);
        }
    }
    }
