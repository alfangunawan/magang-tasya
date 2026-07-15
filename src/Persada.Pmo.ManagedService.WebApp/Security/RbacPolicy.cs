namespace Persada.Pmo.ManagedService.WebApp.Security;

public static class RbacPolicy
{
    public const string RoleDeveloper = "developer";
    public const string RoleManager = "manager";
    public const string HasElevatedPrivilege = "has_elevated_privilege";

    public const string CanCreateTask = "can_create_task";
    public const string CanManageMaster = "can_manage_master";
    public const string CanCloseTask = "can_close_task";
    public const string CanReviewPm = "can_review_pm";
    public const string CanAcknowledgeTC = "can_acknowledge_tc";

    public const string CanGrantPermission = "can_grant_permission";
    public const string CanManagePmChecklist = "can_manage_pm_checklist";
    public const string CanAddIspMaster = "can_add_isp_master";
    public const string CanEditIspMaster = "can_edit_isp_master";
    public const string CanAddAreaMaster = "can_add_area_master";
    public const string CanEditAreaMaster = "can_edit_area_master";
    public const string CanAddUser = "can_add_user";
    public const string CanEditUser = "can_edit_user";

    public const string ManagedServiceAccess = "managed_service_access";
    public const string IspAcquisitionAccess = "isp_acquisition_access";
    public const string UserManagementAccess = "user_management_access";

    public const string ViewOnlyIspAcquisition = "view_only_isp_acquisition";
}