# .NET 9 Best Practices - Copilot Instructions

Follow these guidelines when generating C# / .NET code.

## Architecture

- Use Clean Architecture: Domain → Application → Infrastructure → Presentation
- Dependencies point inward only (Dependency Rule)
- Domain layer has NO external dependencies
- Use MediatR for CQRS (Commands/Queries separation)

## Coding Standards

### Naming Conventions
- Classes/Methods/Properties: PascalCase
- Private fields: _camelCase
- Parameters/locals: camelCase
- Interfaces: IPascalCase

### C# 13 Features (Prefer)
```csharp
// Primary constructors
public class OrderService(IOrderRepository repository, ILogger<OrderService> logger)

// Collection expressions
List<int> numbers = [1, 2, 3];

// Pattern matching
var discount = customer switch
{
    { Tier: CustomerTier.Platinum } => 0.20m,
    { Tier: CustomerTier.Gold } => 0.10m,
    _ => 0m
};

// Raw string literals
var sql = """
    SELECT * FROM Orders
    WHERE Status = @Status
    """;
```

### Async/Await
- Always use `Async` suffix for async methods
- Always accept `CancellationToken ct = default`
- Never use `.Result` or `.Wait()` - causes deadlocks
- Use `ValueTask` for hot paths that often complete synchronously

## Domain-Driven Design

### Strongly-Typed IDs
```csharp
public readonly record struct OrderId(Guid Value)
{
    public static OrderId New() => new(Guid.NewGuid());
}
```

### Value Objects
```csharp
public sealed record Money
{
    public decimal Amount { get; }
    public Currency Currency { get; }

    private Money(decimal amount, Currency currency) { ... }

    public static Result<Money> Create(decimal amount, Currency currency)
    {
        if (amount < 0)
            return Result.Failure<Money>(MoneyErrors.NegativeAmount);
        return Result.Success(new Money(amount, currency));
    }
}
```

### Aggregate Root
```csharp
public class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderItem> _items = [];

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    // All modifications go through aggregate
    public Result AddItem(ProductId productId, int quantity, Money price)
    {
        if (Status != OrderStatus.Pending)
            return OrderErrors.CannotModifyNonPendingOrder;
        // ...
    }
}
```

## Result Pattern

Use Result pattern for expected failures, exceptions for unexpected:

```csharp
public Result<Order> CreateOrder(CreateOrderRequest request)
{
    if (request.Items.Count == 0)
        return Result.Failure<Order>(OrderErrors.NoItems);

    var order = new Order(request.CustomerId);
    return Result.Success(order);
}
```

## API Design

### RESTful Conventions
- Use nouns for resources: `/api/v1/orders`
- Use HTTP verbs: GET, POST, PUT, PATCH, DELETE
- Return Problem Details (RFC 7807) for errors
- Always version APIs: `/api/v{version}/[controller]`

### Controller Pattern
```csharp
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class OrdersController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [ProducesResponseType<OrderDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrder(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetOrderQuery(id), ct);
        return result is not null ? Ok(result) : NotFound();
    }
}
```

## EF Core

### Configuration
```csharp
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id)
            .HasConversion(id => id.Value, value => new OrderId(value));

        builder.OwnsOne(o => o.TotalAmount, money =>
        {
            money.Property(m => m.Amount).HasColumnName("total_amount");
            money.Property(m => m.Currency).HasConversion<string>();
        });
    }
}
```

### Query Optimization
- Use `.Select()` projections instead of loading full entities
- Use `.AsNoTracking()` for read-only queries
- Use `.AsSplitQuery()` for complex includes
- Avoid N+1 queries

## Testing

### Arrange-Act-Assert Pattern
```csharp
[Fact]
public void Order_AddItem_IncreasesTotal()
{
    // Arrange
    var order = CreatePendingOrder();

    // Act
    order.AddItem(ProductId.New(), 2, Money.Create(10m, Currency.USD).Value);

    // Assert
    order.TotalAmount.Amount.Should().Be(20m);
}
```

### Use FluentAssertions
```csharp
result.Should().NotBeNull();
order.Items.Should().HaveCount(3);
order.Status.Should().Be(OrderStatus.Confirmed);
```

## Security

- Never concatenate SQL strings - use parameterized queries
- Validate all input at system boundaries
- Use `[Authorize]` on controllers/endpoints
- Hash passwords with ASP.NET Identity (PBKDF2)
- Never expose internal exception details

## Do NOT

- Use `async void` (except event handlers)
- Use `.Result` or `.Wait()` on tasks
- Put business logic in controllers
- Use string concatenation for SQL
- Expose domain entities directly in APIs
- Create public setters on entity properties
