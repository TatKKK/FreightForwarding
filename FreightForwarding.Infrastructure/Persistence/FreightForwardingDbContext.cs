using FreightForwarding.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace FreightForwarding.Infrastructure.Persistence;

public class FreightForwardingDbContext(DbContextOptions<FreightForwardingDbContext> options) : DbContext(options)
{
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<TenantSubscription> TenantSubscriptions => Set<TenantSubscription>();
    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();
    public DbSet<CompanyProfile> CompanyProfiles => Set<CompanyProfile>();
    public DbSet<HeroSection> HeroSections => Set<HeroSection>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<TrainingCourse> TrainingCourses => Set<TrainingCourse>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Service>()
            .HasIndex(x => new { x.TenantId, x.Slug })
            .IsUnique();

        modelBuilder.Entity<ApiKey>()
            .HasIndex(x => x.KeyHash)
            .IsUnique();

        modelBuilder.Entity<Tenant>().HasData(new Tenant
        {
            Id = 1,
            Name = "GeoBridge Logistics",
            Slug = "geobridge-logistics",
            IsActive = true,
            CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        modelBuilder.Entity<SubscriptionPlan>().HasData(new SubscriptionPlan
        {
            Id = 1,
            Name = "Business",
            MonthlyPrice = 149m,
            RequestLimitPerMonth = 50000,
            IsActive = true
        });

        modelBuilder.Entity<TenantSubscription>().HasData(new TenantSubscription
        {
            Id = 1,
            TenantId = 1,
            SubscriptionPlanId = 1,
            Status = "active",
            StartDateUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        modelBuilder.Entity<ApiKey>().HasData(new ApiKey
        {
            Id = 1,
            TenantId = 1,
            Name = "Default website integration key",
            KeyHash = ComputeSha256("ff_demo_live_geobridge_2026"),
            IsActive = true,
            ExpiresAtUtc = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            LastUsedAtUtc = null
        });

        modelBuilder.Entity<CompanyProfile>().HasData(new CompanyProfile
        {
            Id = 1,
            TenantId = 1,
            CompanyName = "GeoBridge Logistics",
            Tagline = "Freight coordination and customs expertise across Georgia and beyond",
            AboutText = "GeoBridge Logistics is a Georgia-based freight forwarder that coordinates domestic and international shipments through trusted carrier partners. We help businesses move cargo efficiently with clear communication and practical logistics planning.",
            MissionText = "To simplify supply chains by combining reliable transportation coordination, customs brokerage, and responsive client support.",
            VisionText = "To be the most trusted logistics coordination partner for importers and exporters in the Caucasus region.",
            Phone = "+995 32 222 45 67",
            Email = "info@geobridgelogistics.ge",
            Address = "15 David Agmashenebeli Ave, Tbilisi, Georgia",
            WorkingHours = "Mon-Fri 09:00-18:00",
            FacebookUrl = "https://facebook.com/geobridgelogistics",
            LinkedInUrl = "https://linkedin.com/company/geobridge-logistics",
            UpdatedAtUtc = new DateTime(2026, 4, 1, 9, 0, 0, DateTimeKind.Utc)
        });

        modelBuilder.Entity<HeroSection>().HasData(new HeroSection
        {
            Id = 1,
            TenantId = 1,
            Title = "Smart Freight Forwarding for Growing Trade",
            Subtitle = "We coordinate transportation and customs processes through a trusted partner network across Georgia, Europe, and Central Asia.",
            BackgroundImageUrl = "/assets/images/hero-logistics.jpg",
            PrimaryButtonText = "Request Quote",
            PrimaryButtonLink = "/contact",
            SecondaryButtonText = "Explore Services",
            SecondaryButtonLink = "/services",
            UpdatedAtUtc = new DateTime(2026, 4, 1, 9, 0, 0, DateTimeKind.Utc)
        });

        modelBuilder.Entity<Service>().HasData(
            new Service
            {
                Id = 1,
                TenantId = 1,
                Title = "Freight Forwarding",
                Slug = "freight-forwarding",
                ShortDescription = "End-to-end shipment planning and coordination for import and export cargo.",
                FullDescription = "We plan and coordinate multimodal freight movements through vetted carrier partners, ensuring your cargo reaches destination safely, on time, and with full shipment visibility.",
                IconName = "local_shipping",
                SortOrder = 1,
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc),
                UpdatedAtUtc = new DateTime(2026, 4, 1, 9, 0, 0, DateTimeKind.Utc)
            },
            new Service
            {
                Id = 2,
                TenantId = 1,
                Title = "Transportation Coordination",
                Slug = "transportation-coordination",
                ShortDescription = "Road, sea, and air transportation arranged through reliable partner carriers.",
                FullDescription = "We do not operate our own fleet; instead, we secure the right transport partners for each route, cargo type, and timeline, while managing execution from pickup to delivery.",
                IconName = "route",
                SortOrder = 2,
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc),
                UpdatedAtUtc = new DateTime(2026, 4, 1, 9, 0, 0, DateTimeKind.Utc)
            },
            new Service
            {
                Id = 3,
                TenantId = 1,
                Title = "Customs Brokerage",
                Slug = "customs-brokerage",
                ShortDescription = "Licensed customs clearance support for imports and exports in Georgia.",
                FullDescription = "Our brokerage team prepares declarations, reviews documentation, and represents clients in customs procedures to reduce delays and compliance risks.",
                IconName = "gavel",
                SortOrder = 3,
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc),
                UpdatedAtUtc = new DateTime(2026, 4, 1, 9, 0, 0, DateTimeKind.Utc)
            },
            new Service
            {
                Id = 4,
                TenantId = 1,
                Title = "Customs Consultation",
                Slug = "customs-consultation",
                ShortDescription = "Regulatory guidance for tariffs, HS codes, and customs strategy.",
                FullDescription = "We provide practical consulting on customs regulations, classification, valuation, and process design to help companies trade with confidence.",
                IconName = "support_agent",
                SortOrder = 4,
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc),
                UpdatedAtUtc = new DateTime(2026, 4, 1, 9, 0, 0, DateTimeKind.Utc)
            },
            new Service
            {
                Id = 5,
                TenantId = 1,
                Title = "Training Courses",
                Slug = "training-courses",
                ShortDescription = "Professional customs and logistics training for teams and individuals.",
                FullDescription = "Our training programs cover customs documentation, logistics coordination workflows, and compliance best practices for operational teams.",
                IconName = "school",
                SortOrder = 5,
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc),
                UpdatedAtUtc = new DateTime(2026, 4, 1, 9, 0, 0, DateTimeKind.Utc)
            });

        modelBuilder.Entity<TrainingCourse>().HasData(
            new TrainingCourse
            {
                Id = 1,
                TenantId = 1,
                Title = "Customs Documentation Fundamentals",
                ShortDescription = "Core documents, declarations, and filing workflow for import/export teams.",
                FullDescription = "A practical course focused on invoices, packing lists, transport documents, declarations, and common customs documentation pitfalls in Georgia and regional trade.",
                Duration = "2 days",
                Format = "offline",
                Price = 450m,
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 10, 9, 0, 0, DateTimeKind.Utc),
                UpdatedAtUtc = new DateTime(2026, 4, 1, 9, 0, 0, DateTimeKind.Utc)
            },
            new TrainingCourse
            {
                Id = 2,
                TenantId = 1,
                Title = "HS Code Classification Workshop",
                ShortDescription = "Hands-on training for accurate tariff classification and duty planning.",
                FullDescription = "Participants learn a repeatable approach to classify goods using HS rules, reduce classification errors, and improve customs compliance decisions.",
                Duration = "1 day",
                Format = "online",
                Price = 290m,
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 10, 9, 0, 0, DateTimeKind.Utc),
                UpdatedAtUtc = new DateTime(2026, 4, 1, 9, 0, 0, DateTimeKind.Utc)
            },
            new TrainingCourse
            {
                Id = 3,
                TenantId = 1,
                Title = "Logistics Coordination for SMEs",
                ShortDescription = "How to plan shipments with carrier partners and manage transit risks.",
                FullDescription = "Designed for operations teams, this course covers routing decisions, carrier partner selection, cost control, and communication checkpoints throughout shipment execution.",
                Duration = "3 evenings",
                Format = "online",
                Price = 330m,
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 10, 9, 0, 0, DateTimeKind.Utc),
                UpdatedAtUtc = new DateTime(2026, 4, 1, 9, 0, 0, DateTimeKind.Utc)
            });
    }

    private static string ComputeSha256(string raw)
    {
        var bytes = Encoding.UTF8.GetBytes(raw);
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash);
    }
}
