using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orchestrator.Domain.Entities;

namespace Orchestrator.DAL.Configurations;

public class SourceConfiguration : IEntityTypeConfiguration<Source>
{
	public void Configure(EntityTypeBuilder<Source> builder)
	{
		builder.HasKey(s => s.Id);
		builder.Property(s => s.Id).IsRequired().ValueGeneratedOnAdd();

		builder.Property(s => s.Name)
			   .IsRequired()
			   .HasColumnType("nvarchar(200)");

		builder.Property(s => s.Path)
			   .IsRequired()
			   .HasColumnType("nvarchar(500)");

		builder.Property(s => s.Status)
			   .IsRequired()
			   .HasConversion<string>()  // enum хранится как string
			   .HasColumnType("nvarchar(50)");

		builder.Property(s => s.IsDMark)
			   .IsRequired()
			   .HasDefaultValue(false);

		builder.HasMany<IndexJob>(s => s.Jobs)
			   .WithOne(j => j.Source)
			   .HasForeignKey(j => j.SourceId)
			   .HasPrincipalKey(s => s.Id);
	}
}