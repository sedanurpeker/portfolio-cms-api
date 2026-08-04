using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portfolio.Domain.Entities;

namespace Portfolio.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps Project to its table shape. Lengths are pulled from Project's own constants
/// (TitleMaxLength, TaglineMaxLength, SlugMaxLength) rather than repeated as separate
/// magic numbers here — the Domain layer is the single source of truth for these
/// limits; this class only describes storage, it doesn't decide the limits itself.
/// </summary>
public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Slug)
            .IsRequired()
            .HasMaxLength(Project.SlugMaxLength);

        builder.HasIndex(p => p.Slug)
            .IsUnique();

        builder.Property(p => p.Title)
            .IsRequired()
            .HasMaxLength(Project.TitleMaxLength);

        builder.Property(p => p.Tagline)
            .HasMaxLength(Project.TaglineMaxLength);

        // Description is intentionally NOT length-limited at the column level
        // (NVARCHAR(MAX), per the Sprint 1 TDD) — DescriptionMaxLength is a domain-level
        // ceiling against pathological input, not a storage constraint. See Project.cs.
        builder.Property(p => p.Description)
            .HasColumnType("nvarchar(max)");

        builder.Property(p => p.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()")
            .ValueGeneratedOnAdd();
    }
}
