---
title: "A web application with a database"
lang: en
track: kubernetes
kind: recipe
doc: overview
slug: deploy-web-app-with-db
part: 2
levels: [1, 2, 3, 4]
tags: [statefulset,secret,postgresql,readiness-probe,deployment,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2027-01-02
---

# A web application with a database

🌐 [Русский](overview.ru.md) · **English**

> Recipe: a web application with PostgreSQL in Kubernetes — a Secret, a StatefulSet with a persistent volume, a headless Service, an application Deployment with probes and a Service.

## In short

A database is a stateful application: it needs a persistent volume and a stable name, so it runs as a StatefulSet with `volumeClaimTemplates` and a headless Service. The web application keeps no state: it is an ordinary Deployment with several replicas. The password and database name are passed through a Secret. The application checks the database in its readiness probe: while the database is unavailable the pods get no traffic but are not restarted either. Verified in kind, Kubernetes 1.37.0, PostgreSQL 17.

## Key ideas

- State lives in a StatefulSet with a PVC; stateless things in a Deployment.
- The application reaches the database by the Service DNS name (`db`).
- Readiness depends on the database, liveness does not.
- Data survives pod recreation because it lives in a PersistentVolume.
- A Secret is not encryption: values are merely base64-encoded.
- In production the database is usually a managed service or run by an operator.

## Minimal example

```console
$ kubectl create namespace learn-rdb
namespace/learn-rdb created
$ kubectl -n learn-rdb apply -f k8s/
service/db created
statefulset.apps/db created
secret/db created
deployment.apps/web created
service/web created
$ kubectl -n learn-rdb rollout status statefulset/db --timeout=300s
partitioned roll out complete: 1 new pods have been updated...
$ kubectl -n learn-rdb rollout status deployment/web --timeout=300s
deployment "web" successfully rolled out
```

```console
$ kubectl -n learn-rdb exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
{"visits":1}
$ kubectl -n learn-rdb exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
{"visits":2}
$ kubectl -n learn-rdb exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
{"visits":3}
```

## When to use and when not

| Situation | Approach |
|---|---|
| A learning environment, a dev cluster | a StatefulSet like this |
| Production | a managed database or an operator (CloudNativePG and the like) |
| Backups are needed | see CronJob backups |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | manifests: Secret, StatefulSet, Service, Deployment; running and checking |
| [2. Advanced theory](advanced.en.md) | data persistence, probes, startup order, common mistakes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes recipes/deploy-web-app-with-db level 5` |
| 6. Tests | not created yet — `/learn kubernetes recipes/deploy-web-app-with-db level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [07 · Configuration and secrets](../../modules/07-config-and-secrets/overview.en.md)
- [08 · Storage](../../modules/08-storage/overview.en.md)
- [12 · StatefulSet, Job and others](../../modules/12-workloads/overview.en.md)
- [11 · Probes and resources](../../modules/11-probes-and-resources/overview.en.md)
