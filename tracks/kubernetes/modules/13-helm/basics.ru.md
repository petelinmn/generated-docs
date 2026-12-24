---
title: "Helm: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 13-helm
part: 2
tags: [helm, chart, values, release, templates]
versions: "Helm 4.3, Kubernetes 1.37.0 (kind v0.34)"
status: draft
updated: 2026-11-23
---

# Helm: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · Deployment](../05-deployments/overview.ru.md), [06 · Service](../06-services/overview.ru.md) · **Время:** ~3 ч

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Все примеры выполнены в kind (Kubernetes 1.37.0) с Helm 4.3, namespace `learn-13`. Helm — отдельная программа, не часть kubectl; установка: [документация](https://helm.sh/docs/intro/install/).

## О чём этот модуль

После модулей 05–12 сервис состоит из десятков манифестов: Deployment, Service, ConfigMap, Secret, Ingress. Для каждой среды их приходится копировать и править вручную. Модуль показывает Helm — менеджер пакетов Kubernetes, который описывает сервис один раз шаблонами и запоминает историю установок.

К концу модуля читатель умеет:

- объяснить понятия chart (пакет), release (установка пакета) и values (параметры);
- написать минимальный chart и посмотреть результат подстановки без установки;
- установить, обновить и откатить release;
- добиться автоматического отката неудачного обновления и понимать, что при этом остаётся в истории.

## Зачем это нужно

Один и тот же сервис живёт в разных окружениях: меняются число реплик, образ, ресурсы. Копировать манифесты и править вручную неудобно и опасно. Helm описывает сервис один раз шаблонами и подставляет параметры при установке; кроме того, помнит историю установок и умеет откатывать.

## Структура чарта

Минимальный чарт `mini`:

```text
mini/
├── Chart.yaml            метаданные чарта
├── values.yaml           значения по умолчанию
└── templates/
    ├── _helpers.tpl      именованные шаблоны (не создаёт манифест)
    ├── deployment.yaml
    ├── service.yaml
    ├── NOTES.txt         текст после установки
    └── tests/test.yaml   тест релиза
```

`Chart.yaml`:

```yaml
apiVersion: v2
name: mini
description: Minimal web chart
type: application
version: 0.1.0        # версия чарта
appVersion: "1.29"    # версия приложения (справочно)
```

`values.yaml`:

```yaml
replicaCount: 2
image:
  repository: nginx
  tag: ""
  pullPolicy: IfNotPresent
service:
  type: ClusterIP
  port: 80
env: {}
resources: {}
```

Команда `helm create <имя>` создаёт заготовку чарта с типовыми шаблонами (Deployment, Service, ServiceAccount, Ingress, HPA, HTTPRoute, тест).

## Шаблоны

Файлы в `templates/` — шаблоны Go template. Действия записываются в `{{ … }}`:

```yaml
# templates/deployment.yaml (фрагмент)
spec:
  replicas: {{ .Values.replicaCount }}
  template:
    spec:
      containers:
        - name: web
          image: "{{ .Values.image.repository }}:{{ .Values.image.tag | default .Chart.AppVersion }}"
          {{- with .Values.env }}
          env:
            {{- range $k, $v := . }}
            - name: {{ $k }}
              value: {{ $v | quote }}
            {{- end }}
          {{- end }}
```

Основное:

| Конструкция | Смысл |
|---|---|
| `.Values.x` | значение из `values.yaml`, `-f` и `--set` |
| `.Release.Name`, `.Release.Namespace` | имя релиза и namespace |
| `.Chart.Name`, `.Chart.AppVersion` | поля `Chart.yaml` |
| `\| default X` | значение по умолчанию, если пусто |
| `\| quote` | обернуть в кавычки |
| `with`, `range`, `if` | область, цикл, условие |
| `include "имя" .` | вызвать именованный шаблон из `_helpers.tpl` |
| `nindent N` | перенос строки и отступ в N пробелов |
| `toYaml` | превратить структуру в YAML |
| `{{-` и `-}}` | убрать пробелы и переносы слева или справа |

Именованный шаблон в `_helpers.tpl`:

```yaml
{{- define "mini.fullname" -}}
{{- printf "%s-%s" .Release.Name .Chart.Name | trunc 63 | trimSuffix "-" -}}
{{- end -}}
```

## Посмотреть результат без установки

`helm template` рисует манифесты локально, без кластера; `helm lint` проверяет чарт:

```text
$ helm lint mini
==> Linting mini
[INFO] Chart.yaml: icon is recommended
1 chart(s) linted, 0 chart(s) failed
$ helm template rel mini --set env.A=1 --set resources.limits.cpu=100m
---
# Source: mini/templates/service.yaml
apiVersion: v1
kind: Service
metadata:
  name: rel-mini
…
          image: "nginx:1.29"
          env:
            - name: A
              value: "1"
          resources:
            limits:
              cpu: 100m
```

Образ взят из `appVersion` (`1.29`), так как `image.tag` пуст; имя ресурса — `<релиз>-<чарт>`.

## Жизненный цикл релиза

```text
$ helm install web mini -n learn-13 --wait --timeout 90s
NAME: web
STATUS: deployed
REVISION: 1
NOTES:
Release web installed in learn-13.
Service: web-mini:80
$ helm list -n learn-13
NAME  NAMESPACE  REVISION  STATUS    CHART       APP VERSION
web   learn-13   1         deployed  mini-0.1.0  1.29
$ helm upgrade web mini -n learn-13 --set replicaCount=3 --set image.tag=1.28 --wait
Release "web" has been upgraded. Happy Helming!
$ helm history web -n learn-13
1  superseded  mini-0.1.0  1.29  Install complete
2  deployed    mini-0.1.0  1.29  Upgrade complete
$ helm rollback web 1 -n learn-13 --wait
Rollback was a success! Happy Helming!
$ helm history web -n learn-13
1  superseded  Install complete
2  superseded  Upgrade complete
3  deployed    Rollback to 1
$ kubectl -n learn-13 get deploy web-mini -o jsonpath='{.spec.replicas} {.spec.template.spec.containers[0].image}'
2 nginx:1.29
```

Откат создаёт **новую** ревизию (3), а не стирает вторую. Что реально передано:

```text
$ helm get values web -n learn-13          # только заданное пользователем
USER-SUPPLIED VALUES:
image:
  tag: "1.28"
replicaCount: 3
$ helm get values web -n learn-13 -a       # итоговые значения
COMPUTED VALUES:
env: {}
image:
  pullPolicy: IfNotPresent
  repository: nginx
  tag: "1.28"
…
```

Удаление: `helm uninstall web -n learn-13` убирает объекты релиза и его историю (с `--keep-history` история остаётся со статусом `uninstalled`).

## Тест релиза

Pod с аннотацией `"helm.sh/hook": test` запускается командой `helm test`:

```text
$ helm test web -n learn-13
NAME: web
STATUS: deployed
REVISION: 3
TEST SUITE:     web-mini-test
Phase:          Succeeded
```

## Сценарий: окружение prod и неудачное обновление

Chart `shop` состоит из четырёх файлов: описания `Chart.yaml`, значений по умолчанию `values.yaml`, шаблона `templates/deployment.yaml` и файла значений для боевой среды `prod.yaml`. Среды различаются только значениями.

`Chart.yaml`:

```yaml
apiVersion: v2
name: shop
version: 0.1.0
appVersion: "1.29"
```

`values.yaml`:

```yaml
replicaCount: 1
image:
  repository: nginx
  tag: "1.29"
```

`templates/deployment.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: {{ .Release.Name }}-shop
spec:
  replicas: {{ .Values.replicaCount }}
  selector:
    matchLabels: {app: {{ .Release.Name }}-shop}
  template:
    metadata:
      labels: {app: {{ .Release.Name }}-shop}
    spec:
      containers:
        - name: web
          image: "{{ .Values.image.repository }}:{{ .Values.image.tag }}"
          imagePullPolicy: IfNotPresent
```

`prod.yaml`:

```yaml
replicaCount: 2
```

Установка с файлом значений, затем обновление на несуществующий тег образа с ожиданием готовности 25 секунд (`--wait --timeout 25s`), затем то же обновление с `--rollback-on-failure` (в Helm 3 флаг называется `--atomic`). Вывод сокращён:

```text
$ helm -n learn-13 install web shop -f shop/prod.yaml --wait --timeout 60s
NAME: web
STATUS: deployed
REVISION: 1
$ helm -n learn-13 upgrade web shop -f shop/prod.yaml --set image.tag=9.99.99 --wait --timeout 25s
Error: UPGRADE FAILED: resource not ready, name: web-shop, kind: Deployment, status: InProgress
context deadline exceeded
$ helm -n learn-13 history web
REVISION  STATUS    DESCRIPTION
1         deployed  Install complete
2         failed    Upgrade "web" failed: resource not ready, name: web-shop, kind: Deployment, status: InProgr...
$ kubectl -n learn-13 get pods
NAME                       READY   STATUS             RESTARTS   AGE
web-shop-67d7bd998-4jwx5   0/1     ImagePullBackOff   0          26s
web-shop-f84f4d667-dcbtz   1/1     Running            0          27s
web-shop-f84f4d667-vg8ww   1/1     Running            0          27s
$ helm -n learn-13 upgrade web shop -f shop/prod.yaml --set image.tag=9.99.99 --rollback-on-failure --wait --timeout 25s
Error: UPGRADE FAILED: release web failed, and has been rolled back due to rollback-on-failure being set: resource not ready, ...
$ helm -n learn-13 history web
REVISION  STATUS      DESCRIPTION
1         superseded  Install complete
2         failed      Upgrade "web" failed: resource not ready, ...
3         failed      Upgrade "web" failed: resource not ready, ...
4         deployed    Rollback to 1
$ kubectl -n learn-13 get deploy web-shop -o jsonpath='{.spec.replicas} {.spec.template.spec.containers[0].image}'
2 nginx:1.29
```

### Разбор

- `-f prod.yaml` переопределил `replicaCount: 1` из `values.yaml` значением 2, а `image.tag` остался из значений по умолчанию. Один chart обслуживает разные среды набором файлов значений; `--set` имеет приоритет над `-f`.
- Первое обновление не откатилось само: Helm дождался готовности 25 секунд, не дождался и объявил revision 2 `failed`. Но Kubernetes продолжал выкладку по правилам Deployment ([модуль 05](../05-deployments/basics.ru.md)): две старые реплики остались `Running`, новая зависла в `ImagePullBackOff`. Сервис не упал, но release остался в состоянии `failed`, а в кластере застрял полувыкаченный Deployment.
- С `--rollback-on-failure` Helm после таймаута сам выполнил откат: появилась revision 4 `Rollback to 1` со статусом `deployed`. Откат создаёт новую ревизию, а не стирает неудачные: в истории остаются 2 и 3.
- После отката Deployment вернулся к `nginx:1.29` с двумя репликами, то есть к значениям revision 1, включая `prod.yaml`: Helm хранит значения каждой ревизии.
- Диагностику неудачи начинают с `kubectl get pods` и `describe`, а не с Helm: он лишь сообщает, что ресурс не стал готовым.

## Как Helm собирает итоговый манифест

Результат установки получается в три шага. Сначала Helm объединяет значения: берёт `values.yaml` из chart'а, поверх него накладывает файлы `-f` (в порядке указания, последний побеждает), а поверх всего — `--set`. Затем подставляет итоговые значения в шаблоны, и получаются обычные манифесты Kubernetes, ровно те же, что можно написать вручную. Наконец, Helm отправляет их в API-сервер и записывает ревизию с использованными значениями в Secret'ы namespace. Из-за последнего шага откат возвращает не только манифесты, но и параметры, с которыми они были получены.

Из этой модели следуют практические правила. Значения по умолчанию в `values.yaml` должны давать работающую минимальную установку, а файлы сред (`prod.yaml`) содержат только отличия. Пароли и другие секреты не кладут в файлы значений в репозитории, ведь значения отображаются в `helm get values` и хранятся в Secret'е ревизии. Перед выкладкой полезно выполнить `helm lint` и `helm template`: первое ловит ошибки структуры chart'а, второе показывает итоговые манифесты, которые можно передать в kubeconform или сравнить с тем, что работает в кластере.

Helm не заменяет понимания самих манифестов: если шаблон сгенерировал неверный Deployment, ошибка проявится в Kubernetes, а не в Helm. Поэтому chart сначала отлаживают как обычные манифесты и только потом превращают в шаблон.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| один и тот же сервис в нескольких средах | Helm chart и файлы значений | шаблон один, различаются значения |
| установить стороннюю программу (ingress-контроллер, база) | готовый chart | версия, значения и откат из коробки |
| несколько простых манифестов для одной среды | `kubectl apply` | шаблоны не нужны |
| правки поверх чужих манифестов без шаблонов | Kustomize ([модуль 14](../14-kustomize/basics.ru.md)) | нет языка шаблонов |
| автоматическая выкладка из Git | Helm + GitOps ([модуль 20](../20-gitops/basics.ru.md)) | состояние описано в репозитории |

Сравнение: в Linux аналог — пакетный менеджер (`apt`, `dnf`): chart соответствует пакету, release — установленному пакету, а репозиторий charts — репозиторию пакетов ([Linux](../../../linux/overview.ru.md)). В отличие от пакетов ОС, Helm ставит объекты в кластер и хранит историю релиза в самом кластере (в Secret'ах).

## Попробуйте сами

1. Выполните `helm template web shop -f shop/prod.yaml` и найдите значение `replicas`. Нужен ли для этого кластер?
2. Переопределите число реплик через `--set replicaCount=3` вместе с `-f prod.yaml`. Какое значение победит?
3. Обновите release на тег `9.99.99` без `--wait`. Какой статус покажет `helm list` и почему?

<details>
<summary>Ответы</summary>

1. `replicas: 2`; кластер не нужен: `template` только подставляет значения и печатает манифесты.
2. 3: `--set` приоритетнее `-f`, а файл приоритетнее значений по умолчанию.
3. `deployed`: без ожидания Helm считает операцию успешной сразу после отправки манифестов, а проблема с образом проявится позже в Pod'ах.

</details>

## Ошибки новичка

- ❌ Править объекты релиза через `kubectl edit` → ✅ менять values или шаблоны и делать `helm upgrade`.
- ❌ Не указывать `--wait` и считать, что приложение готово → ✅ `--wait` ждёт готовности ресурсов.
- ❌ Забывать `-n` и ставить релиз не в тот namespace → ✅ всегда указывать namespace.
- ❌ Ждать, что `helm template` проверил кластерные ограничения → ✅ он только рисует YAML; для проверки на сервере — `--dry-run=server`.
- ❌ Путать `version` и `appVersion` → ✅ первая — версия чарта, вторая — справочная версия приложения.

## Итоги

- Chart — пакет шаблонов, release — его установка в кластер, values — параметры; одна ревизия хранит свои значения.
- `helm template` и `helm lint` проверяют результат без установки.
- Среды различают файлами значений (`-f`) и `--set`; приоритет у `--set`.
- Без `--wait` Helm не замечает проблем с запуском; с `--wait` неудача даёт release в состоянии `failed`.
- `--rollback-on-failure` автоматически откатывает неудачное обновление новой ревизией.

**Дальше:** Helm решает задачу шаблонами, но не всем они нравятся. [Модуль 14](../14-kustomize/basics.ru.md) показывает Kustomize — правку манифестов без языка шаблонов.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — приоритет values, откат неудачных обновлений, хуки, зависимости
- Предыдущий модуль: [12 · Другие workload-ы](../12-workloads/overview.ru.md)
- Конфигурация: [07 · ConfigMap и Secret](../07-config-and-secrets/overview.ru.md)
- Альтернатива без шаблонов: [14 · Kustomize](../14-kustomize/overview.ru.md)

## Источники

- [Helm: Using Helm](https://helm.sh/docs/intro/using_helm/)
- [Helm: Chart Template Guide](https://helm.sh/docs/chart_template_guide/)
- [Helm: Charts](https://helm.sh/docs/topics/charts/)
- [Helm: Chart Tests](https://helm.sh/docs/topics/chart_tests/)
- [Helm CLI: helm install](https://helm.sh/docs/helm/helm_install/)
