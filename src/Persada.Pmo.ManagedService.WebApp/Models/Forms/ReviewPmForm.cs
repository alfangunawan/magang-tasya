
namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class ReviewPmForm
{
    public string? Remark { get; set; }
    public bool? IsApproved { get; set; }
    public bool IsReviewed { get; set; } = false;

    public string ApprovalStatus => IsApproved switch
    {
        true => "approved",
        false => "rejected",
        null => "pending"
    };

    public bool EnableApprove => !IsReviewed || IsApproved != true;
    public bool EnableReject => !IsReviewed || IsApproved != false;

    public void ApprovePm()
    {
        IsApproved = true;
        IsReviewed = true;
    }

    public void RejectPm()
    {
        IsApproved = false;
        IsReviewed = true;
    }

    public void Reset()
    {
        Remark = null;
        IsApproved = null;
        IsReviewed = false;
    }
}
