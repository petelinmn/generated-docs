---
title: "Код-ревью: Kubernetes"
lang: ru
track: kubernetes
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: "Kubernetes 1.34 manifests (kubeconform, PyYAML); nothing is applied to a cluster"
status: draft
updated: 2026-12-16
---


# Код-ревью: Kubernetes

🌐 **Русский** · [English](overview.en.md)

Тренировка ревью: перед тобой изменение из pull request с требованиями, в нём заложены проблемы. Темы перемешаны и заранее не названы — как в настоящем ревью.

## Как проходить

1. Прочитай контекст: часть ошибок видна только по требованиям.
2. Выпиши замечания: строка, что случится, насколько серьёзно, как исправить.
3. Открой разбор и сравни. Считай и пропуски, и ложные срабатывания: в каждой задаче есть код, который выглядит подозрительно, но верен.

## Важность замечаний

| Важность | Что значит |
|---|---|
| Блокер | Неверный результат, потеря денег или данных, зависание, дыра в безопасности. Сливать нельзя |
| Важно | Нарушено требование, будет проблема под нагрузкой или в редком случае. Исправить до слияния |
| Мелочь | Читаемость и стиль. Не блокирует |

## Задачи

| Задача | Сложность | Часть |
|---|---|---|
| [01 · Deployment и Service для веб-приложения](01-shop-web-deployment.ru.md) | 🟢 | 1 |
| [04 · Конфигурация и пароль для billing-worker](04-billing-worker-config.ru.md) | 🟢 | 1 |
| [02 · Ночная очистка: CronJob и права](02-nightly-cleanup-cronjob.ru.md) | 🟡 | 2 |
| [05 · Кластер кеша: StatefulSet и хранилище](05-cache-store-statefulset.ru.md) | 🟡 | 2 |
| [03 · Раскатка orders-api: HPA, PDB и пробы](03-orders-api-rollout.ru.md) | 🔴 | 3 |
| [06 · Публикация магазина: Ingress и NetworkPolicy](06-shop-ingress-networkpolicy.ru.md) | 🔴 | 3 |

Исходный и исправленный код вместе с тестами лежат в [code/](code/). Не заглядывай туда до разбора.

## Как запустить тесты

Из корня репозитория:

```bash
cd tracks/kubernetes/code-review/code
python -m pip install pyyaml   # once; kubeconform must be on PATH too
bats tests                      # the manifests are only parsed and validated: no cluster is touched
```

## Связанные материалы

- [Трек Kubernetes](../overview.ru.md)
