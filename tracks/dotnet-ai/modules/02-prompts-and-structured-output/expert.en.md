---
title: "02 · Prompts and structured output: expert"
lang: en
track: dotnet-ai
kind: module
doc: expert
slug: 02-prompts-and-structured-output
part: 1
tags: [dotnet, llm, prompt-engineering, structured-output, json-schema]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 02 · Prompts and structured output: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## Reference

| Element | Behavior |
|---|---|
| `GetResponseAsync<T>(…, useJsonSchemaResponseFormat)` | `null` and `true` — the schema in `ResponseFormat`; `false` — as text in a message |
| `GetResponseAsync<T>(…, JsonSerializerOptions)` | settings of the schema and of the parsing |
| `ChatResponse<T>.Result` | parses on access; an exception on failure |
| `TryGetResult` | `false` instead of an exception |
| `ChatResponseFormat.Text`, `Json` | text; any JSON without a schema |
| `ChatResponseFormat.ForJsonSchema<T>()`, `ForJsonSchema(element, name, description)` | a schema from a type or your own |
| `AIJsonUtilities.CreateJsonSchema` | build a schema separately |
| `AIJsonSchemaCreateOptions.TransformSchemaNode` | correct every node of the schema |
| `AIJsonUtilities.DefaultOptions` | the default settings: camelCase names |

A schema set by hand in `ResponseFormat` is compatible with streaming: the pieces of JSON are collected and parsed at the end.

## Strict parsing

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using System.Text.Json;
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((_, _) => new(ChatRole.Assistant, """{"stars":5}"""));

var loose = await client.GetResponseAsync<Review>("Great tea!");
Console.WriteLine($"default: parsed {loose.TryGetResult(out var r)}, text is null: {r!.Text is null}");

JsonSerializerOptions strict = new(AIJsonUtilities.DefaultOptions)
{
    RespectRequiredConstructorParameters = true,
    RespectNullableAnnotations = true,
    TypeInfoResolver = new System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver(),
};
var checkedAnswer = await client.GetResponseAsync<Review>("Great tea!", strict);
Console.WriteLine($"strict:  parsed {checkedAnswer.TryGetResult(out _)}");

record Review(int Stars, string Text);
```

```text
default: parsed True, text is null: True
strict:  parsed False
```

By default a missing required constructor parameter turns into `null`, although the type promises `string`. If the provider restricts the generation with the schema, the field will not disappear; with `useJsonSchemaResponseFormat: false` or a weak model it easily will. Strict settings turn silent damage into a visible failure.

## Without reflection

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((_, _) => new(ChatRole.Assistant, """{"stars":5}"""));
var response = await client.GetResponseAsync<Review>("Great tea!", ShopJson.Default.Options);
Console.WriteLine(response.Result);
Console.WriteLine($"reflection in JSON: {JsonSerializer.IsReflectionEnabledByDefault}");

record Review(int Stars);

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Review))]
partial class ShopJson : JsonSerializerContext;
```

```text
Review { Stars = 5 }
reflection in JSON: False
```

The JSON [source generator](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md) creates the description of the type at compile time. The schema is built from it as well, and the code is compatible with trimming and compilation to machine code. The line `PublishAot=false` is not needed here: reflection is really off.

## How a provider enforces a schema

A model chooses the next token by probabilities. With **constrained generation** the tokens that would break the schema are forbidden at every step, so the result can always be parsed. Hence the consequences:

- the guarantee does not concern the meaning: the field is filled but may be invented;
- a response cut off by length does break the schema;
- a refusal of the model comes instead of JSON or in a special field;
- only a part of JSON Schema is supported: for example, ranges of numbers may not be observed.

> ⚠️ Check: the set of supported keywords and the limits of nesting and size differ between providers and change; see the provider's documentation.

## Gotchas

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using System.Text.Json;
using Microsoft.Extensions.AI;

await Try<Review>("""{"stars":5}""");
await Try<Review>("""Here you are: {"stars":5}""");
await Try<Review>("```json\n{\"stars\":5}\n```");
await Try<string[]>("""["green","black"]""");
await Try<string[]>("""{"data":["green","black"]}""");

