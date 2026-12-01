// Example: polymorphic serialization with an explicit list of allowed subtypes.
// Module: csharp/12c-system-text-json (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Shape"
using System.Text.Json.Serialization;

namespace Examples;

#region shapes
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(Circle), "circle")]
[JsonDerivedType(typeof(Square), "square")]
public abstract record Shape;

public sealed record Circle(double Radius) : Shape;

public sealed record Square(double Side) : Shape;
#endregion
