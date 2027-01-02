---
title: "Веб-приложение с БД: продвинутая теория"
lang: ru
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

# Веб-приложение с БД: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Данные переживают пересоздание пода

Под `db-0` удаляется, StatefulSet создаёт новый с тем же именем и присоединяет тот же PVC:

```console
$ kubectl -n learn-rdb delete pod db-0
pod "db-0" deleted from learn-rdb namespace
$ kubectl -n learn-rdb rollout status statefulset/db --timeout=300s
partitioned roll out complete: 1 new pods have been updated...
$ kubectl -n learn-rdb wait --for=condition=ready pod -l app=web --timeout=120s > /dev/null
$ kubectl -n learn-rdb exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
{"visits":4}
```

Счётчик продолжил расти, а не начался заново.

## Что происходит без базы

База масштабируется до нуля. Readiness приложения начинает проваливаться, поды убираются из Service, но не перезапускаются (liveness от базы не зависит):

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

Это осознанный выбор: если бы liveness проверял базу, kubelet перезапускал бы все поды приложения при сбое БД и усугублял его. Одного разделения проверок мало: у приложения должен быть свободный поток для `/healthz`. С одним потоком gunicorn ждёт базу в `/readyz`, liveness не получает ответа, и kubelet перезапускает поды. Поэтому в Dockerfile задано `--threads 4`.

## Тома

```console
$ kubectl -n learn-rdb get pvc -o jsonpath='{range .items[*]}{.metadata.name} {.status.phase} {.spec.storageClassName}{"\n"}{end}'
data-db-0 Bound standard
```

PVC создаётся из шаблона StatefulSet и **не удаляется** вместе с StatefulSet по умолчанию: данные нужно удалять явно.

## Секреты

Значение из Secret читается любым, у кого есть право `get` на Secret:

```console
$ kubectl -n learn-rdb get secret db -o jsonpath='{.data.POSTGRES_PASSWORD}' | base64 -d; echo
change-me
```

Для настоящего секрета: не храните манифест с паролем в Git, ограничьте права RBAC, используйте внешнее хранилище (External Secrets, Sealed Secrets) и шифрование etcd.

## Порядок запуска

Kubernetes не гарантирует, что база поднимется раньше приложения. Приложение обязано переживать недоступность базы: здесь за это отвечают readiness probe и подключение на каждый запрос.

## Частые ошибки

- **База в Deployment с томом:** при rolling update два пода могут претендовать на один том.
- **`PGDATA` в корне тома:** PostgreSQL отказывается инициализировать непустой каталог (на некоторых томах есть `lost+found`); поэтому задан подкаталог.
- **Liveness, зависящий от БД:** каскадные перезапуски.
- **Пароль в `env` манифеста или в образе.**
- **Нет `resources.requests`:** планировщик не знает, сколько нужно ресурсов.

> ⚠️ Проверить: поведение `PGDATA` на томах с `lost+found`, поведение `persistentVolumeClaimRetentionPolicy` и инструменты управления секретами — по документации; здесь не запускались.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [11 · Probes и ресурсы](../../modules/11-probes-and-resources/overview.ru.md)
- [17 · Безопасность](../../modules/17-security/overview.ru.md)

## Источники

- [Kubernetes: StatefulSet — PVC retention](https://kubernetes.io/docs/concepts/workloads/controllers/statefulset/#persistentvolumeclaim-retention)
- [Kubernetes: Liveness, readiness and startup probes](https://kubernetes.io/docs/concepts/configuration/liveness-readiness-startup-probes/)
- [Kubernetes: Good practices for Secrets](https://kubernetes.io/docs/concepts/security/secrets-good-practices/)
