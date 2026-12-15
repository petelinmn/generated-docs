---
title: "Grafana: expert"
lang: en
track: observability
kind: module
doc: expert
slug: 04-grafana
part: 1
tags: [observability, grafana, dashboard, data-source, provisioning, variables, panels]
versions: "Grafana 13.4"
status: draft
updated: 2026-12-15
---

# Grafana: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Grafana is a Go server with its own database (SQLite by default) for users, organisations, permissions and (if provisioning is not used) dashboards. For a query the browser sends the server a description of the query and the server calls the data source plugin: with `access: proxy` the server opens the connection to Prometheus. The result comes back as "data frames" that the panel renders. So `/api/ds/query` returns the same structure for any source.

Dashboards are stored as a JSON model with a schema version (`schemaVersion`); Grafana upgrades old versions when it opens them. Provisioning is read at startup and on a timer; such dashboards are marked and protected from deletion through the API.

Configuration is the `grafana.ini` file and `GF_<SECTION>_<KEY>` environment variables (for example `GF_SECURITY_ADMIN_PASSWORD`); the variables take priority.

## Reference

### Entities

| Entity | What it is |
|---|---|
| Organisation | an isolated space of users and data |
| Folder | a grouping of dashboards with shared permissions |
| Data source | a connection to a store (`uid`, `type`, `url`) |
| Dashboard | JSON with panels, variables, time |
| Service account | a non-interactive account for the API with a token |

### HTTP API (main)

| Method and path | Purpose |
|---|---|
| `GET /api/health` | state and version (no authentication) |
| `GET /api/datasources` | list sources |
| `GET /api/datasources/uid/<uid>/health` | check the connection |
| `GET /api/search` | search dashboards |
| `GET /api/dashboards/uid/<uid>` | a dashboard and its metadata |
| `POST /api/ds/query` | query a source |
| `POST /api/serviceaccounts` | create a service account |

### Roles

| Role | Rights |
|---|---|
| Viewer | view |
| Editor | edit dashboards |
| Admin | manage the organisation, sources, users |

## Gotchas

### Provisioned means read-only

```console
$ curl -s -o /dev/null -w '%{http_code}\n' localhost:3000/api/dashboards/uid/app-red     # no credentials
401
$ curl -s -u admin:learnpass -X DELETE localhost:3000/api/dashboards/uid/app-red
{"message":"provisioned dashboard cannot be deleted"}
$ curl -s -u admin:learnpass -X POST localhost:3000/api/serviceaccounts -H 'Content-Type: application/json' -d '{"name":"ci","role":"Viewer"}' | jq -r '[.name,.role] | join(" ")'
ci Viewer
```

Deleting or editing a provisioned dashboard through the API is rejected; you must change the file.

### Referring to a source by name

A dashboard bound to a source's name breaks when it is renamed. The `uid` from provisioning stays stable.

### Access without authentication

```console
$ curl -s -o /dev/null -w '%{http_code}\n' localhost:3000/api/dashboards/uid/app-red     # no credentials
401
$ curl -s -u admin:learnpass -X DELETE localhost:3000/api/dashboards/uid/app-red
{"message":"provisioned dashboard cannot be deleted"}
$ curl -s -u admin:learnpass -X POST localhost:3000/api/serviceaccounts -H 'Content-Type: application/json' -d '{"name":"ci","role":"Viewer"}' | jq -r '[.name,.role] | join(" ")'
ci Viewer
```

Without credentials the API returns `401`. Anonymous access is enabled separately (`GF_AUTH_ANONYMOUS_ENABLED`): do not enable it without need.

### A password in an environment variable

A learning password in the launch command is visible in the process list and in `docker inspect`. In a real system use secrets (Docker secrets, variables from a vault).

### Heavy queries on every dashboard

Every panel refresh is a query to Prometheus. A dashboard with 30 panels and a 5-second auto-refresh creates a load multiplied by the number of viewers. Use recording rules and a sensible `refresh`.

## Trade-offs and alternatives

| Solution | Plus | Minus |
|---|---|---|
| Grafana + provisioning | dashboards as code | edits only through files |
| Dashboards in the UI | fast | lost, no review |
| The built-in Prometheus UI | nothing to install | no dashboards, no logs or traces |
| Cloud SaaS (Grafana Cloud and others) | nothing to operate | price, data with the vendor |
| Kibana, Datadog | their own ecosystems | a different data model |

## Interview questions

**1. What does Grafana store and what does it not?**

<details><summary>Answer</summary>

It stores users, permissions, dashboards and settings. The data of metrics, logs and traces stays in the sources.

</details>

**2. Why does a data source have a `uid`?**

<details><summary>Answer</summary>

Dashboards refer to it, not to the name: renaming does not break panels, and provisioning gives a stable identifier.

</details>

**3. What does `access: proxy` mean?**

<details><summary>Answer</summary>

The Grafana server performs the requests to the source; the browser needs no direct access.

</details>

**4. What is provisioning?**

<details><summary>Answer</summary>

Describing sources and dashboards with YAML/JSON files that Grafana reads itself: "configuration as code".

</details>

**5. How do dashboard variables work?**

<details><summary>Answer</summary>

Values come from a query (or a list) and are substituted into panel queries as `$name`.

</details>

**6. How do you automate work with Grafana safely?**

<details><summary>Answer</summary>

A service account with a minimal role and a token, not the administrator password.

</details>

**7. Gotcha: a provisioned dashboard cannot be deleted through the API. Why?**

<details><summary>Answer</summary>

It is marked `provisioned`: the file is the source of truth. Change or delete the file.

</details>

**8. How does `stat` differ from `timeseries`?**

<details><summary>Answer</summary>

`stat` shows one value (for example the current error share), `timeseries` the course of a value over time.

</details>

**9. How do you limit a dashboard's load on Prometheus?**

<details><summary>Answer</summary>

Recording rules, fewer panels, a larger `refresh`, limited time ranges.

</details>

**10. How do you check that a source works?**

<details><summary>Answer</summary>

`GET /api/datasources/uid/<uid>/health` or the Save & test button in the UI.

</details>

**11. Where is Grafana's configuration stored?**

<details><summary>Answer</summary>

In `grafana.ini` and `GF_*` environment variables (which take priority).

</details>

**12. Why does a dashboard have a schema version?**

<details><summary>Answer</summary>

So Grafana can migrate the JSON of old dashboards when they are opened in a new version.

</details>

## Cheat sheet

```bash
curl localhost:3000/api/health
curl -u admin:PASS localhost:3000/api/datasources
curl -u admin:PASS 'localhost:3000/api/search?query=RED'
curl -u admin:PASS localhost:3000/api/dashboards/uid/UID
curl -u admin:PASS localhost:3000/api/datasources/uid/UID/health
# provisioning: /etc/grafana/provisioning/{datasources,dashboards}/*.yaml
```

## Related materials

- [Quiz](quiz.en.md)
- [03 · PromQL](../03-promql/expert.en.md)

## Sources

- [Grafana: Configuration](https://grafana.com/docs/grafana/latest/setup-grafana/configure-grafana/)
- [Grafana: Dashboard JSON model](https://grafana.com/docs/grafana/latest/dashboards/build-dashboards/view-dashboard-json-model/)
- [Grafana: Roles and permissions](https://grafana.com/docs/grafana/latest/administration/roles-and-permissions/)
- [Grafana: Data source HTTP API](https://grafana.com/docs/grafana/latest/developers/http_api/data_source/)
