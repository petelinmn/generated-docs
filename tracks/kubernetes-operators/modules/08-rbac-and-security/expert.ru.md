---
title: "08 · Права и безопасность: экспертная теория"
lang: ru
track: kubernetes-operators
kind: module
doc: expert
slug: 08-rbac-and-security
part: 2
tags: [kubernetes, operator, rbac, security, pod-security]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 08 · Права и безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Вызов и право

| Вызов клиента | Глагол |
|---|---|
| `Get` через кэш | `get`, `list`, `watch` |
| `Get` через `APIReader` | `get` |
| `List` через кэш | `list`, `watch` |
| `Create` | `create` |
| `Update` | `update` |
| `Patch` | `patch` |
| `Apply` | `patch`; для отсутствующего объекта ещё и `create` |
| `Delete` / `DeleteAllOf` | `delete` / `deletecollection` |
| `Status().Update` | `update` на `<ресурс>/status` |
| изменение финализаторов | `update` или `patch` на сам ресурс |

## Параметры маркера `rbac`

| Параметр | Смысл |
|---|---|
| `groups` | группы API; пустая — `""` |
| `resources` | ресурсы и подресурсы через `;` |
| `verbs` | глаголы через `;` |
| `resourceNames` | имена объектов |
| `namespace` | создать `Role` в этом пространстве имён |
| `urls` | адреса вне ресурсов, например `/metrics` |

## Настройки контейнера

| Поле | Значение | Зачем |
|---|---|---|
| `runAsNonRoot` | `true` | kubelet не запустит контейнер от UID 0 |
| `allowPrivilegeEscalation` | `false` | запрещает повышение прав через setuid |
| `readOnlyRootFilesystem` | `true` | нельзя подменить файлы; профиль `restricted` этого не требует |
| `capabilities.drop` | `["ALL"]` | нет привилегий ядра |
| `seccompProfile.type` | `RuntimeDefault` | ограничены системные вызовы |

## Подвохи

- Маркер ставит право и для кода, которого уже нет: удалили вызов — удалите маркер.
- Если включена проверка `OwnerReferencesPermissionEnforcement` (например, в OpenShift), для `blockOwnerDeletion: true` нужно право `update` на `teashops/finalizers`. Без неё ошибки не будет, и нехватка права обнаружится только в другом кластере.
- `runAsNonRoot: true` с образом, где пользователь задан именем, не запустится: kubelet не может проверить UID. Указывайте число.
- Права `edit` и `view` не распространяются на новые CRD сами: это делают роли с меткой `rbac.authorization.k8s.io/aggregate-to-edit`.
- Предупреждение Pod Security для Deployment не блокирует его создание: отклонены будут Pod.
- `kubectl auth can-i` печатает `yes`, даже если самого ресурса ещё нет в кластере.

## Вопросы с собеседований

<details>
<summary>Почему оператору нужны `list` и `watch`, если код вызывает только `Get`?</summary>


Чтение идёт через кэш, а он строится списком и наблюдением.


</details>

<details>
<summary>Как проверить права до развёртывания?</summary>


`kubectl auth can-i … --as=system:serviceaccount:<ns>:<имя>` или проход с `Impersonate`.


</details>

<details>
<summary>Чем опасно право создавать Pod?</summary>


Можно запустить контейнер от имени любой учётной записи пространства имён и подключить любой его `Secret`.


</details>

<details>
<summary>Есть ли в RBAC запрещающие правила?</summary>


Нет, только разрешения.


</details>

<details>
<summary>Почему оператор не может создать роль шире своей?</summary>


Сервер защищает от повышения прав; обход — глагол `escalate`.


</details>

<details>
<summary>Зачем отдельное право на `teashops/status`?</summary>


Чтобы пользователь менял `spec`, а контроллер — только `status`.


</details>

<details>
<summary>Как ограничить оператор одним пространством имён?</summary>


`Role`, `RoleBinding` и `cache.Options.DefaultNamespaces`.


</details>

<details>
<summary>Что требует профиль `restricted`?</summary>


Не root, без повышения прав, `drop: ALL`, seccomp `RuntimeDefault` или `Localhost`.


</details>

<details>
<summary>Почему опасен `list` на `secrets`?</summary>


Ответ содержит содержимое секретов, а не только имена.


</details>

<details>
<summary>Как оператор читает один `Secret` с минимальными правами?</summary>


`get` с `resourceNames` и `APIReader` в обход кэша.


</details>

## Чек-лист code review

- Каждому маркеру соответствует вызов в коде, лишних нет.
- Нет `*`, `cluster-admin`, `escalate`, `impersonate`.
- `secrets` ограничены именем или пространством имён.
- Поля безопасности из `spec` пользователя не переносятся вслепую.
- Контейнер проходит `restricted`.
- Кэш ограничен там, где ограничены права.

## Связанные материалы

- [Статус и события](../07-status-and-events/overview.ru.md)
- [Владение и финализаторы](../06-ownership-and-finalizers/overview.ru.md)
- [Пространства имён и RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)
- [Безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)

## Источники

- [RBAC: privilege escalation prevention](https://kubernetes.io/docs/reference/access-authn-authz/rbac/#privilege-escalation-prevention-and-bootstrapping)
- [Admission controllers: OwnerReferencesPermissionEnforcement](https://kubernetes.io/docs/reference/access-authn-authz/admission-controllers/#ownerreferencespermissionenforcement)
- [Configure a security context](https://kubernetes.io/docs/tasks/configure-pod-container/security-context/)
