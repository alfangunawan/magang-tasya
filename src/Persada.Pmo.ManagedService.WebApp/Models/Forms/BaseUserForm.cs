namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public class BaseUserForm
{
    public const string TypePersadaAccount = "persada";
    public const string TypeFmeAccount = "ms_fme";
    public const string TypeAuditIspAccount = "audit_isp_acquisition";
    public const string TypeViewOnlyIspAccount = "view_only_isp_acquisition";
    public const string TypePermitGuestAccess = "permit_guest_access";

    public const string AccessManageService = "managed_service";
    public const string AccessIspAcquisition = "isp_acquisition";
    public const string AccessPermitAndKeyManagement = "permit_and_access";

    public string[] RoleOptions =>
    [
        "manager",
        "admin",
        "supervisor",
        "technician",
        "guest",
        "sales"
    ];

    //TODO: refactor, use const
    public string[] PermissionOptions =>
    [
        "can_grant_permission",
        "can_manage_pm_checklist",
        "can_add_isp_master",
        "can_edit_isp_master",
        "can_add_area_master",
        "can_edit_area_master",
        "can_add_master",
        "can_edit_master",
        "can_add_user",
        "can_edit_user",
        "can_manage_permit",
        "can_acknowledge_tc"
    ];

    public string[] AccountTypeOptions =>
    [
        TypePersadaAccount,
        TypeFmeAccount,
        TypeAuditIspAccount,
        TypeViewOnlyIspAccount,
        TypePermitGuestAccess
    ];

    public string[] AccessGroupOptions =>
    [
        AccessManageService,
        AccessIspAcquisition,
        AccessPermitAndKeyManagement
    ];

    public string AccountType { get; set; } = TypePersadaAccount;
    public bool IsViewOnlyIspAcquisition => AccountType == TypeViewOnlyIspAccount;
    public bool IsPermitGuestAccess => AccountType == TypePermitGuestAccess;
    public bool IsAuditIsp => AccountType == TypeAuditIspAccount;
    public bool IsFme => AccountType == TypeFmeAccount;

    public bool UseAccountTemplate()
    {
        return !IsFme
            && !IsViewOnlyIspAcquisition
            && !IsPermitGuestAccess
            && !IsAuditIsp;
    }
}