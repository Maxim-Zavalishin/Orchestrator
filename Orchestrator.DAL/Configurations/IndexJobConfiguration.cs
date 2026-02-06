using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orchestrator.Domain.Entities;

namespace Orchestrator.DAL.Configurations;
public class IndexJobConfiguration : IEntityTypeConfiguration<IndexJob>
{
	public void Configure(EntityTypeBuilder<IndexJob> builder)
	{
		builder.HasKey(j => j.Id);
		builder.Property(j => j.Id).IsRequired().ValueGeneratedOnAdd();

		builder.Property(j => j.Status)
			   .IsRequired()
			   .HasConversion<string>() // enum хранится как string
			   .HasColumnType("nvarchar(50)");

		builder.Property(j => j.ExternalTaskId)
			   .HasColumnType("nvarchar(100)");

		builder.Property(j => j.ErrorMessage)
			   .HasColumnType("nvarchar(500)");

		builder.Property(j => j.StartedAtUtc);
		builder.Property(j => j.FinishedAtUtc);

		builder.HasOne(j => j.Source)
			   .WithMany(s => s.Jobs)
			   .HasForeignKey(j => j.SourceId)
			   .HasPrincipalKey(s => s.Id);
	}
}