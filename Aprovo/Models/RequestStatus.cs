namespace Aprovo.Models;

public enum RequestStatus
{
    PendingSupervisorApproval = 0,
    Approved = 1,
    Searching = 2,
    Ready = 3,
    PickedUpTesting = 4,
    CodesEntered = 5,
    ExitReady = 6,
    Completed = 7
}
