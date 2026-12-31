---
title: "12 · Поставка и обновление: базовая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: basics
slug: 12-delivery
part: 3
tags: [kubernetes, operator, helm, kustomize, crd-versioning, release]
versions: "Go 1.27, Kubebuilder 4.16, Helm 4.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 12 · Поставка и обновление: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 08](../08-rbac-and-security/basics.ru.md), [модуль 11](../11-performance-and-ha/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Оператор всё ещё живёт на машине разработчика. Чтобы им пользовались другие, нужен образ, манифесты и понятный способ обновления. К концу модуля читатель умеет:

- собрать образ и файл установки;
- выпустить чарт Helm;
- обновить CRD, не потеряв объекты пользователей.

## Модель: франшиза

Сеть чайных лавок продаёт франшизу. Партнёр получает коробку: оборудование (образ), инструкцию и пропуска (манифесты и права), бланк заказа (CRD). Оборудование заменить просто: привезли новое, увезли старое. С бланком сложнее: у партнёров лежат заполненные старые. Новый бланк обязан принимать их или кто-то должен их переписать.

```mermaid
flowchart LR
  C[code] --> I[image]
  M[markers] --> Y[manifests: CRD, RBAC, Deployment]
  I --> D[install.yaml or Helm chart]
  Y --> D
  D -->|1. CRD| K[cluster]
  D -->|2. operator| K
```

## Подготовка

Проект `teashop` после [модуля 07](../07-status-and-events/basics.ru.md), кластер для разработки, `kustomize` и [Helm](../../../kubernetes/modules/13-helm/basics.ru.md) 4. Команды выполняются в корне проекта.

## Образ

Go собирает программу в один файл, которому не нужны ни библиотеки, ни оболочка:

```bash
CGO_ENABLED=0 GOOS=linux GOARCH=amd64 go build -trimpath -ldflags="-s -w" -o bin/manager ./cmd
du -m bin/manager
```

```text
51	bin/manager
```

Первое число — размер в мегабайтах. `CGO_ENABLED=0` убирает зависимость от системных библиотек, `-s -w` — отладочные таблицы, `-trimpath` — пути вашей машины.

`Dockerfile` от Kubebuilder делает то же в первой стадии, а во второй кладёт файл в образ `distroless/static:nonroot`: там нет ни оболочки, ни пакетов, поэтому и уязвимостей почти нет. Соберите и опубликуйте:

```bash
make docker-build docker-push IMG=registry.example.com/teashop-operator:1.0.0
```

> ⚠️ Проверить: сборка образа не запускалась — для неё нужны Docker и свой реестр.

Тег — точная версия. С `latest` нельзя сказать, что работает в кластере, и нечем откатиться.

## Файл установки

Манифесты лежат в `config/` частями: CRD, права, Deployment. **Kustomize** собирает их в один файл ([модуль о Kustomize](../../../kubernetes/modules/14-kustomize/overview.ru.md)):

```bash
cd config/manager && kustomize edit set image controller=registry.example.com/teashop-operator:1.0.0 && cd ../..
kustomize build config/default > dist/install.yaml
grep '^kind:' dist/install.yaml | sort | uniq -c
grep 'teashop-operator' dist/install.yaml
```

```text
      6 kind: ClusterRole
      2 kind: ClusterRoleBinding
      1 kind: CustomResourceDefinition
      1 kind: Deployment
      1 kind: Namespace
      1 kind: Role
      1 kind: RoleBinding
      1 kind: Service
      1 kind: ServiceAccount
        image: registry.example.com/teashop-operator:1.0.0
```

То же делает `make build-installer IMG=…`. Десять ролей и привязок — не ошибка: права оператора, выбор лидера, доступ к метрикам и три роли для пользователей (`admin`, `editor`, `viewer`).

Установка — одна команда:

```bash
kubectl apply --server-side -f dist/install.yaml
kubectl get deployment -n teashop-system
```

```text
namespace/teashop-system serverside-applied
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com serverside-applied
deployment.apps/teashop-controller-manager serverside-applied
NAME                         READY   UP-TO-DATE   AVAILABLE   AGE
teashop-controller-manager   0/1     0            0           1s
```

`READY` станет `1/1`, когда узел скачает образ. Параметр `--server-side` нужен из-за CRD: обычный `kubectl apply` копирует весь манифест в аннотацию, а большая схема не помещается в её предел 256 КБ.

## Чарт Helm

Партнёрам нужны разные настройки: число реплик, ресурсы, свой реестр. Kubebuilder строит чарт из `dist/install.yaml`:

```bash
kubectl delete -f dist/install.yaml --wait=false > /dev/null
kubebuilder edit --plugins=helm/v2-alpha
find dist/chart -type f | sort
```

