namespace FreightForwarding.Domain.Entities;

public class HeroSection
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string BackgroundImageUrl { get; set; } = string.Empty;
    public string PrimaryButtonText { get; set; } = string.Empty;
    public string PrimaryButtonLink { get; set; } = string.Empty;
    public string SecondaryButtonText { get; set; } = string.Empty;
    public string SecondaryButtonLink { get; set; } = string.Empty;
    public DateTime UpdatedAtUtc { get; set; }
}
