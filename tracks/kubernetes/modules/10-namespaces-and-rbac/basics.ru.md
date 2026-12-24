---
title: "Namespace и RBAC: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 10-namespaces-and-rbac
part: 2
tags: [namespace, rbac, role, rolebinding, serviceaccount, authorization, can-i]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# Namespace и RBAC: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Service и сеть](../06-services/overview.ru.md) · **Время:** ~3 ч

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Все примеры выполнены в kind (Kubernetes 1.37.0), в namespace `learn-10a` и `learn-10b`.

## О чём этот модуль

В одном кластере живут разные приложения и команды. После [модуля 06](../06-services/basics.ru.md) все объекты лежали в одном пространстве имён и были доступны администратору без ограничений. Этот модуль вводит границы: namespace разделяет имена, а RBAC (role-based access control, управление доступом на основе ролей) решает, кто что может делать.

К концу модуля читатель умеет:

- создавать namespace и объяснять, какие объекты в нём живут, а какие нет;
- создать ServiceAccount, Role и RoleBinding с минимально нужными правами;
- проверять права командой `kubectl auth can-i` и читать сообщения `Forbidden`;
- понимать, что namespace — граница имён и прав, но не граница безопасности сети.

## Зачем это нужно

В одном кластере живут разные приложения и команды. Без разделения имена конфликтуют, а любой может удалить чужое. Namespace даёт отдельное пространство имён и точку для лимитов, а RBAC определяет, кто и какие действия может выполнять.

## Namespace

### Что есть из коробки

```text
$ kubectl get ns
default  kube-node-lease  kube-public  kube-system  local-path-storage
```