```text
dist/chart/.helmignore
dist/chart/Chart.yaml
dist/chart/templates/NOTES.txt
dist/chart/templates/_helpers.tpl
dist/chart/templates/crd/teashops.shop.example.com.yaml
dist/chart/templates/manager/manager.yaml
dist/chart/templates/metrics/controller-manager-metrics-service.yaml
dist/chart/templates/network-policy/allow-metrics-traffic.yaml
dist/chart/templates/prometheus/controller-manager-metrics-monitor.yaml
dist/chart/templates/rbac/controller-manager.yaml
dist/chart/templates/rbac/leader-election-role.yaml
dist/chart/templates/rbac/leader-election-rolebinding.yaml
dist/chart/templates/rbac/manager-role.yaml
dist/chart/templates/rbac/manager-rolebinding.yaml
dist/chart/templates/rbac/metrics-auth-role.yaml
dist/chart/templates/rbac/metrics-auth-rolebinding.yaml
dist/chart/templates/rbac/metrics-reader.yaml
dist/chart/templates/rbac/teashop-admin-role.yaml
dist/chart/templates/rbac/teashop-editor-role.yaml
dist/chart/templates/rbac/teashop-viewer-role.yaml
dist/chart/values.yaml
```

Проверка без кластера и установка:

```bash
helm lint dist/chart
helm template teashop dist/chart -n teashop-system --set manager.replicas=2 | grep -E '^kind: (Deployment|Custom)|^  replicas:|image: '
```

```text
==> Linting dist/chart
[INFO] Chart.yaml: icon is recommended

1 chart(s) linted, 0 chart(s) failed
kind: CustomResourceDefinition
kind: Deployment
  replicas: 2
        image: "registry.example.com/teashop-operator:1.0.0"
```

```bash
helm install teashop dist/chart -n teashop --create-namespace
helm upgrade teashop dist/chart -n teashop --set manager.replicas=2
kubectl get deployment -n teashop -o jsonpath='{.items[0].spec.replicas}{"\n"}'
helm uninstall teashop -n teashop
kubectl get crd teashops.shop.example.com -o name
```

```text
NAME: teashop
NAMESPACE: teashop
STATUS: deployed
REVISION: 1
STATUS: deployed
REVISION: 2
2
These resources were kept due to the resource policy:
[CustomResourceDefinition] teashops.shop.example.com

release "teashop" uninstalled
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com
```

Разбор:

- `helm upgrade` изменил число реплик и создал вторую ревизию: к первой возвращает `helm rollback teashop 1`.
- После `helm uninstall` CRD остался: в нём стоит аннотация `helm.sh/resource-policy: keep`. Если бы Helm удалил CRD, вместе с ним исчезли бы все магазины партнёра.

## Обновление CRD

В новой версии оператора у ресурса появилась `v2`. Проследим за обновлением на маленьком CRD. Файл `crd-v1.yaml` описывает только `v1`:

```yaml
apiVersion: apiextensions.k8s.io/v1
kind: CustomResourceDefinition
metadata:
  name: menus.shop.example.com
spec:
  group: shop.example.com
  scope: Namespaced
  names: {kind: Menu, plural: menus, singular: menu}
  versions:
    - name: v1
      served: true
      storage: true
      schema: &schema
        openAPIV3Schema:
          type: object
          properties:
            spec:
              type: object
              properties:
                tea: {type: string}
```

В `crd-v1-v2.yaml` добавлена `v2`, и она стала хранимой:

```yaml
apiVersion: apiextensions.k8s.io/v1
kind: CustomResourceDefinition
metadata:
  name: menus.shop.example.com
spec:
  group: shop.example.com
  scope: Namespaced
  names: {kind: Menu, plural: menus, singular: menu}
  versions:
    - name: v1
      served: true
      storage: false
      schema: &schema
        openAPIV3Schema:
          type: object
          properties:
            spec:
              type: object
              properties:
                tea: {type: string}
    - name: v2
      served: true
      storage: true
      schema: *schema
```

Объект `menu.yaml` создан пользователем раньше:

```yaml
apiVersion: shop.example.com/v1
kind: Menu
metadata:
  name: summer
spec:
  tea: sencha
```

```bash
kubectl apply -f crd-v1.yaml
kubectl wait --for=condition=Established crd/menus.shop.example.com
sleep 2
kubectl apply -f menu.yaml
kubectl apply -f crd-v1-v2.yaml
kubectl get crd menus.shop.example.com -o jsonpath='{.status.storedVersions}{"\n"}'
kubectl patch crd menus.shop.example.com --type=json -p '[{"op":"remove","path":"/spec/versions/0"}]' || true
```

```text
customresourcedefinition.apiextensions.k8s.io/menus.shop.example.com created
customresourcedefinition.apiextensions.k8s.io/menus.shop.example.com condition met
menu.shop.example.com/summer created
customresourcedefinition.apiextensions.k8s.io/menus.shop.example.com configured
["v1","v2"]
The CustomResourceDefinition "menus.shop.example.com" is invalid: status.storedVersions[0]: Invalid value: "v1": missing from spec.versions; v1 was previously a storage version, and must remain in spec.versions until a storage migration ensures no data remains persisted in v1 and removes v1 from status.storedVersions
```

