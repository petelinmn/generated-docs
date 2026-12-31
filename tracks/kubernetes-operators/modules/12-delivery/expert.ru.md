---
title: "12 · Поставка и обновление: экспертная теория"
lang: ru
track: kubernetes-operators
kind: module
doc: expert
slug: 12-delivery
part: 3
tags: [kubernetes, operator, helm, kustomize, crd-versioning, release]
versions: "Go 1.27, Kubebuilder 4.16, Helm 4.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 12 · Поставка и обновление: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Папка `config/`

| Папка | Содержимое |
|---|---|
| `crd/bases` | CRD, созданные `controller-gen` |
| `rbac` | роли оператора, лидера, метрик и пользователей |
| `manager` | Deployment и имя образа |
| `default` | сборка всего: пространство имён, префикс имён, метрики |
| `webhook`, `certmanager` | вебхуки и сертификаты, если они есть |
| `samples` | примеры ресурсов |
| `prometheus`, `network-policy` | сбор метрик, доступ к порту |

## Helm и CRD

| | `crds/` | `templates/` |
|---|---|---|
| установка | до остальных объектов | вместе со всеми, CRD раньше прочих видов |
| `helm upgrade` | не обновляет | обновляет |
| `helm uninstall` | не удаляет | удаляет, если нет `helm.sh/resource-policy: keep` |
| шаблоны внутри | нет | есть |
| свои ресурсы в том же чарте | можно | нет: при первой установке тип ещё неизвестен |

## Поля версии CRD

| Поле | Смысл |
|---|---|
| `served` | доступна ли версия через API |
| `storage` | хранимая; ровно одна |
| `deprecated`, `deprecationWarning` | предупреждение клиенту |
| `status.storedVersions` | в каких версиях объекты могли быть записаны |
| `conversion.strategy` | `None` меняет только `apiVersion`, `Webhook` вызывает преобразование |

## Перезапись объектов

| Способ | Замечание |
|---|---|
| `kubectl get … -o json \| kubectl replace -f -` | мало объектов; при одновременной правке — конфликт, повторите |
| оператор перезаписывает сам | удобно пользователям; статус `storedVersions` он тоже может поправить |
| `StorageVersionMigration` | встроенный контроллер кластера |

В Kubernetes 1.38 сервер по умолчанию отдаёт `storagemigration.k8s.io/v1`. В более старом кластере проверьте группу командой `kubectl api-resources`.

## Подвохи

- Сразу после удаления версии `kubectl get menus` может ответить `404`: он помнит старый список типов. Полное имя `menus.v2.shop.example.com` или очистка кэша в `~/.kube/cache` помогает.
- Со стратегией `None` поля, которых нет в схеме целевой версии, молча отбрасываются.
- `helm rollback` вернёт и CRD из `templates/`: если новая версия уже хранимая, сервер откажет.
- Менять `spec.selector` у Deployment оператора нельзя: обновление через Helm упадёт. Метки селектора выбирают один раз.
- Два чарта с одним CRD спорят за владение: Helm откажет второму.
- Пространство имён из `install.yaml` удаляется вместе с файлом, а в нём могли лежать чужие объекты.

## Вопросы с собеседований

<details>
<summary>Почему Helm не обновляет папку `crds/`?</summary>


Чтобы неосторожное обновление не удалило поля и данные: решение оставлено человеку.


</details>

<details>
<summary>Что такое `storedVersions`?</summary>


Список версий, в которых объекты могли быть записаны в etcd.


</details>

<details>
<summary>Как удалить старую версию API?</summary>


Перезаписать объекты, исправить `storedVersions`, затем убрать версию из `spec`.


</details>

<details>
<summary>В каком порядке обновлять?</summary>


Сначала CRD, потом оператор.


</details>

<details>
<summary>Что будет при удалении CRD?</summary>


Удалятся все его объекты.


</details>

<details>
<summary>Зачем `--server-side` для CRD?</summary>


Большая схема не помещается в аннотацию клиентского `apply`.


</details>

<details>
<summary>Почему образ `distroless`?</summary>


Нет оболочки и пакетов: меньше поверхность атаки и размер.


</details>

<details>
<summary>Как удалить оператор целиком?</summary>


Ресурсы, дождаться финализаторов, оператор, CRD.


</details>

<details>
<summary>Чем опасно новое обязательное поле?</summary>


Старые объекты нельзя изменить, пока его не заполнят.


</details>

<details>
<summary>Как не перезапустить все приложения обновлением оператора?</summary>


Сравнивать шаблон Pod между версиями и менять его постепенно.


</details>

## Чек-лист code review

- Точный тег или отпечаток образа.
- Схема меняется совместимо; иначе есть новая версия и преобразование.
- CRD не удалится вместе с чартом.
- Порядок обновления и удаления описан.
- Проверено обновление с прошлой версии и откат.
- Манифесты созданы генератором, а не поправлены руками.

## Связанные материалы

- [Вебхуки и версии API](../10-webhooks/overview.ru.md)
- [Права и безопасность](../08-rbac-and-security/overview.ru.md)
- [Helm](../../../kubernetes/modules/13-helm/overview.ru.md)
- [Kustomize](../../../kubernetes/modules/14-kustomize/overview.ru.md)
- [GitOps](../../../kubernetes/modules/20-gitops/overview.ru.md)

## Источники

- [CustomResourceDefinition reference](https://kubernetes.io/docs/reference/kubernetes-api/extend-resources/custom-resource-definition-v1/)
- [Helm: charts, CRDs](https://helm.sh/docs/topics/charts/#custom-resource-definitions-crds)
- [Storage version migration](https://kubernetes.io/docs/tasks/manage-kubernetes-objects/storage-version-migration/)
