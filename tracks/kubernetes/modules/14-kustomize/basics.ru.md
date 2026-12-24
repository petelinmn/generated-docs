---
title: "Kustomize: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 14-kustomize
part: 2
tags: [kustomize, overlay, base, namespace, name-prefix, images, replicas]
versions: "Kustomize 5.8.1 (в составе kubectl 1.36.1), Kubernetes 1.37.0 (kind v0.34)"
status: draft
updated: 2026-11-23
---

# Kustomize: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · Deployment](../05-deployments/overview.ru.md), [03 · kubectl](../03-local-cluster-and-kubectl/overview.ru.md) · **Время:** ~2 ч

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Все примеры выполнены в kind (Kubernetes 1.37.0) командами `kubectl kustomize` и `kubectl apply -k` (Kustomize 5.8.1 в составе kubectl 1.36.1). Отдельно устанавливать ничего не нужно.

## О чём этот модуль

[Helm](../13-helm/basics.ru.md) решает задачу разных сред шаблонами. Kustomize решает её иначе: исходные манифесты остаются обычным YAML, а различия сред накладываются поверх как преобразования. Инструмент встроен в `kubectl`, поэтому ничего дополнительно ставить не нужно.

К концу модуля читатель умеет:

- организовать каталог из базы (base) и наложений (overlays);
- менять namespace, префикс имён, число реплик и тег образа без правки базы;
- генерировать ConfigMap и понимать, зачем в имени появляется хеш;
- проверять результат командой `kubectl kustomize` до применения.

## Зачем это нужно

Один сервис разворачивается в dev и prod: в prod больше реплик, свежий образ, лимиты и другая конфигурация. Копировать манифесты опасно: правки приходится вносить везде. Kustomize хранит общую часть один раз (**base**) и описывает различия окружений отдельно (**overlays**), оставляя исходные файлы обычным YAML.

## Структура

```text
app/
├── base/
│   ├── deployment.yaml
│   ├── service.yaml
│   └── kustomization.yaml
└── overlays/
    ├── dev/kustomization.yaml
    └── prod/
        ├── kustomization.yaml
        └── resources-patch.yaml
```

`base/kustomization.yaml` просто перечисляет файлы:

```yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
resources:
  - deployment.yaml
  - service.yaml
```

`base/deployment.yaml` — обычный Deployment (`web`, `nginx:1.28`, 1 реплика), `service.yaml` — Service на тот же `app: web`.

## Overlay

Overlay подключает base через `resources` и добавляет преобразования. Для dev:

```yaml
# overlays/dev/kustomization.yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: learn-14-dev
namePrefix: dev-
labels:
  - pairs: {env: dev}
    includeSelectors: true
resources:
  - ../../base
```

```text
$ kubectl kustomize overlays/dev
apiVersion: v1
kind: Service
metadata:
  labels:
    env: dev
  name: dev-web
  namespace: learn-14-dev
spec:
  ports:
  - port: 80
  selector:
    app: web
    env: dev
---
apiVersion: apps/v1
kind: Deployment
metadata:
  labels:
    env: dev
  name: dev-web
  namespace: learn-14-dev
spec:
  replicas: 1
  selector:
    matchLabels:
      app: web
      env: dev
…
```

Результат: имена с префиксом `dev-`, namespace подставлен, метка `env: dev` добавлена и в `selector` (из-за `includeSelectors: true`). Исходные файлы base не изменились.

Для prod меняем реплики и образ:

```yaml
# overlays/prod/kustomization.yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: learn-14-prod
namePrefix: prod-
labels:
  - pairs: {env: prod}
resources:
  - ../../base
replicas:
  - name: web
    count: 3
images:
  - name: nginx
    newTag: "1.29"
```

```text
$ kubectl kustomize overlays/prod | grep -E "replicas|image:"
  replicas: 3
      - image: nginx:1.29
```

Здесь `labels` без `includeSelectors`: метка `env: prod` попала на объекты, но не в селекторы (в Service `selector` остался `app: web`).

## Применение

Команды те же, что для обычных манифестов, но с флагом `-k` и папкой:

