namespace Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

public sealed class DeviceAuditFilterForm
{
    public string[] DeviceCategory = [
        "ALL",
        "OLT",
        "POLE",
        "ODC",
        "ODP",
        "ROUTER",
        "SERVER",
        "SWITCH",
        "OTHER"
    ];

    public string? FilterDeviceName { get; set; }
    public string? FilterDeviceCategory { get; set; } = "ALL";
}