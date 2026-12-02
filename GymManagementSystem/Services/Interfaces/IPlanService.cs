using GymManagementSystem.ViewModels.Plan;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IPlanService
    {
    Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
    Task<UpdatePlanViewModel?> GetPlanViewModelAsync(int PlanId, CancellationToken ct = default);
    Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default);

    Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default);
    }
}
