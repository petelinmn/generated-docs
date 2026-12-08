---
title: "OpenSearch.Client for .NET: expert"
lang: en
track: opensearch
kind: library
doc: expert
slug: opensearch-net
part: 2
tags: [opensearch, dotnet, csharp, opensearch-client, client-library]
versions: "OpenSearch 3.10.1; OpenSearch.Client 2.4.0; .NET 11"
status: draft
updated: 2026-12-08
---

# OpenSearch.Client for .NET: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Debugging, the low level and connection settings.

## What the client sends

```csharp
using System.Text;
using OpenSearch.Client;

var settings = new ConnectionSettings(new Uri("http://localhost:9200"))
    .DisableDirectStreaming();
var client = new OpenSearchClient(settings);

var response = await client.SearchAsync<object>(s => s.Index("books").Size(1)
    .Query(q => q.Term(t => t.Field("author").Value("Herbert"))));
Console.WriteLine(Encoding.UTF8.GetString(response.ApiCall.RequestBodyInBytes));
```

```text
{"query":{"term":{"author":{"value":"Herbert"}}},"size":1}
```

`DisableDirectStreaming` keeps request and response bodies and fills `DebugInformation`, at a memory cost: enable it for debugging.

## The low-level client

```csharp
using OpenSearch.Client;
using OpenSearch.Net;

var client = new OpenSearchClient(new ConnectionSettings(new Uri("http://localhost:9200")));
var raw = await client.LowLevel.SearchAsync<StringResponse>("books",
    PostData.Serializable(new { query = new { match = new { title = "emma" } }, _source = new[] { "title" } }),
    new SearchRequestParameters { QueryString = { { "filter_path", "hits.hits._source" } } });
Console.WriteLine(raw.Body);
```

```text
{"hits":{"hits":[{"_source":{"title":"Emma"}}]}}
```

## Connection settings

| Setting | Purpose |
|---|---|
| `StaticConnectionPool`, `SniffingConnectionPool` | several nodes; no sniffing behind a load balancer |
| `BasicAuthentication`, `ClientCertificate` | login |
| `ServerCertificateValidationCallback` | validating your own CA; never always return `true` |
| `RequestTimeout`, `MaximumRetries`, `MaxRetryTimeout` | timeouts and retries |
| `EnableHttpCompression` | body compression |
| `DefaultMappingFor<T>` | index name and id property for a type |
| `OpenSearch.Net.Auth.AwsSigV4` | a separate signing package for Amazon OpenSearch Service |

```csharp
builder.Services.AddSingleton<IOpenSearchClient>(_ =>
{
    var settings = new ConnectionSettings(new Uri(builder.Configuration["OpenSearch:Url"]!))
        .BasicAuthentication(builder.Configuration["OpenSearch:User"], builder.Configuration["OpenSearch:Password"])
        .RequestTimeout(TimeSpan.FromSeconds(30));
    return new OpenSearchClient(settings);
});
```

> ⚠️ Check: the DI registration, TLS, authentication and AWS signing were not run here.

## Gotchas

- Without `Size` a search returns 10 documents.
- `Term` on a `text` field usually finds nothing: use `keyword` or `Match`.
- Dynamic mapping makes a string a `text` field with a `keyword` sub-field; aggregate on the sub-field.
- NEST and `Elastic.Clients.Elasticsearch` are not guaranteed to work with OpenSearch.
- A new `OpenSearchClient` per request loses type-mapping caches and pools.
- The client may silently drop a clause with an empty string from the query: check the body.

## Interview questions

<details><summary>1. What lifetime should the client have?</summary>

Singleton.

→ [basics](basics.en.md#connecting)

</details>

<details><summary>2. Why an explicit mapping?</summary>

To choose `text` or `keyword`.

→ [basics](basics.en.md#the-index-mapping)

</details>

<details><summary>3. How does a property become a field name?</summary>

camelCase.

→ [basics](basics.en.md#search)

</details>

<details><summary>4. Does the client throw for a missing index?</summary>

Not by default.

→ [advanced](advanced.en.md#errors-without-exceptions)

</details>

<details><summary>5. Where are bulk errors?</summary>

`ItemsWithErrors`.

→ [advanced](advanced.en.md#bulk)

</details>

<details><summary>6. What does `BulkAll` do?</summary>

Batches, parallelism, retries.

→ [advanced](advanced.en.md#bulkall)

</details>

<details><summary>7. How to read past 10,000?</summary>

`search_after` with a PIT.

→ [advanced](advanced.en.md#paging)

</details>

<details><summary>8. What does `DisableDirectStreaming` give?</summary>

Request bodies on the response.

→ [expert](expert.en.md#what-the-client-sends)

</details>

<details><summary>9. When is `LowLevel` needed?</summary>

For arbitrary JSON.

→ [expert](expert.en.md#the-low-level-client)

</details>

<details><summary>10. Why does `Term` miss on `text`?</summary>

The field is tokenised.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · OpenSearch basics](../../modules/01-opensearch-basics/overview.en.md)
- [03 · Search queries](../../modules/03-search-queries/overview.en.md)
- [05 · Indexing at scale](../../modules/05-indexing-at-scale/overview.en.md)
- [opensearch-py](../../libraries/opensearch-py/overview.en.md)
- [C#: DI, configuration and logging](../../../csharp/modules/13-di-config-logging/overview.en.md)

## Sources

- [.NET clients](https://docs.opensearch.org/latest/clients/dot-net/)
- [opensearch-net repository](https://github.com/opensearch-project/opensearch-net)
- [OpenSearch.Client user guide](https://github.com/opensearch-project/opensearch-net/blob/main/USER_GUIDE.md)
