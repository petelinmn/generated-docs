---
title: "OpenSearch Dashboards"
lang: en
track: opensearch
kind: library
doc: overview
slug: opensearch-dashboards
part: 2
levels: [1, 2, 3, 4]
tags: [opensearch, opensearch-dashboards, visualization, dev-tools, saved-objects]
versions: "OpenSearch Dashboards 3.10.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# OpenSearch Dashboards

🌐 [Русский](overview.ru.md) · **English**

> The web interface of OpenSearch: a query console, document browsing, visualisations and dashboards.

## In short

Dashboards is a separate Node.js server (port 5601) that talks to OpenSearch and keeps its own settings in the `.kibana` index. You write requests in it (Dev Tools), browse documents (Discover) and build visualisations. The HTTP API and moving objects were tested on version 3.10.0; **actions in the interface were not performed here** and follow the documentation.

## Key ideas

- Keep the Dashboards and OpenSearch versions aligned.
- An index pattern links the interface to indices.
- Dashboards are saved objects and can live in git.
- Modifying requests need the `osd-xsrf` header.
- The interface must not be exposed without authentication.

## Minimal example

```bash
docker network create learn-os-net
docker run -d --name learn-os --network learn-os-net -p 127.0.0.1:9200:9200 -e discovery.type=single-node -e DISABLE_SECURITY_PLUGIN=true opensearchproject/opensearch:3.10.1
docker run -d --name learn-os-dash --network learn-os-net -p 127.0.0.1:5601:5601 -e 'OPENSEARCH_HOSTS=["http://learn-os:9200"]' -e DISABLE_SECURITY_DASHBOARDS_PLUGIN=true opensearchproject/opensearch-dashboards:3.10.0
```

## When to use and when not

| Task | Tool |
|---|---|
| Explore data, debug queries | Dashboards |
| Infrastructure metrics and alerts from many sources | often Grafana |
| A search UI for product users | your own application, not Dashboards |
| Automation and CI | the OpenSearch REST API directly |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | running it, Dev Tools, an index pattern and Discover |
| [2. Advanced theory](advanced.en.md) | saved objects and moving them, the API, settings and access |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn opensearch opensearch-dashboards level 5` |
| 6. Tests | not created yet — `/learn opensearch opensearch-dashboards level 6` |

## Related materials

- [01 · OpenSearch basics](../../modules/01-opensearch-basics/overview.en.md)
- [04 · Aggregations](../../modules/04-aggregations/overview.en.md)
- [11 · Security](../../modules/11-security/overview.en.md)
- [Log analytics](../../recipes/log-analytics/overview.en.md)
