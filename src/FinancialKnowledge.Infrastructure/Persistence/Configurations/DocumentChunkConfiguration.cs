using FinancialKnowledge.Domain.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancialKnowledge.Infrastructure.Persistence.Configurations;

internal sealed class DocumentChunkConfiguration : IEntityTypeConfiguration<DocumentChunk>
{
    public void Configure(EntityTypeBuilder<DocumentChunk> builder)
    {
        builder.ToTable("document_chunks");

        builder.HasKey(chunk => chunk.Id);

        builder.Property(chunk => chunk.Id)
            .HasColumnName("id");

        builder.Property(chunk => chunk.DocumentId)
            .HasColumnName("document_id")
            .IsRequired();

        builder.Property(chunk => chunk.ChunkIndex)
            .HasColumnName("chunk_index")
            .IsRequired();

        builder.Property(chunk => chunk.Content)
            .HasColumnName("content")
            .IsRequired();

        builder.Property(chunk => chunk.TokenCount)
            .HasColumnName("token_count")
            .IsRequired();

        builder.Property(chunk => chunk.Embedding)
            .HasColumnName("embedding")
            .HasColumnType("real[]")
            .IsRequired();

        builder.Property(chunk => chunk.SourcePage)
            .HasColumnName("source_page")
            .HasMaxLength(64);

        builder.Property(chunk => chunk.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.HasIndex(chunk => new { chunk.DocumentId, chunk.ChunkIndex })
            .IsUnique()
            .HasDatabaseName("ux_document_chunks_document_id_chunk_index");
    }
}
