using System.ComponentModel.DataAnnotations;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.WebApp.Contracts.ObjectStorage;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class SmartLockTokenCheckoutRequestForm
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

    [Required(ErrorMessage = "Foto selfie on site wajib diunggah.")]
    public string OnSiteSelfiePhoto { get; set; } = default!;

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
    }

    public void SetKtpPhoto(ObjectMetadataResponse? objectMetadata)
    {
        if (objectMetadata is null)
            return;

        KtpPhoto = objectMetadata.FileName;
    }

    public void SetOnSiteSelfiePhoto(ObjectMetadataResponse? objectMetadata)
    {
        if (objectMetadata is null)
            return;

        OnSiteSelfiePhoto = objectMetadata.FileName;
    }

    public SiteSmartLockTokenCheckout CreateSiteSmartLockTokenCheckout()
    {
        return new SiteSmartLockTokenCheckout
        {
            PermitId = PermitId,
            FullName = FullName,
            PhoneNumber = PhoneNumber,
            CompanyName = CompanyName,
            Email = Email,
            KtpPhoto = KtpPhoto,
            Nik = Nik,
            OnSiteSelfiePhoto = OnSiteSelfiePhoto,
            PurposeVisit = PurposeVisit,
            SiteId = SiteId,
        };
    }
}