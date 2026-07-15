using System.ComponentModel.DataAnnotations;
using Persada.Pmo.ManagedService.Core.Models.Entities;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class PermitApprovalSchemaForm : IValidatableObject
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Permit category wajib diisi.")]
    public string PermitCategory { get; set; } = string.Empty;
    public List<Guid?> ApprovalLineId { get; set; } = [];

    public IReadOnlyList<UserAccount> ApprovalLine { get; set; } = [];

    public SitePermitApprovalSchema CreateSitePermitApprovalSchema()
    {
        return new SitePermitApprovalSchema
        {
            Id = Id,
            PermitCategory = PermitCategory,
            ApprovalLine = GetApprovalLine()
        };
    }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (ApprovalLineId.Count == 0)
        {
            yield return new ValidationResult(
                "Minimal harus memiliki 1 approver.",
                [nameof(ApprovalLineId)]);
        }

        if (ApprovalLineId.Any(x => x is null))
        {
            yield return new ValidationResult(
                "Semua approver harus dipilih.",
                [nameof(ApprovalLineId)]);
        }

        bool hasDuplicate = ApprovalLineId
            .Where(x => x.HasValue)
            .GroupBy(x => x!.Value)
            .Any(g => g.Count() > 1);

        if (hasDuplicate)
        {
            yield return new ValidationResult(
                "Approver tidak boleh duplikat.",
                [nameof(ApprovalLineId)]);
        }
    }

    public void AddApproval()
    {
        ApprovalLineId.Add(null);
    }

    public void RemoveApproval(int index)
    {
        if (index < 0 || index >= ApprovalLineId.Count)
            return;

        ApprovalLineId.RemoveAt(index);
    }

    public void SetApproval(int index, Guid? approverId)
    {
        if (index < 0 || index >= ApprovalLineId.Count)
            return;

        ApprovalLineId[index] = approverId;
    }

    public Guid[] GetApprovalLine()
    {
        return ApprovalLineId
            .Where(x => x.HasValue)
            .Select(x => x!.Value)
            .ToArray();
    }

    public void SetApprovalLine(IEnumerable<Guid> approvalIds)
    {
        ApprovalLineId = approvalIds
            .Select(x => (Guid?)x)
            .ToList();
    }
}