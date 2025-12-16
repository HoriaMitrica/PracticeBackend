using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence.Configurations;

public class TaskCommentConfiguration : IEntityTypeConfiguration<TaskComment>
{
    public void Configure(EntityTypeBuilder<TaskComment> builder)
    {
        builder.ToTable("TaskComments");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Content)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(c => c.IsEdited)
            .IsRequired();

        // Concurrency token
        builder.Property(c => c.RowVersion)
            .IsRowVersion();

        // Indexes
        builder.HasIndex(c => c.TaskId);
        builder.HasIndex(c => c.UserId);
    }
}
