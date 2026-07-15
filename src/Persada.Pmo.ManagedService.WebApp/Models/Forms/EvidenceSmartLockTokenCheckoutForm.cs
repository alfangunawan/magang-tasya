using System.ComponentModel.DataAnnotations;
using Persada.Pmo.ManagedService.WebApp.Contracts.ObjectStorage;

namespace Persada.Pmo.ManagedService.WebApp.Models.Forms;

public sealed class EvidenceSmartLockTokenCheckoutForm
{
    public ObjectMetadataResponse? ObjectMetadata { get; set; }
    [Required(ErrorMessage = "Foto 1 wajib diunggah.")]
    public string Evidence1 { get; set; } = default!;
    
    [Required(ErrorMessage = "Foto 2 wajib diunggah.")]
    public string Evidence2 { get; set; } = default!;
    
    [Required(ErrorMessage = "Foto 3 wajib diunggah.")]
    public string Evidence3 { get; set; } = default!;
    
    [Required(ErrorMessage = "Foto 4 wajib diunggah.")]
    public string Evidence4 { get; set; } = default!;

    public string[] ListEvidence =>
    [
        Evidence1,
        Evidence2,
        Evidence3,
        Evidence4
    ];

    public string[] EvidenceLabels =>
    [
        "Foto pekerjaan (after)",
        "Foto smartlock dan pintu terkunci",
        "Foto selfie PIC dengan background RBS/Shelter",
        "Foto dari kejauhan dengan RBS kondisi tertutup dan smartlock terkunci"
    ];

    public string GetEvidenceLabel(int index)
    {
        if (index > ListEvidence.Length)
            return string.Empty;

        return EvidenceLabels[index];
    }

    public void SetObjectMetadata(int evidenceNumber, ObjectMetadataResponse? objectMetadata)
    {
        if (objectMetadata is null)
            return;

        switch (evidenceNumber)
        {
            case 1:
                Evidence1 = objectMetadata.FileName;
                break;
            case 2:
                Evidence2 = objectMetadata.FileName;
                break;
            case 3:
                Evidence3 = objectMetadata.FileName;
                break;
            case 4:
                Evidence4 = objectMetadata.FileName;
                break;
        }
    }
}