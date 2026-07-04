using FinancialKnowledge.Domain.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancialKnowledge.Infrastructure.Persistence.Configurations;

internal sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("documents");

        builder.HasKey(document => document.Id);

        builder.Property(document => document.Id)
            .HasColumnName("id");

        builder.Property(document => document.FileName)
            .HasColumnName("file_name")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(document => document.ContentType)
            .HasColumnName("content_type")
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(document => document.SizeInBytes)
            .HasColumnName("size_in_bytes")
            .IsRequired();

        builder.Property(document => document.StoragePath)
            .HasColumnName("storage_path")
            .HasMaxLength(1024)
            .IsRequired();

        builder.Property(document => document.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(document => document.UploadedAtUtc)
            .HasColumnName("uploaded_at_utc")
            .IsRequired();

        builder.Property(document => document.ProcessingStartedAtUtc)
            .HasColumnName("processing_started_at_utc");

        builder.Property(document => document.IndexedAtUtc)
            .HasColumnName("indexed_at_utc");

        builder.Property(document => document.FailedAtUtc)
            .HasColumnName("failed_at_utc");

        builder.Property(document => document.FailureReason)
            .HasColumnName("failure_reason")
            .HasMaxLength(2048);

        builder.HasMany(document => document.Chunks)
            .WithOne()
            .HasForeignKey(chunk => chunk.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(document => document.Chunks)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(document => document.Status)
            .HasDatabaseName("ix_documents_status");

        builder.HasIndex(document => document.UploadedAtUtc)
            .HasDatabaseName("ix_documents_uploaded_at_utc");
    }
}
