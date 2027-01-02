---
title: "Веб-приложение с базой данных"
lang: ru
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

# Веб-приложение с базой данных

🌐 **Русский** · [English](overview.en.md)

> Рецепт: веб-приложение с PostgreSQL в Kubernetes — Secret, StatefulSet с постоянным томом, headless Service, Deployment приложения с probes и Service.

## Коротко

База данных — приложение с состоянием: ей нужны постоянный том и устойчивое имя, поэтому она запускается как StatefulSet с `volumeClaimTemplates` и headless Service. Веб-приложение не хранит состояния: это обычный Deployment с несколькими репликами. Пароль и имя базы передаются через Secret. Приложение проверяет БД в readiness probe: пока база недоступна, поды не получают трафик, но и не перезапускаются. Проверено в kind, Kubernetes 1.37.0, PostgreSQL 17.

## Ключевые идеи

- Состояние — в StatefulSet с PVC; без состояния — в Deployment.
- Приложение обращается к базе по DNS-имени Service (`db`).
- Readiness зависит от БД, liveness — нет.
- Данные переживают пересоздание пода, потому что живут в PersistentVolume.
- Secret — это не шифрование: значения лишь кодируются в base64.
- Для продакшена базу чаще берут как управляемый сервис или через оператор.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Учебная среда, dev-кластер | такой StatefulSet |
| Продакшен | управляемая БД или оператор (CloudNativePG и т. п.) |
| Нужны бэкапы | см. CronJob-бэкапы |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | манифесты: Secret, StatefulSet, Service, Deployment; запуск и проверка |
| [2. Продвинутая теория](advanced.ru.md) | хранение данных, probes, порядок запуска, частые ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes recipes/deploy-web-app-with-db level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes recipes/deploy-web-app-with-db level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [07 · Конфигурация и секреты](../../modules/07-config-and-secrets/overview.ru.md)
- [08 · Хранилище](../../modules/08-storage/overview.ru.md)
- [12 · StatefulSet, Job и другие](../../modules/12-workloads/overview.ru.md)
- [11 · Probes и ресурсы](../../modules/11-probes-and-resources/overview.ru.md)
