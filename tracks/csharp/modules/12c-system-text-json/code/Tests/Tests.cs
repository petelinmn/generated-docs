using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Examples;
using Solutions;

namespace Tests;

public sealed class Node { public Node? Next { get; set; } }
public sealed class WithField { public int Field = 1; public int Property { get; set; } = 2; }
public sealed record Plain(int Id, string Name);

public class BasicsTests
{
    [Fact]
    public void Basics_round_trip_with_web_defaults()
    {
        var order = new Order(1, "Ann", OrderStatus.Paid);
        var json = Json.Write(order);

        Assert.Equal("""{"id":1,"customer":"Ann","status":"paid"}""", json);
        Assert.Equal(order, Json.Read(json));
    }

    [Fact]
    public void Basics_general_defaults_are_case_sensitive()
    {
        Assert.Equal("""{"Id":1,"Name":"a"}""", JsonSerializer.Serialize(new Plain(1, "a")));

        var read = JsonSerializer.Deserialize<Plain>("""{"id":5,"name":"a"}""")!;
        Assert.Equal(0, read.Id);
        Assert.Null(read.Name);       // a non-nullable string silently becomes null
    }

    [Fact]
    public void Basics_enums_are_numbers_by_default() =>
        Assert.Equal("1", JsonSerializer.Serialize(OrderStatus.Paid));

    [Fact]
    public void Basics_fields_are_ignored_by_default() =>
        Assert.Equal("""{"Property":2}""", JsonSerializer.Serialize(new WithField()));

    [Fact]
    public void Basics_web_defaults_read_numbers_from_strings() =>
        Assert.Equal(5, JsonSerializer.Deserialize<Plain>("""{"id":"5","name":"a"}""", JsonSerializerOptions.Web)!.Id);

    [Fact]
    public void Basics_non_ascii_is_escaped_by_default() =>
        Assert.Equal("\"\\u044F\"", JsonSerializer.Serialize("я"));

    [Fact]
    public void Basics_the_literal_null_deserializes_to_null() =>
        Assert.Null(JsonSerializer.Deserialize<Plain>("null"));

    [Fact]
    public void Basics_cycles_throw_unless_ignored()
    {
        var node = new Node();
        node.Next = node;

        Assert.Throws<JsonException>(() => JsonSerializer.Serialize(node));
        Assert.Equal("""{"Next":null}""",
            JsonSerializer.Serialize(node, new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.IgnoreCycles }));
    }

    [Fact]
    public void Basics_options_are_frozen_after_first_use()
    {
        var options = new JsonSerializerOptions();
        JsonSerializer.Serialize(1, options);

        Assert.Throws<InvalidOperationException>(() => options.WriteIndented = true);
    }
}

public class ContractTests
{
    [Fact]
    public void Contract_accepts_a_valid_body() =>
        Assert.Equal("a@b.c", Strict.Read("""{"name":"Ann","e_mail":"a@b.c"}""").Email);

    [Theory]
    [InlineData("""{"name":"Ann"}""")]
    [InlineData("""{"name":null,"e_mail":"a@b.c"}""")]
    [InlineData("""{"name":"Ann","e_mail":"a@b.c","admin":true}""")]
    [InlineData("""{"name":"Ann","e_mail":"a@b.c","age":"7"}""")]
    [InlineData("null")]
    public void Contract_rejects_bad_bodies(string json) =>
        Assert.Throws<JsonException>(() => Strict.Read(json));
}

public class ConverterTests
{
    [Fact]
    public void Converter_round_trips_money()
    {
        var json = JsonSerializer.Serialize(new Money(10.5m, "EUR"));

        Assert.Equal("\"10.5 EUR\"", json);
        Assert.Equal(new Money(10.5m, "EUR"), JsonSerializer.Deserialize<Money>(json));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Money>("\"ten\""));
    }
}

public class ShapeTests
{
    [Fact]
    public void Shape_discriminator_round_trips()
    {
        var json = JsonSerializer.Serialize<Shape>(new Circle(2));

        Assert.Equal("""{"kind":"circle","Radius":2}""", json);
        Assert.IsType<Circle>(JsonSerializer.Deserialize<Shape>(json));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Shape>("""{"kind":"hexagon"}"""));
    }

    [Fact]
    public void Shape_runtime_type_is_lost_without_configuration()
    {
        object boxed = new Plain(1, "a");
        Assert.Contains("Name", JsonSerializer.Serialize(boxed));   // object: runtime type is used
        Assert.Equal("{}", JsonSerializer.Serialize<IMarker>(new Impl(1)));
    }
}

public interface IMarker;
public sealed record Impl(int Value) : IMarker;

public class GeneratedTests
{
    [Fact]
    public void Generated_context_serializes() =>
        Assert.Equal("""{"x":1,"y":2}""", Generated.Write(new Point(1, 2)));
}

public class StreamingTests
{
    [Fact]
    public async Task Streaming_sums_an_array() =>
        Assert.Equal(6, await Streaming.SumAsync(new MemoryStream(Encoding.UTF8.GetBytes("[1,2,3]")), TestContext.Current.CancellationToken));

    [Fact]
    public void Streaming_document_finds_a_property()
    {
        Assert.Equal("x", Streaming.FindType("""{"type":"x"}"""));
        Assert.Null(Streaming.FindType("{}"));
    }