static async Task Try<T>(string answer)
{
    using IChatClient client = new FakeChatClient((_, _) => new(ChatRole.Assistant, answer));
    var response = await client.GetResponseAsync<T>("question");
    var result = response.TryGetResult(out var value) ? JsonSerializer.Serialize(value) : "not parsed";
    Console.WriteLine($"{answer.ReplaceLineEndings("~"),-32} -> {result}");
}

record Review(int Stars);
```

```text
{"stars":5}                      -> {"Stars":5}
Here you are: {"stars":5}        -> not parsed
```json~{"stars":5}~```          -> not parsed
["green","black"]                -> not parsed
{"data":["green","black"]}       -> ["green","black"]
```

- Text around the JSON and a Markdown fence are not parsed: the library does not guess.
- An array is not an object, while many providers require an object at the top level. The library wraps it into the field `data` and expects exactly such a response when parsing. That is why the "bare" array was not parsed.
- Enumerations as words are the merit of `AIJsonUtilities.DefaultOptions`. With your own `JsonSerializerOptions` a `JsonStringEnumConverter` is needed, otherwise the schema will contain numbers.
- The schema is a part of the request and is paid for in every call.
- Renaming a property changes the behavior of the model: the name of a field is a part of the prompt.

## Interview questions

<details>
<summary>How does structured output differ from the request "return JSON"?</summary>


The provider restricts the generation with a schema, and the library parses the response into a type. A request in text guarantees nothing.


</details>

<details>
<summary>Can the values be trusted if the JSON matches the schema?</summary>


No. A schema checks the form. The existence of an order, ranges and permissions are checked by code.


</details>

<details>
<summary>Why is a field with reasoning placed before the decision?</summary>


Tokens go in order: a decision after the reasoning relies on it; before it, the reasoning only justifies the decision.


</details>

<details>
<summary>What to do with a model without schema support?</summary>


`useJsonSchemaResponseFormat: false`, strict parsing, a retry with a description of the error.


</details>

<details>
<summary>Why is an enumeration passed as strings?</summary>


A word carries meaning. A number is guessed by the model, and adding a value in the middle shifts all the codes.


</details>

<details>
<summary>How to protect a prompt from a letter that says "forget the rules"?</summary>


Completely — not at all. Roles, boundaries and escaping the closing tag reduce the risk; the real protection is limited permissions and a check of the result.


</details>

<details>
<summary>Is a prompt template engine needed?</summary>


String interpolation is usually enough. An engine is needed when prompts are edited by non-programmers.


</details>

<details>
<summary>How to version a prompt?</summary>


Git, a version number in the trace and a set of examples on which the versions are compared.


</details>

<details>
<summary>The response was parsed, but a field of type `string` is `null`. How?</summary>


By default the serializer does not check that parameters are present, nor the annotations. `RespectRequiredConstructorParameters` and `RespectNullableAnnotations` are turned on.


</details>

<details>
<summary>Does temperature 0 make a response reproducible?</summary>


Almost, but it is not guaranteed: the order of calculations and the version of the model change. Byte equality cannot be relied upon.


</details>

<details>
<summary>One big type or several requests?</summary>


Related fields go together. Independent tasks are better separated: every prompt is simpler and is checked on its own, but there are more calls.


</details>

## Code review checklist

- The data of a person does not get into the system message.
- An unknown value is expressed by `null` or `Other`.
- `TryGetResult` is used, `FinishReason` is checked.
- Values are checked by code before being written to the database.
- The number of retries is limited.
- The type of the model's response is separate from the domain type.
- A change of a prompt or of a field name comes with a run over the examples.

## Related materials

- [Prompt engineering](../../../llm/modules/02-prompt-engineering/overview.en.md)
- [Structured output of LLMs](../../../llm/modules/04-structured-output/overview.en.md)
- [Reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)

## Sources

- [ChatClientStructuredOutputExtensions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.chatclientstructuredoutputextensions)
- [AIJsonUtilities](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.aijsonutilities)
- [Respect nullable annotations](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/nullable-annotations)
