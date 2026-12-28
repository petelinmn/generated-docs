---
title: "Deploying microservices: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 12-deployment
part: 2
tags: [deployment, rolling-update, blue-green, canary, feature-flag, gitops, expand-contract]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Deploying microservices: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): rolling update, blue-green, canary, feature flag, GitOps.

## Database migrations: expand / contract

Versions are deployed gradually, so the old and new code versions run at the same time against one database. An incompatible migration ("rename a column") breaks the old one. The solution is **expand/contract** (parallel change):

1. **Expand**: add the new column, leaving the old one; the code writes to both.
2. Move the data and switch reads to the new one.
3. **Contract**: after all versions have been released, delete the old column.

Each step is compatible with the previous and next code versions.

## Readiness checks and probes

The platform decides whether to send traffic to an instance by **readiness** and whether to restart it by **liveness** ([09 · Observability](../09-observability/overview.en.md)). In a rolling update a new instance receives traffic only after a successful readiness check; slow initialisation without a probe causes errors during the release.

## Automatic rollback

A release is accompanied by automatic checks: error share, latency, business metrics. When a threshold is violated, rollback starts without a human. For a canary, metric analysis over a time window is used.

## The delivery pipeline

A typical path: build → unit and contract tests ([11 · Testing](../11-testing/overview.en.md)) → image → deploy to a test environment → canary in production → full release. The same image passes all stages. Details are in the [CI/CD track](../../../cicd/overview.en.md).

## Feature flags: kinds

| Kind | Lifetime | Example |
|---|---|---|
| release | short | enable the new checkout |
| experiment | for the A/B test | compare two variants |
| operational | long | switch off a heavy feature under overload |
| permission | long | a feature only for a paid plan |

Release flags are removed after full enablement: otherwise conditional code accumulates.

## Expand/contract step by step

Renaming the column `name` to `full_name` during a gradual rollout requires the old and the new code to work at the same time.

```mermaid
flowchart LR
    A["before: name only"] --> B["expand: name and full_name,<br/>triggers copy the value,<br/>old rows filled"]
    B --> C["rollout of the new version<br/>(rollback possible)"]
    C --> D["contract: full_name only"]
```

| Schema stage | Old code (writes and reads `name`) | New code (writes and reads `full_name`) |
|---|---|---|
| before the migration | works | fails: no column |
| after expand | works | works |
| after contract | fails: no column | works |

Before expanding the new code does not work, after contracting the old one does not, and in between both do: rollout and rollback happen exactly in that window. Triggers (or dual writes in code) keep the columns equal whichever version writes; they are needed for both inserts and updates.

On a large table filling with one `UPDATE` locks rows for a long time, so it is done in batches. The contract step is a separate release, made once you are sure the old version runs nowhere, background jobs and reports included.


## When to use

| Situation | Approach |
|---|---|
| the database schema changes | expand/contract |
| slow service start | a readiness probe |
| rollback without a human is needed | automatic checks and a threshold |
| a long-lived flag | move to permission configuration |
| not suitable: an incompatible migration in one step | breaks running versions |

## Try it yourself

1. What are the three steps of expand/contract?
2. Why a readiness probe in a rolling update?
3. When must a release flag be removed?

<details><summary>Answers</summary>

1. Add the new (expand), move the data and switch reads, remove the old (contract).
2. So that a new instance gets no traffic until it is ready; otherwise there will be errors during the release.
3. After the feature is fully enabled and stability is confirmed.

</details>

## Common mistakes

- ❌ Renaming a column in one migration.
- ❌ An instance without a readiness probe.
- ❌ Rolling back code without rolling back a compatible data migration.

## Related materials

- [Previous module: testing](../11-testing/overview.en.md)
- Next module: [13 · Migration from a monolith](../13-migration/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Kubernetes. Performing a Rolling Update](https://kubernetes.io/docs/tutorials/kubernetes-basics/update/update-intro/)
- [Martin Fowler. BlueGreenDeployment](https://martinfowler.com/bliki/BlueGreenDeployment.html)
- [Martin Fowler. CanaryRelease](https://martinfowler.com/bliki/CanaryRelease.html)
- [Martin Fowler. Feature Toggles](https://martinfowler.com/articles/feature-toggles.html)
- [OpenGitOps. Principles](https://opengitops.dev/)
