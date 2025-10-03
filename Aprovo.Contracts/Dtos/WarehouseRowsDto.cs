namespace Aprovo.Contracts.Dtos;

public class ApprovalsPendingRowDto { public int Id { get; set; } public DateTimeOffset CreatedAt { get; set; } public string? Notes { get; set; } }
public class WarehouseApprovedRowDto { public int Id { get; set; } public DateTimeOffset CreatedAt { get; set; } public string? Notes { get; set; } }
public class WarehouseSearchingRowDto { public int Id { get; set; } public DateTimeOffset? SearchingAt { get; set; } public string? Notes { get; set; } }
public class WarehouseCodesEnteredRowDto { public int Id { get; set; } public DateTimeOffset? CodesEnteredAt { get; set; } public string? Notes { get; set; } }
public class WarehouseExitReadyRowDto { public int Id { get; set; } public DateTimeOffset? ExitReadyAt { get; set; } public string? Notes { get; set; } }
