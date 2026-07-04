using FinancialKnowledge.Domain.Conversations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancialKnowledge.Infrastructure.Persistence.Configurations;

internal sealed class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("messages");

        builder.HasKey(message => message.Id);

        builder.Property(message => message.Id)
            .HasColumnName("id");

        builder.Property(message => message.ConversationId)
            .HasColumnName("conversation_id")
            .IsRequired();

        builder.Property(message => message.Role)
            .HasColumnName("role")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(message => message.Content)
            .HasColumnName("content")
            .IsRequired();

        builder.Property(message => message.PromptTokens)
            .HasColumnName("prompt_tokens");

        builder.Property(message => message.CompletionTokens)
            .HasColumnName("completion_tokens");

        builder.Ignore(message => message.TotalTokens);

        builder.Property(message => message.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.OwnsMany(message => message.ReferencedDocuments, references =>
        {
            references.ToTable("message_referenced_documents");

            references.WithOwner()
                .HasForeignKey("message_id");

            references.Property<Guid>("id")
                .HasColumnName("id");

            references.HasKey("id");

            references.Property(reference => reference.DocumentId)
                .HasColumnName("document_id")
                .IsRequired();

            references.Property(reference => reference.ChunkId)
                .HasColumnName("chunk_id");

            references.Property(reference => reference.FileName)
                .HasColumnName("file_name")
                .HasMaxLength(255)
                .IsRequired();

            references.Property(reference => reference.SourcePage)
                .HasColumnName("source_page")
                .HasMaxLength(64);

            references.Property(reference => reference.RelevanceScore)
                .HasColumnName("relevance_score");
        });

        builder.Navigation(message => message.ReferencedDocuments)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(message => new { message.ConversationId, message.CreatedAtUtc })
            .HasDatabaseName("ix_messages_conversation_id_created_at_utc");
    }
}
