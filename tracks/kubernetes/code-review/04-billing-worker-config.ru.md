---
title: "04 · Конфигурация и пароль для billing-worker"
lang: ru
track: kubernetes
kind: code-review
doc: task
slug: 04-billing-worker-config
part: 1
tags: [code-review]
versions: "Kubernetes 1.34 manifests (kubeconform, PyYAML); nothing is applied to a cluster"
status: draft
updated: 2026-12-16
---


# 04 · Конфигурация и пароль для billing-worker 🟢

🌐 **Русский** · [English](04-billing-worker-config.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Фоновый обработчик платежей `billing-worker` версии `2.4.0`. Ему нужны два обычных параметра, `LOG_LEVEL` и `QUEUE_URL`, и пароль базы данных.

Требования:

- Обычные параметры лежат в ConfigMap `billing-config` и попадают в контейнер переменными окружения.
- Пароль базы — в Secret `billing-db`. **В репозитории пароля быть не должно**: Secret создаётся отдельно (вручную или внешней системой), манифест на него только ссылается.
- Пароль приложение читает из файла `/etc/billing/secret/password`, а не из переменной окружения: переменные видны в дампах и дочерних процессах.
- Файл пароля доступен для чтения только владельцу.

## Код

`manifest.yaml`:

```yaml
apiVersion: v1
kind: ConfigMap
metadata:
  name: billing-config
data:
  LOG_LEVEL: info
  QUEUE_URL: amqp://rabbitmq.shop.svc:5672
---
apiVersion: v1
kind: Secret
metadata:
  name: billing-db
type: Opaque
stringData:
  password: hunter2-prod
---
apiVersion: apps/v1
kind: Deployment
metadata:
  name: billing-worker
spec:
  replicas: 1
  selector:
    matchLabels:
      app: billing-worker
  template:
    metadata:
      labels:
        app: billing-worker
    spec:
      containers:
        - name: worker
          image: registry.example.com/billing-worker:2.4.0
          env:
            - name: LOG_LEVEL
              valueFrom:
                configMapKeyRef:
                  name: billing-config
                  key: LOGLEVEL
            - name: QUEUE_URL
              valueFrom:
                configMapKeyRef:
                  name: billing-config
                  key: QUEUE_URL
            - name: DB_PASSWORD
              valueFrom:
                secretKeyRef:
                  name: billing-db
                  key: password
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 15 · блокер · пароль в открытом виде в репозитории**

В `stringData` пароль лежит открытым текстом, и вместе с манифестом он попадает в git, в историю, в логи CI и в копии у всех, кто клонировал репозиторий. Base64 в `data` шифрованием не является, так что замена `stringData` на `data` ничего не меняет. По требованию Secret создаётся отдельно (`kubectl create secret`, внешняя система секретов, шифрование вроде SOPS или Sealed Secrets), а в манифесте остаётся только ссылка. Раз пароль уже попал в историю, его нужно сменить.

**Комментарий к PR:** «Блокер: убери Secret с паролем из репозитория и смени пароль»

</details>

<details><summary>Проблема 2</summary>

**Строка 33 · важно · нет тома с секретом и прав `0400`**

Файл пароля должен читаться только владельцем. У тома из Secret права по умолчанию `0644`: пароль читает любой процесс в контейнере и любой пользователь, получивший доступ к файловой системе. Нужны том `secret` с `defaultMode: 0400` и монтирование с `readOnly: true`; для запуска не от root добавляют ещё `fsGroup` или `runAsUser`, который совпадает с владельцем файла.

**Комментарий к PR:** «Добавь том `secret` с `defaultMode: 0400`»

</details>

<details><summary>Проблема 3</summary>

**Строка 39 · блокер · ключ ConfigMap записан с опечаткой**

В ConfigMap ключ называется `LOG_LEVEL`, а ссылка просит `LOGLEVEL`. Манифест проходит валидацию и применяется, но под застревает в состоянии `CreateContainerConfigError` с событием `couldn't find key LOGLEVEL in ConfigMap`. Проверяй `kubectl describe pod` после применения; чтобы под стартовал и без ключа, у ссылки есть `optional: true`, но тут ключ обязателен.

**Комментарий к PR:** «Исправь ключ на `LOG_LEVEL`»

</details>

<details><summary>Проблема 4</summary>

**Строка 45 · важно · пароль передан переменной окружения**

Требование — читать пароль из файла. Переменная окружения видна через `/proc/<pid>/environ`, попадает в дампы падений, наследуется всеми дочерними процессами и часто печатается в логах при выводе окружения. Secret монтируют томом и передают приложению только путь к файлу (`DB_PASSWORD_FILE`).

**Комментарий к PR:** «Монтируй Secret файлом и передай путь»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 7.** URL очереди в ConfigMap выглядит подозрительно, но в нём нет ни логина, ни пароля, только адрес внутри кластера. Это обычный параметр, ему место в ConfigMap. Секретом он стал бы, если бы содержал `user:password@`.

</details>

<details><summary>Замечания вне счёта</summary>

Приложение не узнает об изменении ConfigMap, пока под не перезапустят: переменные окружения читаются один раз при старте. Для автоматической перекатки используют хеш конфигурации в аннотации шаблона пода (Helm, Kustomize `configMapGenerator`).

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/billing-worker-config/manifest.yaml](code/fixed/billing-worker-config/manifest.yaml), [code/tests/billing-worker-config.bats](code/tests/billing-worker-config.bats).

```bash
cd tracks/kubernetes/code-review/code
bats tests/billing-worker-config.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [ConfigMap и Secret](../modules/07-config-and-secrets/overview.ru.md)
- [Безопасность подов и сети](../modules/17-security/overview.ru.md)
- [Deployment и ReplicaSet](../modules/05-deployments/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Kubernetes: ConfigMaps](https://kubernetes.io/docs/concepts/configuration/configmap/)
- [Kubernetes: Secrets](https://kubernetes.io/docs/concepts/configuration/secret/)
- [Kubernetes: Good practices for Secrets](https://kubernetes.io/docs/concepts/security/secrets-good-practices/)
- [Kubernetes: Distribute credentials using Secrets](https://kubernetes.io/docs/tasks/inject-data-application/distribute-credentials-secure/)

</details>