Поле `status.storedVersions` помнит все версии, в которых объекты когда-либо записывались. Сервер не даёт убрать `v1`: где-то в etcd лежит объект `summer` в этой версии, и без неё его нельзя прочитать.

Сначала объекты перезаписывают — при записи сервер сохраняет их в текущей хранимой версии, — затем отмечают это в статусе:

```bash
kubectl get menus --all-namespaces -o json | kubectl replace -f -
kubectl patch crd menus.shop.example.com --subresource=status --type=merge -p '{"status":{"storedVersions":["v2"]}}'
kubectl patch crd menus.shop.example.com --type=json -p '[{"op":"remove","path":"/spec/versions/0"}]'
kubectl get menus.v2.shop.example.com summer -o jsonpath='{.apiVersion} {.spec.tea}{"\n"}'
```

```text
menu.shop.example.com/summer replaced
customresourcedefinition.apiextensions.k8s.io/menus.shop.example.com patched
customresourcedefinition.apiextensions.k8s.io/menus.shop.example.com patched
shop.example.com/v2 sencha
```

Поля версий здесь одинаковы, поэтому хватает смены `apiVersion`. Если они различаются, нужен вебхук из [модуля 10](../10-webhooks/basics.ru.md).

## Порядок обновления

1. Применить новый CRD: он принимает и старые, и новые объекты.
2. Обновить оператор.
3. Перевести объекты и клиентов.
4. В следующем выпуске убрать старую версию.

Обратный порядок опасен: новый оператор станет читать поля, которых схема ещё не знает, а сервер молча отбросит их при записи.

## Когда использовать

| Способ | Подходит | Не подходит |
|---|---|---|
| `install.yaml` | одна установка, GitOps ([модуль о GitOps](../../../kubernetes/modules/20-gitops/overview.ru.md)) | разные настройки |
| Helm с CRD в `templates/` | CRD обновляется вместе с чартом | CRD общий для нескольких установок |
| Helm с папкой `crds/` | только первая установка | обновления: Helm эту папку больше не трогает |
| отдельный чарт для CRD | крупный оператор | маленький внутренний |
| Operator Lifecycle Manager | каталог и автоматические обновления | кластер без OLM |

## Попробуйте сами

1. Установите чарт с `--set crd.enabled=false` в пустой кластер. Что случится?

<details>
<summary>Ответ</summary>


Оператор запустится, но кэш для `TeaShop` не заполнится: такого типа нет. Менеджер завершится по тайм-ауту, и Pod будет перезапускаться.


</details>

2. Выполните `kubectl delete crd teashops.shop.example.com` при работающих магазинах. Что останется?

<details>
<summary>Ответ</summary>


Ничего: сервер удалит все `TeaShop`, а сборщик мусора — их Deployment. С финализаторами удаление зависнет, если оператор уже убран.


</details>

3. Пропустите `kubectl replace` и сразу исправьте `storedVersions`. Что произойдёт?

<details>
<summary>Ответ</summary>


Сервер поверит и разрешит убрать `v1`, но объект в etcd останется в `v1` и перестанет читаться: сервер не знает такой версии.


</details>

## Ошибки новичка

- ❌ Удалить и создать CRD заново, чтобы обновить → ✅ `kubectl apply --server-side`: удаление уничтожит объекты.
- ❌ Положиться на папку `crds/` при `helm upgrade` → ✅ обновлять CRD отдельным шагом или держать в шаблонах.
- ❌ Сначала удалить оператор, потом ресурсы → ✅ наоборот: иначе финализаторы некому снять.
- ❌ Ужесточить схему в той же версии → ✅ новая версия или необязательное поле.

## Итоги

- Образ — статический файл в `distroless` с точным тегом.
- Kustomize собирает файл установки, чарт добавляет настройки.
- CRD обновляется первым и переживает удаление чарта.
- Версия уходит из CRD после перезаписи объектов.

## Дальше

Это последний модуль дорожной карты: оператор прошёл путь от запроса к API до выпуска. Дальше полезно написать свой: взять внешний ресурс, который команда создаёт вручную, и описать его типом. За кластером, где он работает, смотрите в [треке Kubernetes](../../../kubernetes/overview.ru.md).

## Связанные материалы

- [Вебхуки и версии API](../10-webhooks/overview.ru.md)
- [Права и безопасность](../08-rbac-and-security/overview.ru.md)
- [Helm](../../../kubernetes/modules/13-helm/overview.ru.md)
- [Kustomize](../../../kubernetes/modules/14-kustomize/overview.ru.md)
- [GitOps](../../../kubernetes/modules/20-gitops/overview.ru.md)

## Источники

- [Versions in CustomResourceDefinitions](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definition-versioning/#upgrade-existing-objects-to-a-new-stored-version)
- [Helm: custom resource definitions](https://helm.sh/docs/chart_best_practices/custom_resource_definitions/)
- [Kubebuilder: distributing your project](https://book.kubebuilder.io/getting-started.html#distribute-your-project)
