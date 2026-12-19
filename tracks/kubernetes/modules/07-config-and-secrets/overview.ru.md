---
title: "ConfigMap и Secret"
lang: ru
track: kubernetes
kind: module
doc: overview
slug: 07-config-and-secrets
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [configmap, secret, environment-variables, volume, base64, immutable, configuration, encryption-at-rest]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-12-19
---

# ConfigMap и Secret

🌐 **Русский** · [English](overview.en.md)

## Коротко

Конфигурация не должна жить внутри образа: один и тот же образ запускают в разных окружениях с разными настройками. В Kubernetes для этого есть два объекта: **ConfigMap** хранит обычные настройки, **Secret** — чувствительные данные (пароли, токены, сертификаты). Оба подключаются к поду как переменные окружения или как файлы. Важно: Secret по умолчанию только закодирован в base64, но не зашифрован.

## Ключевые идеи

- **ConfigMap и Secret — пары «ключ → значение»,** созданные отдельно от пода; один объект можно подключить ко многим подам.
- **Два способа подключения:** переменные окружения (`env`, `envFrom`) и тома (файлы). Переменные фиксируются при старте контейнера, файлы в томе обновляются без перезапуска.
- **base64 — не шифрование.** Значение Secret декодируется одной командой, а в etcd по умолчанию лежит открытым текстом: защита строится на RBAC и шифровании etcd.
- **Изменение ConfigMap не перезапускает поды:** новые значения подхватят только поды, пересозданные после изменения (или том, но не `subPath`).
- **Отсутствующий ConfigMap или ключ блокирует запуск:** статус `CreateContainerConfigError`, если ссылка не помечена `optional: true`.
- **`immutable: true`** запрещает менять объект: защита от случайных правок и разгрузка API server.
- **Ограничение размера — 1 МиБ** на объект; имена ключей — `[-._a-zA-Z0-9]+`.

## Минимальный пример

Сначала подготовка (один раз): кластер kind `learn` ([как создать — модуль 03](../03-local-cluster-and-kubectl/overview.ru.md)) и namespace модуля.

```bash
kubectl config use-context kind-learn
kubectl create namespace learn-07
```

```bash
kubectl -n learn-07 create configmap app-config --from-literal=MODE=prod --from-literal=TIMEOUT=30
kubectl -n learn-07 create secret generic db --from-literal=username=admin --from-literal=password='S3cr3t!'
```

```yaml
env:
  - name: APP_MODE
    valueFrom: {configMapKeyRef: {name: app-config, key: MODE}}
  - name: DB_PASSWORD
    valueFrom: {secretKeyRef: {name: db, key: password}}
```

```text
$ kubectl -n learn-07 exec app -- env | grep -E "^(APP_MODE|DB_PASSWORD)="
APP_MODE=prod
DB_PASSWORD=S3cr3t!
```

## Когда применять, а когда нет

- ✅ Любые настройки окружения: адреса сервисов, уровень логирования, флаги, конфигурационные файлы.
- ✅ Secret — для паролей, токенов и ключей (с RBAC и, желательно, шифрованием etcd).
- ❌ Не храните секреты в образе, в Git в открытом виде или в ConfigMap.
- ❌ Не рассчитывайте, что Secret «защищён» сам по себе: base64 легко декодируется.
- ❌ Для больших файлов (больше 1 МиБ) нужны тома и хранилища (модуль 08), а не ConfigMap.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | создание ConfigMap и Secret, base64, подключение через `env`, `envFrom` и тома |
| [2. Продвинутая теория](advanced.ru.md) | обновление значений, `subPath`, `immutable`, отсутствующие ссылки, права файлов, типы Secret, перезапуск при изменении |
| [3. Экспертная теория](expert.ru.md) | хранение Secret в etcd, шифрование, RBAC, справочник типов и полей, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) с решениями |
| [5. Запускаемые примеры](code/examples/) | ConfigMap и Secret из разных источников, подключение к поду, обновление значений, immutable, отсутствующие ссылки, права файлов, типы Secret и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | `bats tests` в папке `code/`: kubeconform и проверка в кластере kind |

## Связанные материалы

- Пререквизиты: [04 · Pod](../04-pods/overview.ru.md), [05 · Deployment и ReplicaSet](../05-deployments/overview.ru.md)
- Дальше: [08 · Хранилище](../08-storage/overview.ru.md)
- В других треках: [DI, конфигурация и логирование в C#](../../../csharp/modules/13-di-config-logging/overview.ru.md) — как приложение читает переменные окружения и файлы конфигурации
- Версии конфигурации через генераторы: [14 · Kustomize](../14-kustomize/overview.ru.md); значения в чартах: [13 · Helm](../13-helm/overview.ru.md)
- Безопасность подов и сети: [17 · Безопасность](../17-security/overview.ru.md)
- GitOps и Argo CD: [20 · GitOps](../20-gitops/overview.ru.md)
- Диагностика: [21 · Диагностика](../21-troubleshooting/overview.ru.md)
- Docker: [Docker · 10 Конфигурация во время выполнения](../../../docker/modules/10-runtime-configuration/overview.ru.md)
- Секреты в конвейере: [CI/CD · 06 Секреты и окружения](../../../cicd/modules/06-secrets-and-environments/overview.ru.md)
- [Веб-приложение с БД](../../recipes/deploy-web-app-with-db/overview.ru.md)
- [HTTPS через cert-manager](../../recipes/tls-with-cert-manager/overview.ru.md)
- [Облака: секреты и конфигурация](../../../cloud/modules/11-secrets-and-configuration/overview.ru.md)
- Безопасность приложений: [Секреты и конфигурация](../../../application-security/modules/09-secrets-and-configuration/overview.ru.md)
