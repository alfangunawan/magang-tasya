using System.ComponentModel.DataAnnotations;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.WebApp.Contracts.ObjectStorage;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class KeyCheckoutRequestForm : IValidatableObject
{
    public Guid? PermitId { get; set; } = default!;
    public string PermitNumber { get; set; } = default!;

    [Required(ErrorMessage = "Site wajib dipilih.")]
    public string SiteId { get; set; } = default!;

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

    public List<Guid> SiteCoordinators { get; set; } = [];

    // estimation
    [Required(ErrorMessage = "Tanggal checkout wajib diisi.")]
    public DateTime EstCheckoutDate { get; set; }

    [Required(ErrorMessage = "Tanggal pengembalian wajib diisi.")]
    public DateTime EstReturnDate { get; set; }

    public DateTime KeyCheckoutExpiry
    {
        get => EstCheckoutDate;
        set
        {
            EstCheckoutDate = value;

            DateTime maxDateInMonth = new DateTime(
                value.Year,
                value.Month,
                DateTime.DaysInMonth(value.Year, value.Month));

            EstReturnDate = value.AddDays(2);

            if (EstReturnDate > maxDateInMonth)
            {
                EstReturnDate = maxDateInMonth;
            }
        }
    }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (EstCheckoutDate == default)
        {
            yield return new ValidationResult(
                "Tanggal checkout wajib diisi.",
                [nameof(EstCheckoutDate)]);

            yield break;
        }

        if (EstReturnDate == default)
        {
            yield return new ValidationResult(
                "Tanggal pengembalian wajib diisi.",
                [nameof(EstReturnDate)]);

            yield break;
        }

        if (EstCheckoutDate.Date < DateTime.Today)
        {
            yield return new ValidationResult(
                "Tanggal checkout tidak boleh kurang dari hari ini.",
                [nameof(EstCheckoutDate)]);
        }

        if (EstReturnDate.Date < EstCheckoutDate.Date)
        {
            yield return new ValidationResult(
                "Tanggal pengembalian tidak boleh sebelum tanggal checkout.",
                [nameof(EstReturnDate)]);
        }

        if ((EstReturnDate.Date - EstCheckoutDate.Date).TotalDays > 3)
        {
            yield return new ValidationResult(
                "Maksimal durasi checkout adalah 3 hari.",
                [nameof(EstReturnDate)]);
        }
    }

    public bool IsSelectedSite
        => SiteId.IsNotEmptyString();

    public void SetObjectMetadata(ObjectMetadataResponse? objectMetadata)
    {
        if (objectMetadata is null)
            return;

        ObjectMetadata = objectMetadata;
        KtpPhoto = ObjectMetadata.FileName;
    }

    public void SetSiteDetail(SiteDetailDto siteDetail)
    {
        SiteId = siteDetail.SiteId;

        SiteCoordinators.Clear();
        SiteCoordinators.Add(siteDetail.Fm1Id);

        if(siteDetail.Fm2Id != Guid.Empty)
            SiteCoordinators.Add(siteDetail.Fm2Id);
    }

    public SiteKeyCheckout CreateSiteKeyCheckout()
    {
        return new SiteKeyCheckout
        {
            PermitId = PermitId,
            FullName = FullName,
            PhoneNumber = PhoneNumber,
            CompanyName = CompanyName,
            Email = Email,
            KtpPhoto = KtpPhoto,
            Nik = Nik,
            PurposeVisit = PurposeVisit,
            SiteId = SiteId,
            EstCheckoutDate = EstCheckoutDate.AddDays(1).ToUniversalTime(),
            EstReturnDate = EstReturnDate.AddDays(1).ToUniversalTime(),
            SiteCoordinators = SiteCoordinators.ToArray()
        };
    }
}