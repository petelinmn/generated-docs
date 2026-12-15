// Shared model for the examples: notes that are audited, soft-deleted and owned by a tenant.
// Module: entity-framework-core/16-interceptors-and-auditing
using Microsoft.EntityFrameworkCore;

namespace Examples;

public interface IAuditable
{
    DateTime CreatedAt { get; set; }

    DateTime UpdatedAt { get; set; }
}

public interface ISoftDeletable
{
    bool IsDeleted { get; set; }

    DateTime? DeletedAt { get; set; }
}

public interface ITenantOwned
{
    string TenantId { get; set; }
}

// The context tells interceptors which tenant is current.
public interface ITenantContext
{
    string TenantId { get; }
}

public class Note : IAuditable, ISoftDeletable, ITenantOwned
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }

    public string TenantId { get; set; } = "t1";
}

public class AuditEntry
{
    public int Id { get; set; }

    public required string Entity { get; set; }

    public string? Key { get; set; }

    public required string Action { get; set; }

    public string Changes { get; set; } = "";
}

public class NotesContext(DbContextOptions<NotesContext> options) : DbContext(options), ITenantContext
{
    // A filter may read instance members of the context: EF turns them into query parameters.
    public string TenantId { get; set; } = "t1";

    public DbSet<Note> Notes => Set<Note>();

    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Note>(b =>
        {
            b.HasQueryFilter("Tenant", n => n.TenantId == TenantId);
            b.HasQueryFilter("SoftDelete", n => !n.IsDeleted);
        });
    }
}

// A clock the tests can move: interceptors take TimeProvider instead of DateTime.UtcNow.
public sealed class ManualClock(DateTimeOffset start) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = start;

    public override DateTimeOffset GetUtcNow() => Now;
}
