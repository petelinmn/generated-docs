---
title: "Deploying microservices: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 12-deployment
part: 2
tags: [deployment, rolling-update, blue-green, canary, feature-flag, gitops, expand-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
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

## Expand/contract step by step on SQLite

Renaming a column during a gradual rollout requires old and new code to work at the same time. The model runs both versions after every migration step.

```python
# Expand / contract: rename a column while old and new code run together.
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT)")

def old_code():
    db.execute("INSERT INTO users (name) VALUES ('old')")
    db.execute("SELECT name FROM users").fetchall()

def new_code():
    db.execute("INSERT INTO users (full_name) VALUES ('new')")
    db.execute("SELECT full_name FROM users").fetchall()

def status(step):
    result = []
    for label, code in (("old", old_code), ("new", new_code)):
        try:
            code()
            result.append(f"{label}=ok")
        except sqlite3.OperationalError:
            result.append(f"{label}=FAIL")
    print(f"{step:<22}", *result)

status("before")
db.execute("ALTER TABLE users ADD COLUMN full_name TEXT")
# Triggers keep the two columns equal whichever code writes.
db.execute("""CREATE TRIGGER fill_new AFTER INSERT ON users WHEN NEW.full_name IS NULL
              BEGIN UPDATE users SET full_name = NEW.name WHERE id = NEW.id; END""")
db.execute("""CREATE TRIGGER fill_old AFTER INSERT ON users WHEN NEW.name IS NULL
              BEGIN UPDATE users SET name = NEW.full_name WHERE id = NEW.id; END""")
db.execute("UPDATE users SET full_name = name WHERE full_name IS NULL")
status("expanded")
print("rows out of sync:",
      db.execute("SELECT count(*) FROM users WHERE name IS NOT full_name").fetchone()[0])
db.execute("DROP TRIGGER fill_new")
db.execute("DROP TRIGGER fill_old")
db.execute("ALTER TABLE users DROP COLUMN name")
status("contracted")
```

Output:

```text
before                 old=ok new=FAIL
expanded               old=ok new=ok
rows out of sync: 0
contracted             old=FAIL new=ok
```

Before expanding the new code fails, after contracting the old one does, and in between both work: that is the window for rollout and rollback. Triggers copy the value whichever code writes. The example covers only inserts; updates need the same triggers.

On a large table a backfill with one `UPDATE` locks rows for long, so it is done in portions. The contract step is a separate release, made once you are sure the old version runs nowhere, including background jobs and reports.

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
