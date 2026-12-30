// Example: the composition root: the only place that knows every layer
// Module: csharp/21-architecture (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~CompositionTests"
using Application;
using Infrastructure;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection().AddApplication().AddInfrastructure();
using var provider = services.BuildServiceProvider();
using var scope = provider.CreateScope();
var mediator = scope.ServiceProvider.GetRequiredService<Mediator>();

var id = await mediator.SendAsync(new PlaceOrderCommand("EUR", [("book", 2, 12.50m), ("pen", 3, 1.20m)]));
var summary = await mediator.SendAsync(new GetOrderSummaryQuery(id));
Console.WriteLine($"{summary!.Lines} lines, total {summary.Total.ToString(System.Globalization.CultureInfo.InvariantCulture)} {summary.Currency}");
// 2 lines, total 28.60 EUR
