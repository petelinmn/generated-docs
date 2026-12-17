---
title: "01 · Deployment и Service для веб-приложения"
lang: ru
track: kubernetes
kind: code-review
doc: task
slug: 01-shop-web-deployment
part: 1
tags: [code-review]
versions: "Kubernetes 1.34 manifests (kubeconform, PyYAML); nothing is applied to a cluster"
status: draft
updated: 2026-12-16
---


# 01 · Deployment и Service для веб-приложения 🟢

🌐 **Русский** · [English](01-shop-web-deployment.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Манифест веб-приложения `shop-web`: контейнер слушает порт `8080`, наружу (внутри кластера) он должен быть доступен на порту `80` через Service. Версия приложения — `1.8.2`.

Требования:

- Service отправляет трафик на поды приложения.
- Образ закреплён на версии, не `latest`.
- У контейнера заданы запросы и лимиты ресурсов: планировщик знает, сколько нужно, а утечка памяти не съедает узел.
- Под получает трафик, только когда готов, и перезапускается, если завис.
- Процесс не работает от root, без лишних привилегий, с корневой ФС только для чтения.

## Код

`manifest.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: shop-web
spec:
  replicas: 2
  selector:
    matchLabels:
      app: shop-web
  template:
    metadata:
      labels:
        app: shop-web
    spec:
      containers:
        - name: web
          image: ghcr.io/example/shop-web:latest
          ports:
            - containerPort: 8080
---
apiVersion: v1
kind: Service
metadata:
  name: shop-web
spec:
  selector:
    app: shop
  ports:
    - port: 80
      targetPort: 8080
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 1 блокер и 4 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 16 · важно · нет `resources`**

Без запросов (`requests`) планировщик считает, что контейнеру нужно «ничего», и набивает узлы под завязку; без лимита памяти утечка одного пода приводит к нехватке памяти на узле и выселению соседей. Класс QoS получается `BestEffort`: такие поды выселяют первыми. Нужны `requests` (cpu и memory) и лимит памяти; лимит CPU спорен, потому что вызывает троттлинг.

**Комментарий к PR:** «Задай `requests` и лимит памяти»

</details>

<details><summary>Проблема 2</summary>

**Строка 17 · важно · образ с тегом `latest`**

С `latest` Kubernetes по умолчанию ставит `imagePullPolicy: Always`, и каждый новый под может получить другую версию: релиз неповторим, откат невозможен, а часть подов может работать на старой версии. Требование — версия `1.8.2`; для строгой неизменности — ещё и дайджест.

**Комментарий к PR:** «Укажи версию образа `1.8.2`»

</details>

<details><summary>Проблема 3</summary>

**Строка 18 · важно · нет `securityContext`**

По умолчанию контейнер может работать от root, повышать привилегии и писать в корневую ФС. Требование — наоборот. Нужны `runAsNonRoot: true`, `allowPrivilegeEscalation: false`, `readOnlyRootFilesystem: true` и `capabilities.drop: ["ALL"]`. Если приложению нужна запись во временные файлы, подключают `emptyDir`.

**Комментарий к PR:** «Добавь `securityContext`»

</details>

<details><summary>Проблема 4</summary>

**Строка 19 · важно · нет проб готовности и живости**

Без `readinessProbe` под попадает в Service сразу после старта контейнера, пока приложение ещё прогревается, и первые запросы падают; при обновлении старые поды уходят раньше, чем новые готовы. Без `livenessProbe` зависшее приложение не перезапускается. Пробы должны быть разными: готовность может зависеть от внешних систем, а живость — только от самого процесса.

**Комментарий к PR:** «Добавь `readinessProbe` и `livenessProbe`»

</details>

<details><summary>Проблема 5</summary>

**Строка 27 · блокер · селектор Service не совпадает с метками подов**

Service выбирает поды по меткам: `app: shop`, а у подов `app: shop-web`. Совпадения нет, у Service нет ни одного endpoint, и запросы к `shop-web:80` падают с отказом в соединении, хотя `kubectl get pods` показывает здоровые поды, а манифест проходит валидацию. Проверяй `kubectl get endpointslices` после применения: пустой список — признак этой ошибки.

**Комментарий к PR:** «Блокер: селектор Service должен совпадать с метками подов»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 30.** `port: 80` и `targetPort: 8080` — не опечатка: Service слушает `80`, а на под отправляет на `8080`, где слушает контейнер. Так и задумано по требованию.

</details>

<details><summary>Замечания вне счёта</summary>

Для двух реплик стоит добавить `PodDisruptionBudget` и `topologySpreadConstraints`; в этот PR это не входит.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/shop-web-deployment/manifest.yaml](code/fixed/shop-web-deployment/manifest.yaml), [code/tests/shop-web-deployment.bats](code/tests/shop-web-deployment.bats).

```bash
cd tracks/kubernetes/code-review/code
bats tests/shop-web-deployment.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Deployment и ReplicaSet](../modules/05-deployments/overview.ru.md)
- [Service и сеть](../modules/06-services/overview.ru.md)
- [Probes и ресурсы](../modules/11-probes-and-resources/overview.ru.md)
- [Безопасность подов и сети](../modules/17-security/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Kubernetes: Service](https://kubernetes.io/docs/concepts/services-networking/service/)
- [Kubernetes: Resource management for pods and containers](https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/)
- [Kubernetes: Probes](https://kubernetes.io/docs/tasks/configure-pod-container/configure-liveness-readiness-startup-probes/)
- [Kubernetes: Security context](https://kubernetes.io/docs/tasks/configure-pod-container/security-context/)
- [Kubernetes: Images (imagePullPolicy)](https://kubernetes.io/docs/concepts/containers/images/)

</details>
