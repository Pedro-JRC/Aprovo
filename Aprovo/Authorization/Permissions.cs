namespace Aprovo.Authorization;

public static class Permissions
{
    public const string Requests_Create = "Requests.Create";
    public const string Requests_View = "Requests.View";
    public const string Requests_Approve = "Requests.Approve";
    public const string Requests_SetSearching = "Requests.SetSearching";
    public const string Requests_SetReady = "Requests.SetReady";
    public const string Requests_PickupAndTest = "Requests.PickupAndTest";
    public const string Requests_EnterCodes = "Requests.EnterCodes";
    public const string Requests_MarkExitReady = "Requests.MarkExitReady";
    public const string Requests_MarkCompleted = "Requests.MarkCompleted";

    public const string Admin_Users_Manage = "Admin.Users.Manage";
    public const string Equipment_Manage = "Equipment.Manage";
}

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string Tecnico = "Tecnico";
    public const string Supervisor = "Supervisor";
    public const string Almacen = "Almacen";
}

public static class RolePermissionMap
{
    // Default mapping (not used for auth now, kept for reference/tests)
    public static readonly Dictionary<string, string[]> Map = new()
    {
        [RoleNames.Admin] = new[]
        {
            Permissions.Requests_Create,
            Permissions.Requests_View,
            Permissions.Requests_Approve,
            Permissions.Requests_SetSearching,
            Permissions.Requests_SetReady,
            Permissions.Requests_PickupAndTest,
            Permissions.Requests_EnterCodes,
            Permissions.Requests_MarkExitReady,
            Permissions.Requests_MarkCompleted,
            Permissions.Admin_Users_Manage,
            Permissions.Equipment_Manage
        },
        [RoleNames.Tecnico] = new[]
        {
            Permissions.Requests_Create,
            Permissions.Requests_View,
            Permissions.Requests_PickupAndTest,
            Permissions.Requests_EnterCodes
        },
        [RoleNames.Supervisor] = new[]
        {
            Permissions.Requests_View,
            Permissions.Requests_Approve,
            Permissions.Admin_Users_Manage
        },
        [RoleNames.Almacen] = new[]
        {
            Permissions.Requests_View,
            Permissions.Requests_SetSearching,
            Permissions.Requests_SetReady,
            Permissions.Requests_MarkExitReady,
            Permissions.Requests_MarkCompleted
        }
    };
}
