namespace FreightForwarding.Domain.Entities;

public class CompanyProfile
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Tagline { get; set; } = string.Empty;
    public string AboutText { get; set; } = string.Empty;
    public string MissionText { get; set; } = string.Empty;
    public string VisionText { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string WorkingHours { get; set; } = string.Empty;
    public string FacebookUrl { get; set; } = string.Empty;
    public string LinkedInUrl { get; set; } = string.Empty;
    public DateTime UpdatedAtUtc { get; set; }
}
