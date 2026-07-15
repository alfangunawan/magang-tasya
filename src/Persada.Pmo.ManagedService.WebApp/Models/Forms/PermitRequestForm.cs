using System.ComponentModel.DataAnnotations;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.WebApp.Contracts.ObjectStorage;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class PermitRequestForm : IValidatableObject
{
    [Required(ErrorMessage = "Site wajib dipilih.")]
    public string SiteId { get; set; } = default!;

    [Required(ErrorMessage = "Jenis permit wajib dipilih.")]
    public string PermitCategory { get; set; } = default!;

    public string UserScope { get; set; } = default!;

    // requester info
    [Required(ErrorMessage = "Nama lengkap wajib diisi.")]
    public string FullName { get; set; } = default!;

    [Required(ErrorMessage = "NIK KTP wajib diisi.")]
    [RegularExpression(
        @"^[0-9]{16}$",
        ErrorMessage = "NIK KTP harus terdiri dari 16 digit angka.")]
    public string Nik { get; set; } = default!;

    [Required(ErrorMessage = "Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    public string Email { get; set; } = default!;

    [Required(ErrorMessage = "Nomor telepon wajib diisi.")]
    public string PhoneNumber { get; set; } = default!;

    [Required(ErrorMessage = "Nama perusahaan wajib diisi.")]
    public string CompanyName { get; set; } = default!;

    [Required(ErrorMessage = "Tujuan kunjungan wajib diisi.")]
    public string PurposeVisit { get; set; } = default!;

    public ObjectMetadataResponse? ObjectMetadata { get; set; }

    [Required(ErrorMessage = "Foto KTP wajib diunggah.")]
    public string KtpPhoto { get; set; } = default!;

    [Required(ErrorMessage = "Foto ID Card Karyawan wajib diunggah.")]
    public string IdEmployeePhoto { get; set; } = default!;

    public List<Guid> ApprovalLine { get; set; } = [];

    // Permit period
    [Required(ErrorMessage = "Tanggal mulai permit wajib diisi.")]
    public DateTime ValidFrom { get; set; }

    [Required(ErrorMessage = "Tanggal selesai permit wajib diisi.")]
    public DateTime ValidTo { get; set; }

    public DateTime PermitExpiry
    {
        get => ValidFrom;
        set
        {
            ValidFrom = value;

            ValidTo = new DateTime(
                value.Year,
                value.Month,
                DateTime.DaysInMonth(value.Year, value.Month));
        }
    }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (ValidFrom == default)
        {
            yield return new ValidationResult(
                "Tanggal mulai permit wajib diisi.",
                [nameof(ValidFrom)]);

            yield break;
        }

        if (ValidTo == default)
        {
            yield return new ValidationResult(
                "Tanggal selesai permit wajib diisi.",
                [nameof(ValidTo)]);

            yield break;
        }

        if (ValidFrom.Date < DateTime.Today)
        {
            yield return new ValidationResult(
                "Tanggal mulai permit tidak boleh kurang dari hari ini.",
                [nameof(ValidFrom)]);
        }

        if (ValidTo.Date < ValidFrom.Date)
        {
            yield return new ValidationResult(
                "Tanggal selesai permit tidak boleh sebelum tanggal mulai permit.",
                [nameof(ValidTo)]);
        }

        if ((ValidTo.Date - ValidFrom.Date).TotalDays > 30)
        {
            yield return new ValidationResult(
                "Maksimal durasi permit adalah 30 hari.",
                [nameof(ValidTo)]);
        }
    }

    public bool IsSelectedSite
        => SiteId.IsNotEmptyString();

    public void SetKtpPhoto(ObjectMetadataResponse? objectMetadata)
    {
        if (objectMetadata is null)
            return;

        KtpPhoto = objectMetadata.FileName;
    }

    public void SetEmployeeIdPhoto(ObjectMetadataResponse? objectMetadata)
    {
        if (objectMetadata is null)
            return;

        IdEmployeePhoto = objectMetadata.FileName;
    }

    public void SetSiteDetail(SiteDetailDto siteDetail)
    {
        SiteId = siteDetail.SiteId;

        ApprovalLine.Clear();
        ApprovalLine.Add(siteDetail.Fm1Id);
        ApprovalLine.Add(siteDetail.Fm2Id);
    }

    public async Task ResolveApprovalLineAsync(
        SiteDetailDto siteDetail,
        IReadOnlyList<SitePermitApprovalSchema> approvalSchemas,
        bool hasFmScope)
    {
        UserScope = hasFmScope
            ? "fm"
            : "non_fm";

        SitePermitApprovalSchema? schema = approvalSchemas
            .FirstOrDefault(x => x.PermitCategory == PermitCategory);

        ApprovalLine.Clear();

        if (schema is null)
            throw new InvalidOperationException("Empty permit approval schema.");

        if (schema.PermitCategory == "ms_persada")
        {
            if (UserScope == "non_fm")
                throw new InvalidOperationException("Invalid non-FM request.");

            Guid l1 = siteDetail.SpvId;
            Guid l2 = schema.ApprovalLine.First();

            if (l1 == Guid.Empty)
                throw new InvalidOperationException("SPV not found.");

            ApprovalLine.Add(l1);
            ApprovalLine.Add(l2);
            PermitCategory = schema.PermitCategory;
        }
        else
        {
            ApprovalLine = schema.ApprovalLine.ToList();
            PermitCategory = schema.PermitCategory;
        }
    }

    public (SitePermitApplicant Applicant, SitePermit PermitRequest) CreatePermitRequest()
    {
        SitePermitApplicant applicant = new SitePermitApplicant
        {
            Scope = UserScope,
            FullName = FullName,
            Email = Email,
            PhoneNumber = PhoneNumber,
            Nik = Nik,
            KtpPhoto = KtpPhoto,
            CompanyName = CompanyName,
            CompanyIdCardPhoto = IdEmployeePhoto,
            PurposeVisit = PurposeVisit
        };

        SitePermit permitRequest = new SitePermit
        {
            PermitCategory = PermitCategory,
            ApprovalLine = ApprovalLine.ToArray(),
            SiteId = SiteId,
            ValidFrom = ValidFrom.AddDays(1).ToUniversalTime(),
            ValidTo = ValidTo.AddDays(1).ToUniversalTime()
        };

        return (applicant, permitRequest);
    }
}