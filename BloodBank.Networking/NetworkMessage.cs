using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BloodBank.Networking;

public sealed class NetworkMessage
{
    public string Type { get; set; } = string.Empty;
    public string? RequestId { get; set; }
    public string? BloodType { get; set; }
    public string? PatientName { get; set; }
    public string? Hospital { get; set; }
    public int? UnitsRequired { get; set; }
    public string? Priority { get; set; }
    public bool? Success { get; set; }
    public string? Message { get; set; }
    public int? AvailableUnits { get; set; }
    public int? GeneratedRequestId { get; set; }
    public string? Status { get; set; }
    public long? TotalRequests { get; set; }
    public long? ApprovedRequests { get; set; }
    public List<RecentBloodRequest>? RecentRequests { get; set; }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static NetworkMessage Parse(string json)
    {
        NetworkMessage? message = JsonSerializer.Deserialize<NetworkMessage>(json, JsonOptions);
        return message ?? throw new JsonException("The message body was empty.");
    }

    public string Serialize() => JsonSerializer.Serialize(this, JsonOptions);
}

public sealed class RecentBloodRequest
{
    public int RequestId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string BloodType { get; set; } = string.Empty;
    public int UnitsRequired { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
}
