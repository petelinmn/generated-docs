---
title: "Web application with a database: expert theory"
lang: en
track: kubernetes
kind: recipe
doc: expert
slug: deploy-web-app-with-db
part: 2
tags: [statefulset,secret,postgresql,readiness-probe,deployment,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2026-12-07
---

# Web application with a database: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Reference of decisions

| Element | Purpose | Verified |
|---|---|---|
| `Secret` + `envFrom` | connection parameters | yes |
| headless `Service` (`clusterIP: None`) | a stable pod DNS name | yes |
| `StatefulSet` + `volumeClaimTemplates` | a volume per replica | yes |
| `readinessProbe` with `pg_isready` | PostgreSQL readiness | yes |
| application `readinessProbe` on `/readyz` | no traffic without a database | yes |
| `livenessProbe` on `/healthz` | restarting a hung process | defined |
| `initContainers` to wait for the database | startup order | not used |
| schema migrations as a separate `Job` | schema changes | not used |
| `PodDisruptionBudget` | protection during node maintenance | not used |
| PostgreSQL replication | high availability | not configured |

## Internals

A StatefulSet creates pods with persistent names (`db-0`) and for each a PVC `data-db-0` from the template. A new pod with the same name gets the same PVC, so the data is kept. A headless Service gives no virtual IP: the DNS name `db` resolves straight to the addresses of ready pods. The `web` Service balances only over pods that passed readiness.

## Gotchas

- **One PostgreSQL replica is not high availability:** recreating the pod means downtime.
- **`replicas: 3` in the StatefulSet creates no replication:** you get three independent databases.
- **The `POSTGRES_*` variables apply only at the first initialization** of an empty volume: changing the password in the Secret does not change it in an existing database.
- **Deleting the StatefulSet keeps the PVC,** while deleting the namespace removes it too.
- **Updating a Secret does not restart pods:** environment variables are read at start.

> ⚠️ Check: that the password does not change after the first initialization — see the PostgreSQL image documentation; not checked here.

## Trade-offs and alternatives

- **A managed database:** less operations, more expensive, outside the cluster.
- **An operator (CloudNativePG, Zalando):** replication and backups, but more complex.
- **A Helm chart:** quick, but you need to understand what is inside.

> ⚠️ Check: the capabilities of operators and charts — see their documentation; not run.

## Interview questions

<details><summary>1. Why run a database as a StatefulSet rather than a Deployment?</summary>

It needs a stable name and its own persistent volume per replica.

→ [basics](basics.en.md#manifests)

</details>

<details><summary>2. Why a headless Service?</summary>

It gives a DNS name that resolves to the pods themselves, with no virtual IP.

→ [expert](expert.en.md#internals)

</details>

<details><summary>3. Why must liveness not check the database?</summary>

A database outage would cause mass restarts of the application.

→ [advanced](advanced.en.md#what-happens-without-the-database)

</details>

<details><summary>4. What happens to application pods when the database is unavailable?</summary>

They become not ready and leave the Service, but are not restarted.

→ [advanced](advanced.en.md#what-happens-without-the-database)

</details>

<details><summary>5. Does data survive deleting the database pod?</summary>

Yes: the new pod gets the same PVC.

→ [advanced](advanced.en.md#data-survives-pod-recreation)

</details>

<details><summary>6. Is a Secret encryption?</summary>

No, base64 encoding; RBAC and etcd encryption protect it.

→ [advanced](advanced.en.md#secrets)

</details>

<details><summary>7. What does `replicas: 3` give PostgreSQL without an operator?</summary>

Three independent databases, not replication.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>8. You changed the password in the Secret — did it change in the database?</summary>

No: the `POSTGRES_*` variables apply only when an empty volume is initialized.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>9. Does Kubernetes guarantee the startup order of database and application?</summary>

No; the application must survive an unavailable database.

→ [advanced](advanced.en.md#startup-order)

</details>

<details><summary>10. What happens to the PVC after deleting the StatefulSet?</summary>

It stays (by default) and is deleted explicitly.

→ [advanced](advanced.en.md#volumes)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [12 · StatefulSet, Job and others](../../modules/12-workloads/overview.en.md)
- [19 · CRDs and operators](../../modules/19-crd-and-operators/overview.en.md)

## Sources

- [Kubernetes: StatefulSets](https://kubernetes.io/docs/concepts/workloads/controllers/statefulset/)
- [Kubernetes: Headless Services](https://kubernetes.io/docs/concepts/services-networking/service/#headless-services)
- [PostgreSQL: Docker image](https://hub.docker.com/_/postgres)
