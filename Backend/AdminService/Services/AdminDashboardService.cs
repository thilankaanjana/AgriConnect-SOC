using AdminService.DTOs;

namespace AdminService.Services
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly IUserManagementService _userService;
        private readonly ITransactionMonitoringService _transactionService;
        private readonly IActivityLogService _activityLogService;

        public AdminDashboardService(
            IUserManagementService userService,
            ITransactionMonitoringService transactionService,
            IActivityLogService activityLogService)
        {
            _userService = userService;
            _transactionService = transactionService;
            _activityLogService = activityLogService;
        }

        public async Task<AdminDashboardDto> GetDashboardAsync(string? bearerToken)
        {
            var users = await _userService.GetUsersAsync(null, bearerToken);
            var txSummary = await _transactionService.GetTransactionSummaryAsync(bearerToken);
            var recentActivities = await _activityLogService.GetRecentActivitiesAsync(8);

            return new AdminDashboardDto
            {
                Users = users.Count,
                Farmers = users.Count(u => u.Role.Equals("Farmer", StringComparison.OrdinalIgnoreCase)),
                Suppliers = users.Count(u => u.Role.Equals("Supplier", StringComparison.OrdinalIgnoreCase)),
                Officers = users.Count(u => u.Role.Equals("Officer", StringComparison.OrdinalIgnoreCase)),
                SupplyRequests = txSummary.SupplyRequests,
                Quotations = txSummary.Quotations,
                ConfirmedOrders = txSummary.ConfirmedOrders,
                OrderValue = txSummary.OrderValue,
                RecentActivities = recentActivities
            };
        }
    }
}