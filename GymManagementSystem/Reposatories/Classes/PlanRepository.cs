using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Reposatories.Classes
{
    public class PlanRepository : IPlanRepository
    {

        private GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext){
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAll(Expression<Func<Plan, bool>> predicate = null, CancellationToken ct = default)
        {
        IQueryable<Plan> query = _dbContext.Plans;
        if(predicate != null)
            {
                query = query.Where(predicate);
            }
        return await query.ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
        try{
                return await _dbContext.SaveChangesAsync(ct);
        }
        catch(DbUpdateException ex){
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
