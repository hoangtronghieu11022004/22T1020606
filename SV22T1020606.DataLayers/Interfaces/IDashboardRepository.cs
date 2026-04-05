using SV22T1020606.Models.Dashboard;

namespace SV22T1020606.DataLayers.Interfaces
{
    public interface IDashboardRepository
    {
        Task<DashboardViewModel> GetDashboardDataAsync();
    }
}