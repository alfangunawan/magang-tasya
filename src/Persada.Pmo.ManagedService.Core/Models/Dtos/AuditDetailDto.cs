using System.Text.Json.Serialization;

namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class AuditDetailDto
{
    [JsonPropertyName("additional_info")]
    public AdditionalInfoDto AdditionalInfo { get; set; } = new();

    [JsonPropertyName("additional_notes")]
    public string? AdditionalNotes { get; set; }

    [JsonPropertyName("brand_merk")]
    public string? BrandMerk { get; set; }

    [JsonPropertyName("device_photo")]
    public string[] DevicePhotos { get; set; } = [];

    [JsonPropertyName("model")]
    public string? Model { get; set; }

    [JsonPropertyName("operational_status")]
    public string? OperationalStatus { get; set; }

    [JsonPropertyName("physical_condition")]
    public string? PhysicalCondition { get; set; }

    [JsonPropertyName("serial_number")]
    public string? SerialNumber { get; set; }
}

public sealed class AdditionalInfoDto
{
    [JsonPropertyName("is_pole_exist")]
    public bool IsPoleExist { get; set; } = true;

    [JsonPropertyName("photo_label")]
    public string? PhotoLabel { get; set; }

    [JsonPropertyName("photo_around_odp")]
    public string[] PhotoAroundOdp { get; set; } = [];

    [JsonPropertyName("photo_per_port_opm")]
    public PhotoPerPortOpmDto[] PhotoPerPortOpm { get; set; } = [];

    [JsonIgnore]
    public bool HasPhotoPerPortOpm => PhotoPerPortOpm.Length > 0;

    [JsonPropertyName("photo_rfid_tag")]
    public string? PhotoRfidTag { get; set; }

    [JsonPropertyName("pole_height")]
    public string? PoleHeight { get; set; }

    [JsonPropertyName("pole_owner")]
    public string? PoleOwner { get; set; }

    [JsonPropertyName("pole_owner_contact")]
    public string? PoleOwnerContact { get; set; }

    [JsonPropertyName("pole_shape_description")]
    public string? PoleShapeDescription { get; set; }

    [JsonPropertyName("pon_port")]
    public string? PonPort { get; set; }

    [JsonPropertyName("rfid_number")]
    public string? RfidNumber { get; set; }

    [JsonPropertyName("splitter_ratio")]
    public string? SplitterRatio { get; set; }

    [JsonPropertyName("used_port")]
    public string? PortUsed { get; set; }

    [JsonPropertyName("splitter_ratio_secondary")]
    public string? SplitterRatioSecondary { get; set; }

    [JsonPropertyName("port_used_secondary")]
    public string? PortUsedSecondary { get; set; }

    [JsonPropertyName("total_port")]
    public string? PortTotal { get; set; }

    [JsonPropertyName("ram_capacity")]
    public string? RamCapacity { get; set; }

    [JsonPropertyName("storage_capacity")]
    public string? StorageCapacity { get; set; }

    [JsonPropertyName("cpu_core")]
    public string? CpuCore { get; set; }
}

public sealed class PhotoPerPortOpmDto
{
    [JsonPropertyName("filename")]
    public string Filename { get; set; } = default!;

    [JsonPropertyName("port")]
    public string? Port { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("notes")]
    public string? Notes { get; set; }
}