```text
$ kubectl apply -k overlays/prod
configmap/prod-app-config-dfk4bdbtkk created
service/prod-web created
deployment.apps/prod-web created
$ kubectl get -k overlays/prod
NAME                                   DATA   AGE
configmap/prod-app-config-47668c6k28   1      35s
…
$ kubectl delete -k overlays/prod
configmap "prod-app-config-47668c6k28" deleted from learn-14-prod namespace
service "prod-web" deleted from learn-14-prod namespace
deployment.apps "prod-web" deleted from learn-14-prod namespace
```

Namespace из overlay должен существовать заранее: Kustomize его не создаёт.

```text
$ kubectl apply -k overlays/nons          # namespace: learn-14-missing
Error from server (NotFound): error when creating "overlays/nons": namespaces "learn-14-missing" not found
```

Чтобы namespace создавался вместе с приложением, добавьте манифест Namespace в `resources`.

## Основные трансформеры

| Поле | Что делает |
|---|---|
| `namespace` | выставляет namespace всем объектам |
| `namePrefix`, `nameSuffix` | добавляет префикс или суффикс к именам и обновляет ссылки |
| `labels` | добавляет метки (с `includeSelectors: true` — и в селекторы) |
| `images` | меняет образ (`newName`, `newTag`) по имени |
| `replicas` | задаёт число реплик по имени ресурса |
| `patches` | правит поля (подробнее в [продвинутой теории](advanced.ru.md#патчи)) |
| `configMapGenerator`, `secretGenerator` | создают ConfigMap и Secret |

## Сценарий: полный каталог и изменение конфигурации

Полный каталог примера. `base/deployment.yaml` читает переменные из ConfigMap `app-config`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  replicas: 1
  selector: {matchLabels: {app: web}}
  template:
    metadata: {labels: {app: web}}
    spec:
      containers:
        - name: web
          image: nginx:1.28
          imagePullPolicy: IfNotPresent
          envFrom:
            - configMapRef: {name: app-config}
```

`base/service.yaml`:

```yaml
apiVersion: v1
kind: Service
metadata: {name: web}
spec:
  selector: {app: web}
  ports: [{port: 80}]
```

`base/kustomization.yaml` перечисляет файлы и генерирует ConfigMap из литерала:

```yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
resources: [deployment.yaml, service.yaml]
configMapGenerator:
  - name: app-config
    literals: [LOG_LEVEL=info]
```

`overlays/prod/kustomization.yaml` ставит namespace и префикс, задаёт 2 реплики, новый тег образа и переопределяет значение в сгенерированном ConfigMap (`behavior: merge`):

```yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: learn-14
namePrefix: prod-
resources: [../../base]
replicas:
  - {name: web, count: 2}
images:
  - {name: nginx, newTag: "1.29"}
configMapGenerator:
  - name: app-config
    behavior: merge
    literals: [LOG_LEVEL=warn]
```

Просмотр результата, применение, затем смена `LOG_LEVEL=warn` на `error` в файле и повторное применение (вывод `kubectl kustomize` отфильтрован `grep`):

```text
$ kubectl kustomize overlays/prod | grep -E "name:|replicas|image:|LOG_LEVEL|configMapRef"
  LOG_LEVEL: warn
  name: prod-app-config-dfk4bdbtkk
  name: prod-web
  name: prod-web
  replicas: 2
        - configMapRef:
            name: prod-app-config-dfk4bdbtkk
        image: nginx:1.29
        name: web
$ kubectl apply -k overlays/prod
configmap/prod-app-config-dfk4bdbtkk created
service/prod-web created
deployment.apps/prod-web created
$ kubectl -n learn-14 get deploy
NAME       READY   UP-TO-DATE   AVAILABLE   AGE
prod-web   2/2     2            2           12s
$ sed -i 's/LOG_LEVEL=warn/LOG_LEVEL=error/' overlays/prod/kustomization.yaml
$ kubectl apply -k overlays/prod
configmap/prod-app-config-68d5cgcdf4 created
service/prod-web unchanged
deployment.apps/prod-web configured
$ kubectl -n learn-14 get cm,rs
NAME                                   DATA   AGE
configmap/prod-app-config-68d5cgcdf4   1      12s
configmap/prod-app-config-dfk4bdbtkk   1      25s

NAME                                  DESIRED   CURRENT   READY   AGE
replicaset.apps/prod-web-57cd97d57f   0         0         0       25s
replicaset.apps/prod-web-5d57445d84   2         2         2       12s
```

(служебная строка `configmap/kube-root-ca.crt`, которая есть в каждом namespace, из вывода опущена.)

### Разбор

- В итоговом манифесте у ConfigMap появилось имя с суффиксом (`prod-app-config-dfk4bdbtkk`): это хеш содержимого. Kustomize сам подставил то же имя в `configMapRef` Deployment'а, поэтому ссылка остаётся рабочей, хотя имя изменилось.
- Приоритет значений: база задала `info`, наложение переопределило на `warn` (`behavior: merge`), и в результат попало `warn`.
- После смены значения на `error` хеш стал другим (`68d5cgcdf4`), поэтому появился **новый** ConfigMap, а Deployment ссылается на него. Ссылка в шаблоне Pod'а изменилась, поэтому создан новый ReplicaSet (`5d57445d84`, 2 Pod'а), а старый масштабирован до 0. Это даёт перекат при смене конфигурации. С обычным ConfigMap без хеша переменные окружения в запущенных Pod'ах не обновились бы ([модуль 07](../07-config-and-secrets/basics.ru.md)).
- Старый ConfigMap `…dfk4bdbtkk` остался в кластере: `apply -k` без `--prune` ничего не удаляет. Такие остатки чистят вручную или включают `--prune` с меткой.
- Namespace пришлось создать заранее: Kustomize его не создаёт.

## Как Kustomize собирает результат

Kustomize работает как конвейер. Он читает `kustomization.yaml`, загружает перечисленные в `resources` файлы и каталоги (каталог должен содержать свой `kustomization.yaml`, поэтому наложение подключает базу как `../../base`), затем последовательно применяет преобразования и печатает итоговые манифесты. Исходные файлы при этом не изменяются: результат существует только в выводе. Поэтому `kubectl kustomize` безопасен и годится для проверки в CI, а `kubectl diff -k` показывает разницу с кластером.

Из этой модели следуют два правила. Во-первых, различия среды должны выражаться преобразованиями, а не копиями файлов: если наложение содержит копию Deployment'а целиком, исчезает смысл базы, потому что исправление придётся вносить в каждую копию. Во-вторых, всё, что Kustomize переименовывает (префикс, суффикс, хеш генератора), он сам обновляет в ссылках внутри набора: в `configMapRef`, `secretKeyRef` и `serviceName`. Ссылки на объекты вне набора он не знает, и их нужно писать с учётом префикса вручную.

Типичная структура репозитория: каталог `base/` с общим описанием сервиса и каталог `overlays/` с подкаталогами `dev`, `staging`, `prod`. Наложения тонкие: от нескольких строк до одного-двух файлов с правками. Если наложение разрастается, это сигнал, что часть различий стоит вынести в базу или оформить как компонент ([продвинутая теория](advanced.ru.md)).

## Что проверять при сбое

Если после `kubectl apply -k` приложение ведёт себя не так, как ожидалось, порядок действий такой. Сначала выполняют `kubectl kustomize <каталог>` и читают итоговый YAML: namespace, имена, метки и образ в нём уже окончательные, и расхождение с ожиданием видно сразу. Затем сравнивают с кластером через `kubectl diff -k <каталог>`. Если Deployment не перекатился после смены конфигурации, проверяют, что ConfigMap создан генератором (в имени есть хеш): обычный файл в `resources` хеша не получает, и Pod'ы его изменений не заметят. Если Service не находит Pod'ы, смотрят на селекторы: параметр `includeSelectors` у `labels` добавляет метку и в селекторы, и такой Service перестаёт совпадать с Pod'ами, которым метка не досталась ([модуль 06](../06-services/basics.ru.md)).

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| свои манифесты в нескольких средах | Kustomize | обычный YAML, различия отдельно |
| значения, циклы и условия, пакет для других | Helm ([модуль 13](../13-helm/basics.ru.md)) | язык шаблонов и репозитории charts |
| править чужой chart или манифест | Kustomize поверх вывода `helm template` | не нужно форкать |
| перекат при смене конфигурации | `configMapGenerator` | хеш в имени |
| одна среда, один раз | `kubectl apply -f` | достаточно |

Сравнение с Helm: у Kustomize нет языка шаблонов, нет понятия release и истории отката, зато исходные файлы остаются валидным YAML и проверяются обычными инструментами. Helm удобнее как способ распространения пакета, Kustomize — как способ настройки собственных манифестов, и вместе их используют часто. Для переноса между средами в CI/CD обе схемы вписываются в GitOps ([модуль 20](../20-gitops/basics.ru.md)).

## Попробуйте сами

1. Добавьте в наложение `nameSuffix: -v1`. Как изменится имя ConfigMap в `configMapRef`?
2. Уберите `behavior: merge` из `configMapGenerator` наложения. Что сообщит `kubectl kustomize`?
3. Замените в `images` `newTag` на `newName: busybox`. Какой образ окажется в Deployment?

<details>
<summary>Ответы</summary>

1. Суффикс ставится перед хешем: `prod-app-config-v1-dfk4bdbtkk`, и такое же имя оказывается в `configMapRef`.
2. Ошибку: `id … ConfigMap … Name:"app-config" exists; behavior must be merge or replace`. Генератор с тем же именем в наложении без `behavior` конфликтует с базовым.
3. `busybox:1.28`: `newName` меняет только имя, а тег остаётся прежним (`1.28` из базы), потому что `newTag` не задан.

</details>

## Ошибки новичка

- ❌ Копировать base в каждый overlay → ✅ в overlay только различия.
- ❌ Применять папку через `kubectl apply -f` → ✅ `kubectl apply -k`.
- ❌ Ждать, что namespace создастся сам → ✅ создать заранее или включить Namespace в `resources`.
- ❌ Использовать устаревшие `commonLabels` → ✅ `labels` (Kustomize предупреждает `'commonLabels' is deprecated`).
- ❌ Не смотреть результат перед применением → ✅ `kubectl kustomize` или `kubectl diff -k`.

## Итоги

- Kustomize хранит базу и наложения как обычный YAML и накладывает различия сред преобразованиями.
- Встроенные преобразования меняют namespace, имена, метки, образы и число реплик.
- `configMapGenerator` добавляет хеш в имя, и смена конфигурации вызывает перекат Deployment'а.
- Результат проверяют `kubectl kustomize` до `kubectl apply -k`.
- Старые сгенерированные объекты и namespace Kustomize сам не удаляет и не создаёт.

**Дальше:** манифесты описаны, но их по-прежнему применяют вручную. [Модуль 15](../15-autoscaling/basics.ru.md) начинает тему эксплуатации с автомасштабирования.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — патчи, генераторы, replacements, компоненты
- Предыдущий модуль: [13 · Helm](../13-helm/overview.ru.md)
- Deployment и образы: [05 · Deployment](../05-deployments/overview.ru.md)
- Конфигурация: [07 · ConfigMap и Secret](../07-config-and-secrets/overview.ru.md)

## Источники

- [Kubernetes: Declarative Management using Kustomize](https://kubernetes.io/docs/tasks/manage-kubernetes-objects/kustomization/)
- [Kustomize: kustomization.yaml reference](https://kubectl.docs.kubernetes.io/references/kustomize/kustomization/)
- [Kustomize: labels](https://kubectl.docs.kubernetes.io/references/kustomize/kustomization/labels/)
- [Kustomize: images](https://kubectl.docs.kubernetes.io/references/kustomize/kustomization/images/)
- [Kustomize: replicas](https://kubectl.docs.kubernetes.io/references/kustomize/kustomization/replicas/)
