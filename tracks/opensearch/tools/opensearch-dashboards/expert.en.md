---
title: "OpenSearch Dashboards: expert"
lang: en
track: opensearch
kind: library
doc: expert
slug: opensearch-dashboards
part: 2
tags: [opensearch, opensearch-dashboards, visualization, dev-tools, saved-objects]
versions: "OpenSearch Dashboards 3.10.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# OpenSearch Dashboards: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Settings, access and diagnostics.

## Configuration

| `opensearch_dashboards.yml` key | Purpose |
|---|---|
| `server.host`, `server.port` | address and port (`localhost` and 5601 by default) |
| `server.basePath`, `server.rewriteBasePath` | running behind a proxy on a sub-path |
| `opensearch.hosts` | OpenSearch nodes |
| `opensearch.username`, `opensearch.password` | the server's own service user |
| `opensearch.ssl.verificationMode`, `opensearch.ssl.certificateAuthorities` | node TLS verification |
| `server.ssl.enabled`, `server.ssl.certificate`, `server.ssl.key` | HTTPS for browsers |

In Docker some settings come from environment variables, such as `OPENSEARCH_HOSTS`.

> ⚠️ Check: the table follows the documentation; these keys were not changed in a run.

## Tenants and rights

With the security plugin a user signs in with their own account and index permissions apply in the interface too. Tenants separate saved objects between teams but **do not protect data**: data access is set by index roles. The Dashboards service user needs only its own rights.

> ⚠️ Check: tenants and user login were not tested in this run (the plugin was disabled).

## Lucene and DQL

The search bar can switch from DQL to Lucene syntax — that is the same `query_string`:

```python
r = client.search(index="web-logs", body={"query": {"query_string": {"query": "status:>=500 AND path.keyword:\\/api\\/*"}}})
print(r["hits"]["total"]["value"])
```

```text
2
```

`query_string` rejects syntactically invalid input, so do not pass your application users' raw input to it — use `simple_query_string` or explicit queries.

## Gotchas

- A dashboard over "all data for a year" loads the cluster like any heavy query.
- A new field appears in a pattern after refreshing the field list.
- You cannot aggregate on `text`: use `keyword`.
- Time is stored in UTC and shown in the time zone from the interface settings.
- Deleting `.kibana` destroys every dashboard — keep them in snapshots or in git.
- Auto-refresh on an open dashboard is a constant load.

## Interview questions

<details><summary>1. What is Dashboards relative to OpenSearch?</summary>

A separate client server.

→ [basics](basics.en.md#running-and-checking)

</details>

<details><summary>2. With whose rights does a Dev Tools request run?</summary>

The user's.

→ [basics](basics.en.md#dev-tools)

</details>

<details><summary>3. Why is Discover empty?</summary>

Often the time range.

→ [basics](basics.en.md#index-patterns-and-discover)

</details>

<details><summary>4. What is behind a time histogram?</summary>

`date_histogram`.

→ [basics](basics.en.md#visualisations-and-dashboards)

</details>

<details><summary>5. Why `osd-xsrf`?</summary>

CSRF protection.

→ [advanced](advanced.en.md#csrf-protection)

</details>

<details><summary>6. Where are dashboards stored?</summary>

In the `.kibana*` index.

→ [advanced](advanced.en.md#saved-objects)

</details>

<details><summary>7. What does `includeReferencesDeep` do?</summary>

Adds dependencies.

→ [advanced](advanced.en.md#export)

</details>

<details><summary>8. Do tenants protect data?</summary>

No.

→ [expert](expert.en.md#tenants-and-rights)

</details>

<details><summary>9. What does Lucene mode map to?</summary>

`query_string`.

→ [expert](expert.en.md#lucene-and-dql)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · OpenSearch basics](../../modules/01-opensearch-basics/overview.en.md)
- [04 · Aggregations](../../modules/04-aggregations/overview.en.md)
- [11 · Security](../../modules/11-security/overview.en.md)
- [Log analytics](../../recipes/log-analytics/overview.en.md)

## Sources

- [OpenSearch Dashboards quickstart](https://docs.opensearch.org/latest/dashboards/quickstart/)
- [Docker installation of Dashboards](https://docs.opensearch.org/latest/install-and-configure/install-dashboards/docker/)
- [Saved objects API](https://docs.opensearch.org/latest/dashboards/management/saved-objects-api/)
- [Discover and DQL](https://docs.opensearch.org/latest/dashboards/dql/)
