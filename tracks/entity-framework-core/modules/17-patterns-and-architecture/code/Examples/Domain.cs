// Shared model: a Cart aggregate with a private collection, invariants and domain events.
// Module: entity-framework-core/17-patterns-and-architecture
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Examples;

public enum CartStatus
{
    Open = 0,
    CheckedOut = 1,
}

public sealed record CartCheckedOut(string Customer, decimal Total);

public interface IEventSource
{
    IReadOnlyList<object> Events { get; }

    void ClearEvents();
}

// The aggregate root: all changes go through its methods, so the invariants hold.
public class Cart : IEventSource
{
    readonly List<CartLine> _lines = [];
    readonly List<object> _events = [];

    Cart()
    {
    }

    public Cart(string customer)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customer);
        Customer = customer;
    }

    public int Id { get; private set; }

    public string Customer { get; private set; } = "";

    public CartStatus Status { get; private set; }

    // AsReadOnly: a plain `_lines` could be cast back to List<CartLine> and modified from outside.
    public IReadOnlyList<CartLine> Lines => _lines.AsReadOnly();

    public IReadOnlyList<object> Events => _events;

    public decimal Total => _lines.Sum(l => l.Quantity * l.UnitPrice);

    public void AddItem(string sku, int quantity, decimal unitPrice)
    {
        if (Status != CartStatus.Open)
        {
            throw new InvalidOperationException("The cart is already checked out.");
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        CartLine? existing = _lines.SingleOrDefault(l => l.Sku == sku);
        if (existing is null)
        {
            _lines.Add(new CartLine(sku, quantity, unitPrice));
        }
        else
        {
            existing.Increase(quantity);
        }
    }

    public void CheckOut()
    {
        if (_lines.Count == 0)
        {
            throw new InvalidOperationException("An empty cart cannot be checked out.");
        }

        Status = CartStatus.CheckedOut;
        _events.Add(new CartCheckedOut(Customer, Total));
    }

    public void ClearEvents() => _events.Clear();
}

public class CartLine
{
    CartLine()
    {
    }

    internal CartLine(string sku, int quantity, decimal unitPrice)
    {
        Sku = sku;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public int Id { get; private set; }

    public int CartId { get; private set; }

    public string Sku { get; private set; } = "";

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    internal void Increase(int by) => Quantity += by;
}

public class CartContext(DbContextOptions<CartContext> options) : DbContext(options)
{
    // Only the root has a DbSet: lines are reached through the aggregate.
    public DbSet<Cart> Carts => Set<Cart>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cart>(b =>
        {
            b.Ignore(c => c.Events);
            b.Ignore(c => c.Total);
            b.HasMany(c => c.Lines).WithOne().HasForeignKey(l => l.CartId);
            b.Navigation(c => c.Lines).HasField("_lines").UsePropertyAccessMode(PropertyAccessMode.Field);
        });
        modelBuilder.Entity<CartLine>().ToTable("CartLines");
    }
}

// A repository per aggregate root: it speaks the language of the domain, not of IQueryable.
public interface ICartRepository
{
    Cart? Find(int id);

    IReadOnlyList<Cart> OpenCartsOf(string customer);

    void Add(Cart cart);
}

public sealed class CartRepository(CartContext context) : ICartRepository
{
    public Cart? Find(int id) => context.Carts.Include(c => c.Lines).SingleOrDefault(c => c.Id == id);

    public IReadOnlyList<Cart> OpenCartsOf(string customer)
        => context.Carts.Include(c => c.Lines).Where(c => c.Customer == customer && c.Status == CartStatus.Open).ToList();

    public void Add(Cart cart) => context.Carts.Add(cart);
}

// Collects the events of saved aggregates and hands them over only after a successful commit.
public sealed class DomainEventInterceptor(List<object> sink) : SaveChangesInterceptor
{
    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        Dispatch(eventData.Context);
        return result;
    }

    public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        Dispatch(eventData.Context);
        return ValueTask.FromResult(result);
    }

    void Dispatch(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (var entry in context.ChangeTracker.Entries<IEventSource>().ToList())
        {
            sink.AddRange(entry.Entity.Events);
            entry.Entity.ClearEvents();
        }
    }
}

// A specification: a named, reusable query condition that can be tested by itself.
public sealed class Spec<T>(Expression<Func<T, bool>> criteria, params Expression<Func<T, object>>[] includes) where T : class
{
    public Expression<Func<T, bool>> Criteria => criteria;

    public IQueryable<T> Apply(IQueryable<T> source)
    {
        IQueryable<T> query = source.Where(criteria);
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return query;
    }

    // Rebind the second parameter to the first so the two bodies can be joined into one lambda.
    public Spec<T> And(Spec<T> other)
    {
        ParameterExpression parameter = criteria.Parameters[0];
        Expression right = new ParameterRebinder(other.Criteria.Parameters[0], parameter).Visit(other.Criteria.Body);
        return new Spec<T>(Expression.Lambda<Func<T, bool>>(Expression.AndAlso(criteria.Body, right), parameter));
    }

    sealed class ParameterRebinder(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == from ? to : base.VisitParameter(node);
    }
}

// Counts committed transactions: one SaveChanges is one commit, however many aggregates it carries.
public sealed class CommitCounter : DbTransactionInterceptor
{
    public int Commits { get; private set; }

    public override void TransactionCommitted(System.Data.Common.DbTransaction transaction, TransactionEndEventData eventData)
        => Commits++;
}
