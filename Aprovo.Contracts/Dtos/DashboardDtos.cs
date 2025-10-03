namespace Aprovo.Contracts.Dtos;

public class DashboardDto
{
    public UserInfo Me { get; set; } = new();
    public TechnicianSummary? Technician { get; set; }
    public ApprovalsSummary? Approvals { get; set; }
    public WarehouseSummary? Warehouse { get; set; }
    public List<RecentRequestItem> RecentRequests { get; set; } = new();
    public Dictionary<string, int> StatusCounts { get; set; } = new();

    // Average times in hours (based on user's scope)
    public double? AvgApprovalHours { get; set; }
    public double? AvgSearchingToReadyHours { get; set; }
    public double? AvgReadyToCompletedHours { get; set; }

    // Time series for charts
    public List<SeriesPoint> Series { get; set; } = new();

    public class SeriesPoint
    {
        public DateOnly Date { get; set; }
        public int Created { get; set; }
        public int Completed { get; set; }
    }

    public class UserInfo
    {
        public string Id { get; set; } = string.Empty;
        public string? Name { get; set; }
        public List<string> Roles { get; set; } = new();
    }

    public class TechnicianSummary
    {
        public int MineCount { get; set; }
        public int MineReadyCount { get; set; }
        public int MineInProgressCount { get; set; }
    }

    public class ApprovalsSummary
    {
        public int PendingCount { get; set; }
    }

    public class WarehouseSummary
    {
        public int ApprovedCount { get; set; }
        public int SearchingCount { get; set; }
        public int ExitReadyCount { get; set; }
    }

    public class RecentRequestItem
    {
        public int Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public string? Notes { get; set; }
    }
}
