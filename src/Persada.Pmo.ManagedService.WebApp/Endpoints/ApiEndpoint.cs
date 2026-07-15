namespace Persada.Pmo.ManagedService.WebApp.Endpoints;

public static partial class ApiEndpoints
{
    public static class Identity
    {
        public const string Login = "api/auth/login";
    }

    public static class Task
    {
        public const string GetAssignedTasks = "api/tasks/assigned-to";
        public const string GetDelegatedSpvTasks = "api/tasks/delegated-spv-to";
        public const string GetTask = "api/task";
        public const string TakeTask = "api/task/take";
        public const string CloseTask = "api/task/close";
    }

    public static class ManagedService
    {
        public const string GetSiteList = "api/ms/site-list";
        public const string GetSiteDetail = "api/ms/site-detail";
    }

    public static class PreventiveMaintenance
    {
        public const string GetPmChecklist = "api/pm/checklist";
        public const string GetPmByTaskId = "api/pm/task";
        public const string SubmitPm = "api/pm/submit";
        public const string EditPm = "api/pm/edit";
        public const string RevisePm = "api/pm/revise";
        public const string ReviewPm = "api/pm/review";

        public const string GetPmMatrixReport = "api/pm/report-matrix";
    }

    public static class KeyCheckout
    {
        public const string GetKeyCheckoutByFmId = "api/key-checkout/assigned-to-fm";
        public const string OnKeyCheckout = "api/key-checkout/checkout";
        public const string OnKeyReturn = "api/key-checkout/return";
        public const string OnRejectCheckout = "api/key-checkout/reject";
    }

    public static class SmartlockTokenCheckout
    {
        public const string SubmitSmartlockTokenCheckout = "api/smartlock-token/submit";
        public const string GetSmartLockTokenCheckoutsByEmail = "api/smartlock-token/requester-email";
    }

    public static class Permit
    {
        public const string GetPermitApprovalSchemas = "api/permit/approval-schemas";
        public const string GetPermitOnWaitingApprovals = "api/permit/on-waiting-approvals";
        public const string GetPermitDetail = "api/permit/detail";
        public const string GetPermitListByApplicant = "api/permit/list/by-applicant";

        public const string SubmitPermitRequest = "api/permit/submit-request";
        public const string ApprovePermit = "api/permit/approve";
        public const string RejectPermit = "api/permit/reject";
        public const string DownloadPermitDocument = "api/permit/document-download";
    }

    public static class AuditIspAcquisition
    {
        public const string GetDeviceAuditsByTaskId = "api/isp-acquisition/audits/task";
        public const string SubmitDeviceAudit = "api/isp-acquisition/audit/submit";
        public const string EditDeviceAudit = "api/isp-acquisition/audit/edit";
    }

    public static class LastMile
    {
        public const string SubmitLastMileAudit = "api/last-mile/submit";
        public const string GetLastMilePreviews = "api/last-mile/preview-list";
        public const string GetLastMileDetailById = "api/last-mile/detail";
    }

    public static class MediaPipeline
    {
        public const string UploadStreamedManagedService = "api/managed-service/media/image/upload-streamed";
        public const string UploadStreamedIspAcquisition = "api/isp-acquisition/media/image/upload-streamed";
        public const string UploadStreamedLastMile = "api/last-mile/media/image/upload-streamed";

        public const string UploadStreamedSmartLockTokenCheckout = "api/smartlock-token-checkout/media/image/upload-streamed";
        public const string UploadStreamedKeyCheckout = "api/key-checkout/media/image/upload-streamed";
        public const string UploadStreamedPermit = "api/permit/media/image/upload-streamed";
    }
}