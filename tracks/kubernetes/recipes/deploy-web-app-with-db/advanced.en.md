---
title: "Web application with a database: advanced theory"
lang: en
track: kubernetes
kind: recipe
doc: advanced
slug: deploy-web-app-with-db
part: 2
tags: [statefulset,secret,postgresql,readiness-probe,deployment,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2027-01-02
---

# Web application with a database: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Data survives pod recreation

The pod `db-0` is deleted, the StatefulSet creates a new one with the same name and attaches the same PVC:

```console
$ kubectl -n learn-rdb delete pod db-0
pod "db-0" deleted from learn-rdb namespace
$ kubectl -n learn-rdb rollout status statefulset/db --timeout=300s
partitioned roll out complete: 1 new pods have been updated...
$ kubectl -n learn-rdb wait --for=condition=ready pod -l app=web --timeout=120s > /dev/null
$ kubectl -n learn-rdb exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
{"visits":4}
```

The counter kept growing instead of starting over.

## What happens without the database

The database is scaled to zero. The application's readiness starts failing, the pods are removed from the Service but are not restarted (liveness does not depend on the database):

```console
$ kubectl -n learn-rdb scale statefulset/db --replicas=0
statefulset.apps/db scaled
$ kubectl -n learn-rdb wait --for=delete pod/db-0 --timeout=120s > /dev/null
$ sleep 12
$ kubectl -n learn-rdb get deployment web
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
web    0/2     2            0           <age>
$ kubectl -n learn-rdb get endpoints web 2>/dev/null
NAME   ENDPOINTS   AGE
web                <age>
$ kubectl -n learn-rdb scale statefulset/db --replicas=1
statefulset.apps/db scaled
$ kubectl -n learn-rdb rollout status statefulset/db --timeout=300s
partitioned roll out complete: 1 new pods have been updated...
$ kubectl -n learn-rdb wait --for=condition=available deployment/web --timeout=120s
deployment.apps/web condition met
```

This is a deliberate choice: if liveness checked the database, the kubelet would restart all application pods during a database outage and make it worse. Separate probes alone are not enough: the application needs a free thread for `/healthz`. With a single thread gunicorn waits for the database in `/readyz`, liveness gets no answer, and the kubelet restarts the pods. That is why the Dockerfile sets `--threads 4`.

## Volumes

```console
$ kubectl -n learn-rdb get pvc -o jsonpath='{range .items[*]}{.metadata.name} {.status.phase} {.spec.storageClassName}{"\n"}{end}'
data-db-0 Bound standard
```

The PVC is created from the StatefulSet template and is **not deleted** with the StatefulSet by default: data has to be removed explicitly.

## Secrets

A value from a Secret is readable by anyone with `get` permission on it:

```console
$ kubectl -n learn-rdb get secret db -o jsonpath='{.data.POSTGRES_PASSWORD}' | base64 -d; echo
change-me
```

For a real secret: do not keep a manifest with the password in Git, restrict RBAC permissions, use an external store (External Secrets, Sealed Secrets) and etcd encryption.

## Startup order

Kubernetes does not guarantee that the database comes up before the application. The application must survive an unavailable database: here the readiness probe and a connection per request are responsible for it.

## Common mistakes

- **A database in a Deployment with a volume:** during a rolling update two pods may claim one volume.
- **`PGDATA` at the root of the volume:** PostgreSQL refuses to initialize a non-empty directory (some volumes contain `lost+found`); hence the subdirectory.
- **A liveness probe depending on the database:** cascading restarts.
- **A password in the manifest's `env` or in the image.**
- **No `resources.requests`:** the scheduler does not know how much is needed.

> ⚠️ Check: the behaviour of `PGDATA` on volumes with `lost+found`, `persistentVolumeClaimRetentionPolicy` and secret management tools — see the documentation; not run here.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [11 · Probes and resources](../../modules/11-probes-and-resources/overview.en.md)
- [17 · Security](../../modules/17-security/overview.en.md)

## Sources

- [Kubernetes: StatefulSet — PVC retention](https://kubernetes.io/docs/concepts/workloads/controllers/statefulset/#persistentvolumeclaim-retention)
- [Kubernetes: Liveness, readiness and startup probes](https://kubernetes.io/docs/concepts/configuration/liveness-readiness-startup-probes/)
- [Kubernetes: Good practices for Secrets](https://kubernetes.io/docs/concepts/security/secrets-good-practices/)
