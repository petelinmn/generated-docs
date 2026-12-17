---
title: "05 · Кластер кеша: StatefulSet и хранилище"
lang: ru
track: kubernetes
kind: code-review
doc: task
slug: 05-cache-store-statefulset
part: 2
tags: [code-review]
versions: "Kubernetes 1.34 manifests (kubeconform, PyYAML); nothing is applied to a cluster"
status: draft
updated: 2026-12-16
---


# 05 · Кластер кеша: StatefulSet и хранилище 🟡

🌐 **Русский** · [English](05-cache-store-statefulset.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Кеш `cache-store` с сохранением на диск: три пода, у каждого свой том, данные переживают пересоздание пода.

Требования:

- Три реплики, у каждой собственный том на `5Gi` с доступом `ReadWriteOnce`, монтируется в `/data`.
- Поды различимы по стабильным DNS-именам вида `cache-store-0.cache-store`: для этого нужен headless Service с тем же именем.
- При обновлении образа поды заменяются по одному, начиная с последнего, без ручных действий.
- При остановке пода кеш успевает сбросить данные на диск (до 30 секунд).

## Код

`manifest.yaml`:

```yaml
apiVersion: v1
kind: Service
metadata:
  name: cache-store
spec:
  selector:
    app: cache-store
  ports:
    - name: redis
      port: 6379
---
apiVersion: apps/v1
kind: StatefulSet
metadata:
  name: cache-store
spec:
  serviceName: cache-store-svc
  replicas: 3
  selector:
    matchLabels:
      app: cache-store
  updateStrategy:
    type: OnDelete
  template:
    metadata:
      labels:
        app: cache-store
    spec:
      terminationGracePeriodSeconds: 0
      containers:
        - name: cache
          image: registry.example.com/cache:7.4.1
          ports:
            - containerPort: 6379
          volumeMounts:
            - name: data
              mountPath: /data
  volumeClaimTemplates:
    - metadata:
        name: data
      spec:
        accessModes: ["ReadWriteMany"]
        resources:
          requests:
            storage: 5Gi
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 2 блокера и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 2 · блокер · Service не headless**

Без `clusterIP: None` Service получает виртуальный IP и балансирует запросы случайно, а DNS-записей отдельных подов `cache-store-0.cache-store` не появляется: узлы кеша не могут обращаться друг к другу по именам. Манифест при этом валиден, и ошибка видна только по `nslookup` из пода. У StatefulSet управляющий Service должен быть headless.

**Комментарий к PR:** «Блокер: сделай Service headless (`clusterIP: None`)»

</details>

<details><summary>Проблема 2</summary>

**Строка 17 · блокер · `serviceName` ссылается на несуществующий Service**

StatefulSet строит DNS-имена подов по `serviceName`, а Service с именем `cache-store-svc` нет. API ссылку не проверяет, поды стартуют, но имён вида `cache-store-0.cache-store-svc` в DNS нет. Значение должно совпадать с именем headless Service, то есть `cache-store`.

**Комментарий к PR:** «Поставь `serviceName: cache-store`»

</details>

<details><summary>Проблема 3</summary>

**Строка 23 · важно · обновление `OnDelete` не раскатывается само**

С `OnDelete` смена образа в манифесте ничего не делает: старые поды работают, пока их не удалят руками. Это противоречит требованию автоматической замены по одному подов, начиная с последнего. Нужна стратегия `RollingUpdate` (она и по умолчанию), порядок от старшего номера к младшему задаёт сам контроллер.

**Комментарий к PR:** «Поставь `RollingUpdate`»

</details>

<details><summary>Проблема 4</summary>

**Строка 29 · важно · нулевой срок на остановку**

При `terminationGracePeriodSeconds: 0` контейнер убивают сразу, без `SIGTERM` и времени на сохранение: последние записи кеша теряются, а на диске могут остаться битые файлы. Требование — до 30 секунд на сброс данных; это же значение по умолчанию, поле можно и не указывать.

**Комментарий к PR:** «Задай `terminationGracePeriodSeconds: 30`»

</details>

<details><summary>Проблема 5</summary>

**Строка 42 · важно · том `ReadWriteMany` вместо `ReadWriteOnce`**

Требование — свой том для каждого пода с доступом `ReadWriteOnce`. Большинство классов блочного хранилища `ReadWriteMany` не поддерживают, и PVC остаётся в `Pending` вместе с подом; там, где поддерживают, один том можно смонтировать на нескольких узлах, что для данных одного узла кеша не нужно и опасно.

**Комментарий к PR:** «Нужен `ReadWriteOnce`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 38.** В шаблоне тома не указан `storageClassName`, и это похоже на пропуск. Но тогда используется класс по умолчанию кластера, что для такого требования как раз нужно: класс зависит от окружения и не должен быть зашит в общий манифест.

</details>

<details><summary>Замечания вне счёта</summary>

Стоит добавить пробы и `PodDisruptionBudget`, а при удалении StatefulSet тома остаются: за этим следит `persistentVolumeClaimRetentionPolicy` (по умолчанию тома сохраняются).

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/cache-store-statefulset/manifest.yaml](code/fixed/cache-store-statefulset/manifest.yaml), [code/tests/cache-store-statefulset.bats](code/tests/cache-store-statefulset.bats).

```bash
cd tracks/kubernetes/code-review/code
bats tests/cache-store-statefulset.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Хранилище](../modules/08-storage/overview.ru.md)
- [Другие workload-ы: StatefulSet, DaemonSet, Job, CronJob](../modules/12-workloads/overview.ru.md)
- [Service и сеть](../modules/06-services/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Kubernetes: StatefulSets](https://kubernetes.io/docs/concepts/workloads/controllers/statefulset/)
- [Kubernetes: Headless Services](https://kubernetes.io/docs/concepts/services-networking/service/#headless-services)
- [Kubernetes: Persistent Volumes (access modes)](https://kubernetes.io/docs/concepts/storage/persistent-volumes/#access-modes)
- [Kubernetes: Pod lifecycle (termination)](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)

</details>