- `default` — для объектов без явного namespace;
- `kube-system` — компоненты кластера ([модуль 02](../02-architecture/basics.ru.md#что-видно-в-kind));
- `kube-public`, `kube-node-lease` — служебные (публичные данные кластера и аренды heartbeat нод);
- `local-path-storage` — провайдер хранилища kind ([модуль 08](../08-storage/basics.ru.md)).

Свой namespace создаётся одной командой; у каждого автоматически есть метка с его именем:

```text
$ kubectl create ns learn-10a
$ kubectl get ns learn-10a --show-labels
learn-10a   Active   11s   kubernetes.io/metadata.name=learn-10a
```

### Область имён

Имя объекта уникально только внутри namespace. Одинаковые `ConfigMap` в двух namespace — разные объекты:

```text
$ kubectl -n learn-10a create configmap cfg --from-literal=ns=a
$ kubectl -n learn-10b create configmap cfg --from-literal=ns=b
$ kubectl get cm cfg -A
error: a resource cannot be retrieved by name across all namespaces
```

Искать по имени сразу во всех namespace нельзя: нужен `-n` или список (`kubectl get cm -A`). Вызов по DNS между namespace требует `имя.namespace` ([модуль 06](../06-services/expert.ru.md#подвох-короткое-имя-работает-только-в-своём-namespace)).

### Не всё живёт в namespace

В нашем кластере 34 типа ресурсов принадлежат namespace и 37 — кластерные:

```text
$ kubectl api-resources --namespaced=false --no-headers | awk '{print $1}' | head -14
componentstatuses namespaces nodes persistentvolumes mutatingadmissionpolicies mutatingadmissionpolicybindings mutatingwebhookconfigurations validatingadmissionpolicies validatingadmissionpolicybindings validatingwebhookconfigurations customresourcedefinitions apiservices selfsubjectreviews tokenreviews
```

Ноды, PersistentVolume ([модуль 08](../08-storage/basics.ru.md#под-который-использует-pvc)), сами namespace, CRD и другие не привязаны к namespace.

### Удаление namespace

Удаление namespace удаляет всё внутри него:

```text
$ kubectl -n learn-10b run tmp --image=alpine:3.22 --restart=Never -- sleep 3600
$ kubectl delete ns learn-10b --wait=true
namespace "learn-10b" deleted
$ kubectl get ns learn-10b
Error from server (NotFound): namespaces "learn-10b" not found
```

Именно поэтому в упражнениях трека всё складывается в `learn-NN` и убирается одной командой.

## RBAC: кто что может

### Субъекты, роли, привязки

| Понятие | Что это |
|---|---|
| Субъект | пользователь, группа или ServiceAccount |
| Role | набор разрешений в **одном namespace** (глагол + ресурс) |
| RoleBinding | привязывает Role к субъектам в namespace |

Права только разрешающие: всё, что не выдано, запрещено.

### ServiceAccount

Пользователи Kubernetes — внешняя сущность (сертификат, токен провайдера), а приложение в поде работает от **ServiceAccount**: объекта в namespace. В каждом namespace уже есть `default`:

```text
$ kubectl -n learn-10a get sa
NAME      AGE
default   47s
$ kubectl -n learn-10a create serviceaccount reader
```

### Role и RoleBinding

Разрешим читать поды и их логи:

```yaml
apiVersion: rbac.authorization.k8s.io/v1
kind: Role
metadata: {name: pod-reader}
rules:
  - apiGroups: [""]
    resources: ["pods", "pods/log"]
    verbs: ["get", "list", "watch"]
```

- `apiGroups: [""]` — основная (core) группа API (поды, сервисы, ConfigMap). Для Deployment нужна группа `apps`.
- `resources` — типы объектов; `pods/log` — подресурс.
- `verbs` — действия (`get`, `list`, `watch`, `create`, `update`, `patch`, `delete`).

```bash
kubectl -n learn-10a create rolebinding read-pods --role=pod-reader --serviceaccount=learn-10a:reader
```

### Проверка: kubectl auth can-i

`auth can-i` отвечает, разрешено ли действие; `--as` выполняет проверку от имени другого субъекта:

```text
$ SA=system:serviceaccount:learn-10a:reader
$ kubectl -n learn-10a auth can-i list pods --as=$SA          # до привязки
no
$ kubectl -n learn-10a create rolebinding read-pods --role=pod-reader --serviceaccount=learn-10a:reader
$ kubectl -n learn-10a auth can-i list pods --as=$SA          # после привязки
yes
$ kubectl -n learn-10a auth can-i get pods/log --as=$SA
yes
$ kubectl -n learn-10a auth can-i delete pods --as=$SA
no
$ kubectl -n learn-10a auth can-i list secrets --as=$SA
no
$ kubectl -n learn-10a auth can-i list pods -n default --as=$SA
no
```

Роль действует только в `learn-10a` (`list pods -n default` — `no`) и только на перечисленные ресурсы и глаголы. Список всех прав субъекта: `kubectl auth can-i --list --as=$SA`.

При отказе сообщение указывает, что именно запрещено:

```text
$ kubectl get pods --as=$SA -n default
Error from server (Forbidden): pods is forbidden: User "system:serviceaccount:learn-10a:reader" cannot list resource "pods" in API group "" in the namespace "default"
```

### Токен ServiceAccount в поде

Под, запущенный с `serviceAccountName: reader`, получает токен и сертификат кластера в каталоге `/var/run/secrets/kubernetes.io/serviceaccount` и с их помощью обращается к API server:

```text
$ kubectl -n learn-10a exec apiclient -- ls /var/run/secrets/kubernetes.io/serviceaccount
ca.crt
namespace
token
-- запросы из пода с токеном ServiceAccount reader --
list pods in own ns: 200
list pods in default: 403
list secrets own ns: 403
```

Поды в своём namespace читаются (`200`), чужой namespace и секреты — `403`: права ровно по Role. По умолчанию все поды получают токен своего ServiceAccount (`default`, если не указан другой); как отказаться — в [продвинутой теории](advanced.ru.md#токены-serviceaccount).

## Сценарий: бот сборки, который может только выкладывать

Системе сборки нужно создавать и обновлять Deployment в namespace `learn-10a` и больше ничего. Манифест `rbac.yaml` создаёт ServiceAccount `ci-bot`, Role `deployer` (группа `apps`, ресурс `deployments`, глаголы `get`, `list`, `create`, `patch`) и RoleBinding:

```yaml
apiVersion: v1
kind: ServiceAccount
metadata: {name: ci-bot}
---
apiVersion: rbac.authorization.k8s.io/v1
kind: Role
metadata: {name: deployer}
rules:
  - apiGroups: ["apps"]
    resources: ["deployments"]
    verbs: ["get", "list", "create", "patch"]
---
apiVersion: rbac.authorization.k8s.io/v1
kind: RoleBinding
metadata: {name: ci-bot-deployer}
subjects:
  - {kind: ServiceAccount, name: ci-bot, namespace: learn-10a}
roleRef: {apiGroup: rbac.authorization.k8s.io, kind: Role, name: deployer}
```

Проверка от имени бота (`--as` подменяет субъект; `SA=system:serviceaccount:learn-10a:ci-bot`):

```text
$ kubectl -n learn-10a apply -f rbac.yaml
serviceaccount/ci-bot created
role.rbac.authorization.k8s.io/deployer created
rolebinding.rbac.authorization.k8s.io/ci-bot-deployer created
$ kubectl -n learn-10a auth can-i create deployments --as=$SA
yes
$ kubectl -n learn-10a auth can-i list pods --as=$SA
no
$ kubectl -n learn-10a auth can-i delete deployments --as=$SA
no
$ kubectl -n learn-10b auth can-i create deployments --as=$SA
no
$ kubectl -n learn-10a create deployment web --image=nginx:1.29 --as=$SA
deployment.apps/web created
$ kubectl -n learn-10a delete deployment web --as=$SA
Error from server (Forbidden): deployments.apps "web" is forbidden: User "system:serviceaccount:learn-10a:ci-bot" cannot delete resource "deployments" in API group "apps" in the namespace "learn-10a"
$ kubectl -n learn-10b create deployment web --image=nginx:1.29 --as=$SA
error: failed to create deployment: deployments.apps is forbidden: User "system:serviceaccount:learn-10a:ci-bot" cannot create resource "deployments" in API group "apps" in the namespace "learn-10b"
$ kubectl -n learn-10a get pods --as=$SA
Error from server (Forbidden): pods is forbidden: User "system:serviceaccount:learn-10a:ci-bot" cannot list resource "pods" in API group "" in the namespace "learn-10a"
```

### Разбор

- Права выдаются перечислением: разрешены `create`, `get`, `list`, `patch` для Deployment. Всё, чего нет в Role, запрещено, поэтому `delete` отвечает `Forbidden`.
- Ресурс `deployments` относится к группе `apps`, и это видно в тексте ошибки: `deployments.apps`, `API group "apps"`. Для `pods` группа пустая (`API group ""`). Забытая группа в Role — самая частая причина «права вроде выданы, а не работает».
- Deployment создан, но под бота нельзя прочитать `pods`: контроллеры создают Pod'ы от своего имени, а права бота на Pod'ы не нужны. Боту, который должен ждать готовности, придётся добавить `get`/`list` на `pods` отдельным правилом.
- Role действует только в своём namespace: в `learn-10b` те же действия запрещены. Для всего кластера нужны ClusterRole и ClusterRoleBinding ([продвинутая теория](advanced.ru.md)).
- Сообщение `Forbidden` содержит субъект, глагол, ресурс, группу и namespace, то есть ровно то, что нужно дописать в Role.

## Как выбирать права

Принцип наименьших привилегий (least privilege) означает: субъекту дают ровно те глаголы и ресурсы, без которых задача не выполнится. Практический порядок такой. Сначала определяют, какие обращения к API делает приложение или человек: у приложения это обычно один-два ресурса, у бота выкладки — Deployment и, возможно, чтение Pod'ов. Затем пишут Role с этими ресурсами и глаголами и проверяют результат через `auth can-i --as=…`, не запуская сам процесс. Если приложение падает с `Forbidden`, сообщение подскажет недостающее право, и его добавляют точечно, не расширяя Role до `*`.

Шаблон `verbs: ["*"]` и `resources: ["*"]` выдаёт всё и нарушает смысл RBAC: через такого субъекта можно прочитать любые Secret'ы namespace и создать Pod с произвольным ServiceAccount. Роль `cluster-admin` предназначена администраторам кластера и не выдаётся приложениям. Лишние права нужно искать и после запуска: `kubectl auth can-i --list --as=<субъект>` показывает всё, что разрешено, и позволяет сверить список с реальными потребностями.

Role и RoleBinding живут внутри namespace: удаление namespace удаляет и Role, и RoleBinding внутри него, поэтому после пересоздания окружения права нужно выдать заново. Для повторяемости их хранят в тех же манифестах, что и приложение (подробнее о таком подходе — [GitOps](../20-gitops/basics.ru.md)).

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| разделить приложения и среды | отдельные namespace | уникальные имена, общие квоты, права |
| приложению нужен доступ к API | свой ServiceAccount и Role | минимум прав |
| человеку доступ в один namespace | Role и RoleBinding | права ограничены областью |
| доступ ко всему кластеру или к узлам | ClusterRole и ClusterRoleBinding | у узлов и PV нет namespace |
| изолировать сетевой трафик | NetworkPolicy ([модуль 17](../17-security/basics.ru.md)) | namespace трафик не ограничивает |
| жёсткая изоляция клиентов | отдельные кластеры | общие ядро и control plane |

Сравнение: в Linux аналог — пользователи и группы с правами на файлы ([Linux](../../../linux/overview.ru.md)); в облаках — IAM-роли. RBAC Kubernetes описывает права на объекты API, а не на файлы или ресурсы облака, поэтому для облачных ресурсов приложения ещё нужна связка ServiceAccount с облачной ролью.

## Попробуйте сами

1. Добавьте глагол `delete` в Role `deployer` и повторите удаление от имени бота. Что изменится?
2. Уберите из Role группу `apps` (`apiGroups: [""]`). Что ответит `auth can-i create deployments`?
3. Проверьте, может ли бот создать Deployment в namespace `learn-10b`. Почему?

<details>
<summary>Ответы</summary>

1. Удаление пройдёт: Role изменяется на месте, а RoleBinding остаётся, права подхватываются без пересоздания бота.
2. `no`: у группы `""` нет ресурса `deployments`, он лежит в `apps`.
3. Нет (`no`): RoleBinding создан в `learn-10a`, и права действуют только там.

</details>

## Ошибки новичка

- ❌ Считать namespace границей безопасности → ✅ это граница имён и политик; для сети нужны NetworkPolicy, для запуска — Pod Security.
- ❌ Искать объект по имени сразу во всех namespace → ✅ `-n` или `-A` со списком.
- ❌ Выдавать права на `pods` и удивляться, что логи недоступны → ✅ `pods/log` — отдельный подресурс.
- ❌ Забывать `apiGroups` → ✅ для `deployments` нужна группа `apps`, для `pods` — пустая `""`.
- ❌ Запускать приложения от `default` ServiceAccount с расширенными правами → ✅ отдельный ServiceAccount и узкая роль.

## Итоги

- Namespace разделяет имена и служит областью для прав и квот; узлы, PV и сами namespace к нему не относятся.
- RBAC только разрешает: Role перечисляет глаголы и ресурсы, RoleBinding привязывает Role к субъектам в namespace.
- Приложению выдают собственный ServiceAccount с минимально нужными правами.
- `kubectl auth can-i --as=…` проверяет права до запуска, а сообщение `Forbidden` называет недостающее право.
- Namespace не изолирует сеть: для этого нужны NetworkPolicy.

**Дальше:** права есть, но Pod'ы пока могут занять весь узел и работать вслепую. [Модуль 11](../11-probes-and-resources/basics.ru.md) вводит проверки здоровья и ограничения ресурсов.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — квоты, ClusterRole, встроенные роли, токены
- Предыдущий модуль: [09 · Ingress и Gateway API](../09-ingress-and-gateway-api/overview.ru.md)
- Авторизация в запросе: [02 · Архитектура Kubernetes](../02-architecture/advanced.ru.md#путь-запроса-через-api-server)
- Фундамент: [трек Linux](../../../linux/overview.ru.md)

## Источники

- [Namespaces](https://kubernetes.io/docs/concepts/overview/working-with-objects/namespaces/)
- [Using RBAC Authorization](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [Configure Service Accounts for Pods](https://kubernetes.io/docs/tasks/configure-pod-container/configure-service-account/)
- [Authorization overview](https://kubernetes.io/docs/reference/access-authn-authz/authorization/)
- [kubectl auth can-i](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_auth/kubectl_auth_can-i/)
