// Example: immutable data makes "did it change?" a cheap question.
// Module: blazor/15-rendering-performance (advanced)
namespace Examples;

public sealed record Ex02_Product(int Id, string Name, decimal Price);