    [Fact]
    public void Streaming_element_is_unusable_after_dispose()
    {
        var document = JsonDocument.Parse("""{"a":1}""");
        var element = document.RootElement;
        var copy = element.Clone();
        document.Dispose();

        Assert.Throws<ObjectDisposedException>(() => element.GetProperty("a"));
        Assert.Equal(1, copy.GetProperty("a").GetInt32());
    }
}

public class SolutionTests
{
    [Fact]
    public void Redaction_reaches_nested_values() =>
        Assert.Equal("""{"user":{"Password":"***"},"list":[{"token":"***"}]}""",
            Redactor.Redact("""{"user":{"Password":"1"},"list":[{"token":2}]}""", "password", "token"));

    [Fact]
    public void Unknown_properties_survive_a_round_trip()
    {
        var envelope = JsonSerializer.Deserialize<Envelope>("""{"Type":"t","more":1}""")!;

        Assert.Equal("""{"Type":"t","more":1}""", JsonSerializer.Serialize(envelope));
    }

    [Fact]
    public void Unix_seconds_round_trip()
    {
        var options = new JsonSerializerOptions { Converters = { new UnixSecondsConverter() } };
        var moment = DateTimeOffset.FromUnixTimeSeconds(100);

        Assert.Equal("100", JsonSerializer.Serialize(moment, options));
        Assert.Equal(moment, JsonSerializer.Deserialize<DateTimeOffset>("100", options));
    }
}

// Facts quoted in the "gotchas" section of the expert level.
public class ReferenceFactsTests
{
    [Fact]
    public void Duplicate_properties_are_accepted_by_default()
    {
        const string json = """{"Id":1,"Id":2}""";
        Assert.Equal(2, JsonSerializer.Deserialize<Plain>(json)!.Id);
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Plain>(json, new JsonSerializerOptions { AllowDuplicateProperties = false }));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Plain>(json, JsonSerializerOptions.Strict));
    }

    [Fact]
    public void Comments_trailing_commas_NaN_and_deep_nesting_are_rejected()
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Plain>("""{"Id":1/*c*/}"""));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Plain>("""{"Id":1,}"""));
        Assert.Throws<ArgumentException>(() => JsonSerializer.Serialize(double.NaN));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<JsonElement>(new string('[', 70) + new string(']', 70)));
    }

    [Fact]
    public void How_common_types_are_written()
    {
        Assert.Equal("\"1.12:00:00\"", JsonSerializer.Serialize(TimeSpan.FromHours(36)));
        Assert.Equal("\"2026-03-01\"", JsonSerializer.Serialize(new DateOnly(2026, 3, 1)));
        Assert.Equal("\"AQID\"", JsonSerializer.Serialize(new byte[] { 1, 2, 3 }));
        Assert.Equal("{}", JsonSerializer.Serialize((1, 2)));
        Assert.Equal("1.50", JsonSerializer.Serialize(1.50m));
    }

    [Fact]
    public void Undefined_enum_numbers_and_null_elements_get_through()
    {
        Assert.Equal((OrderStatus)42, JsonSerializer.Deserialize<OrderStatus>("42"));
        var list = JsonSerializer.Deserialize<List<string>>("[null]", Strict.Options)!;
        Assert.Null(list[0]);
    }

    [Fact]
    public void Discriminator_must_come_first_unless_allowed()
    {
        const string json = """{"Radius":1,"kind":"circle"}""";
        Assert.Throws<NotSupportedException>(() => JsonSerializer.Deserialize<Shape>(json));
        Assert.IsType<Circle>(JsonSerializer.Deserialize<Shape>(json, new JsonSerializerOptions { AllowOutOfOrderMetadataProperties = true }));
    }
}

public class OtherTests
{
    [Fact]
    public void Callback_validates_after_reading()
    {
        Assert.Equal(2, JsonSerializer.Deserialize<Examples.Range>("""{"From":1,"To":2}""")!.To);
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Examples.Range>("""{"From":3,"To":2}"""));
    }

    [Fact]
    public void Modifier_removes_a_property() =>
        Assert.Equal("""{"Login":"ann"}""", JsonSerializer.Serialize(new Account("ann", "secret"), Contracts.HidePasswords));

    [Fact]
    public void Factory_serves_any_closed_type()
    {
        var options = new JsonSerializerOptions { Converters = { new IdConverterFactory() } };

        Assert.Equal("5", JsonSerializer.Serialize(new Id<string>(5), options));
        Assert.Equal(7, JsonSerializer.Deserialize<Id<int>>("7", options).Value);
    }

    [Fact]
    public void Member_attributes_apply()
    {
        var settings = JsonSerializer.Deserialize<Settings>("""{"Name":"a","Port":"80","Tags":["x"]}""")!;

        Assert.Equal(80, settings.Port);
        Assert.Equal(["default", "x"], settings.Tags);
        Assert.DoesNotContain("Retries", JsonSerializer.Serialize(settings));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Settings>("{}"));
    }

    [Fact]
    public void Chosen_constructor_is_used() =>
        Assert.Equal(21.5, JsonSerializer.Deserialize<Temperature>("""{"Celsius":21.5}""")!.Celsius);

    [Fact]
    public void Preserved_references_keep_identity()
    {
        var boss = new Employee { Name = "b" };
        boss.Manager = boss;

        var json = JsonSerializer.Serialize(boss, References.Preserve);
        var back = JsonSerializer.Deserialize<Employee>(json, References.Preserve)!;

        Assert.Contains("\"$ref\"", json);
        Assert.Same(back, back.Manager);
    }
}
