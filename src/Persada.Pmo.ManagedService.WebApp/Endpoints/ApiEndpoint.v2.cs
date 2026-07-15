namespace Persada.Pmo.ManagedService.WebApp.Endpoints;

public static partial class ApiEndpoints
{
    public static class IdentityV2
    {
        public const string Login = "api/v2/auth/login";
    }

    public static class TaskV2
    {
        public const string GetAssignedTasks = "api/v2/tasks/assigned-to";
        public const string GetDelegatedSpvTasks = "api/v2/tasks/delegated-spv-to";
        public const string GetTask = "api/v2/task";
        public const string TakeTask = "api/v2/task/take";
        public const string CloseTask = "api/v2/task/close";
    }

    public static class ManagedServiceV2
    {
        public const string GetSiteList = "api/v2/ms/site-list";
        public const string GetSiteDetail = "api/v2/ms/site-detail";
    }

    public static class PreventiveMaintenanceV2
    {
        public const string GetPmChecklist = "api/v2/pm/checklist";
        public const string GetPmByTaskId = "api/v2/pm/task";
        public const string SubmitPm = "api/v2/pm/submit";
        public const string EditPm = "api/v2/pm/edit";
        public const string RevisePm = "api/v2/pm/revise";
        public const string ReviewPm = "api/v2/pm/review";
    }

    public static class KeyCheckoutV2
    {
        public const string GetKeyCheckoutByFmId = "api/v2/key-checkout/assigned-to-fm";
        public const string OnKeyCheckout = "api/v2/key-checkout/checkout";
        public const string OnKeyReturn = "api/v2/key-checkout/return";
        public const string OnRejectCheckout = "api/v2/key-checkout/reject";
    }

    public static class SmartlockTokenCheckoutV2
    {
        public const string SubmitSmartlockTokenCheckout = "api/v2/smartlock-token/submit";
        public const string GetSmartLockTokenCheckoutsByEmail = "api/v2/smartlock-token/requester-email";
    }

    public static class PermitV2
    {
        public const string GetPermitApprovalSchemas = "api/v2/permit/approval-schemas";
        public const string GetPermitOnWaitingApprovals = "api/v2/permit/on-waiting-approvals";
        public const string GetPermitDetail = "api/v2/permit/detail";
        public const string GetPermitListByApplicant = "api/v2/permit/list/by-applicant";

        public const string SubmitPermitRequest = "api/v2/permit/submit-request";
        public const string ApprovePermit = "api/v2/permit/approve";
        public const string RejectPermit = "api/v2/permit/reject";
        public const string DownloadPermitDocument = "api/v2/permit/document-download";
    }

    public static class AuditIspAcquisitionV2
    {
        public const string GetDeviceAuditsByTaskId = "api/v2/isp-acquisition/audits/task";
        public const string SubmitDeviceAudit = "api/v2/isp-acquisition/audit/submit";
        public const string EditDeviceAudit = "api/v2/isp-acquisition/audit/edit";
    }

    public static class LastMileV2
    {
        public const string SubmitLastMileAudit = "api/v2/last-mile/submit";
        public const string GetLastMilePreviews = "api/v2/last-mile/preview-list";
        public const string GetLastMileDetailById = "api/v2/last-mile/detail";
    }

    public static class MediaPipelineV2
    {
        public const string UploadStreamedManagedService = "api/v2/managed-service/media/image/upload-streamed";
        public const string UploadStreamedIspAcquisition = "api/v2/isp-acquisition/media/image/upload-streamed";
        public const string UploadStreamedLastMile = "api/v2/last-mile/media/image/upload-streamed";
        public const string UploadStreamedSmartLockTokenCheckout = "api/v2/smartlock-token-checkout/media/image/upload-streamed";
        public const string UploadStreamedKeyCheckout = "api/v2/key-checkout/media/image/upload-streamed";
        public const string UploadStreamedPermit = "api/v2/permit/media/image/upload-streamed";
    }
}