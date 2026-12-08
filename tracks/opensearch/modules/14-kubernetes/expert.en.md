---
title: "OpenSearch on Kubernetes: expert"
lang: en
track: opensearch
kind: module
doc: expert
slug: 14-kubernetes
part: 3
tags: [opensearch, kubernetes, statefulset, operator, persistent-volume]
versions: "OpenSearch 3.10.1; opensearch-k8s-operator 3.0.0"
status: draft
updated: 2026-12-08
---

# OpenSearch on Kubernetes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). What the operator does itself and where a person is needed.

## Operator resources

| Resource | Describes |
|---|---|
| `OpenSearchCluster` | nodes, Dashboards, TLS, monitoring, snapshot repositories |
| `OpensearchUser`, `OpensearchRole`, `OpensearchUserRoleBinding` | users and rights |
| `OpensearchActionGroup`, `OpensearchTenant` | action groups and tenants |
| `OpenSearchISMPolicy` | the index lifecycle |
| `OpensearchIndexTemplate`, `OpensearchComponentTemplate` | index templates |
| `OpensearchSnapshotPolicy` | a snapshot schedule |

The capitalisation of the names is inconsistent — copy it from the CRDs: `kubectl api-resources | grep -i opensearch`.

> ⚠️ Check: the resource list comes from a summary of the documentation; compare it with the CRDs of the installed version.

## Upgrades and scaling

- The version is changed in `general.version`; nodes restart one at a time.
- Downgrades and skipping a major version are unsupported. A rollback means restoring a snapshot into a new cluster.
- SmartScaler (`spec.confMgmt.smartScaler`) is on for new clusters and empties a node before removal; without it the node is removed without draining.
- Cluster-manager-eligible nodes are removed one at a time using voting exclusions (`_cluster/voting_config_exclusions`).
- Changing `additionalConfig` triggers a rolling restart.

> ⚠️ Check: the operator behaviour was not verified on a cluster.

## Moving from operator 2.x

Version 3.0 changed the API group from `opensearch.opster.io` to `opensearch.org`. While resources of the old group exist, do not disable `legacyAPI.enabled`: removing the CRDs would remove the objects too. Upgrading the operator from 2.x restarts every node in turn, and OpenSearch must already be 2.19.2 or newer. Read the migration guide in the operator repository.

> ⚠️ Check: the migration conditions were not verified in practice.

## Secrets and access

The admin password and the security configuration are passed through Secrets. For production configure your own or operator-generated certificates (`security.tls.transport.generate`, `security.tls.http.generate`), your own passwords, and do not expose port 9200 outside. The Secret itself never goes into git.

## Zones and gotchas

- The operator's host anti-affinity is soft: two OpenSearch nodes may land on one machine.
- Spreading pods across zones is not enough: set a node attribute and `cluster.routing.allocation.awareness.attributes`, or both copies of a shard may sit in one zone.
- A CPU limit causes throttling and long pauses; a memory limit below heap plus overhead means OOMKill.
- A liveness probe that requires `green` turns degradation into a cascade of restarts.
- Local disks are fast, but after losing a machine the node is rebuilt only from replicas.
- A PDB does not protect against a machine failure, only against voluntary eviction.

## Interview questions

<details><summary>1. Why a StatefulSet and not a Deployment?</summary>

Stable names and per-node volumes are needed.

→ [basics](basics.en.md#what-the-cluster-needs-from-kubernetes)

</details>

<details><summary>2. Why `vm.max_map_count`?</summary>

Lucene memory-maps many files.

→ [basics](basics.en.md#what-the-cluster-needs-from-kubernetes)

</details>

<details><summary>3. Why does the operator need cert-manager?</summary>

For the webhook certificate.

→ [basics](basics.en.md#installing-the-operator)

</details>

<details><summary>4. Does the operator support one node?</summary>

No.

→ [basics](basics.en.md#a-minimal-cluster)

</details>

<details><summary>5. Why dedicated cluster managers?</summary>

Management is isolated from data load.

→ [advanced](advanced.en.md#separate-node-pools)

</details>

<details><summary>6. How much memory for the heap?</summary>

About half, below ~32 GB.

→ [advanced](advanced.en.md#memory-and-quorum)

</details>

<details><summary>7. Why not 2 or 4 managers?</summary>

They tolerate no more failures than 1 and 3.

→ [advanced](advanced.en.md#memory-and-quorum)

</details>

<details><summary>8. What to do before a planned restart?</summary>

`allocation.enable: primaries` and a flush.

→ [advanced](advanced.en.md#restarting-a-node)

</details>

<details><summary>9. Why may a drain never finish?</summary>

The shards have nowhere to go.

→ [advanced](advanced.en.md#draining-a-node)

</details>

<details><summary>10. How to roll a version back?</summary>

Restore a snapshot into a new cluster.

→ [expert](expert.en.md#upgrades-and-scaling)

</details>

<details><summary>11. What changed in the operator 3.0 API?</summary>

The group became `opensearch.org`.

→ [expert](expert.en.md#moving-from-operator-2x)

</details>

<details><summary>12. Is spreading pods across zones enough?</summary>

No, allocation awareness is needed.

→ [expert](expert.en.md#zones-and-gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [07 · Cluster and shards](../../modules/07-cluster-and-shards/overview.en.md)
- [12 · Monitoring and snapshots](../../modules/12-monitoring-and-snapshots/overview.en.md)
- [11 · Security](../../modules/11-security/overview.en.md)
- [Kubernetes: storage](../../../kubernetes/modules/08-storage/overview.en.md)
- [Kubernetes: workloads](../../../kubernetes/modules/12-workloads/overview.en.md)
- [Kubernetes: CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)

## Sources

- [OpenSearch operator user guide 3.0.0](https://github.com/opensearch-project/opensearch-k8s-operator/blob/v3.0.0/docs/userguide/main.md)
- [OpenSearch Kubernetes Operator 3.0 GA](https://opensearch.org/blog/opensearch-kubernetes-operator-3-0-is-now-generally-available/)
- [Cluster formation: voting and quorums](https://docs.opensearch.org/latest/tuning-your-cluster/index/)
- [Rolling upgrade](https://docs.opensearch.org/latest/install-and-configure/upgrade-opensearch/rolling-upgrade/)
