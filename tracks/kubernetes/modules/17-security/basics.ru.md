---
title: "Безопасность подов и сети: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 17-security
part: 3
tags: [networkpolicy, default-deny, securitycontext, pod-security-admission, runasnonroot]
versions: "Kubernetes 1.37.0 (kind v0.34, kindnet), kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# Безопасность подов и сети: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Pod](../04-pods/overview.ru.md), [06 · Service и сеть](../06-services/overview.ru.md) · **Время:** ~2 ч

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Все примеры выполнены в kind (Kubernetes 1.37.0, сетевой плагин kindnet), namespace `learn-17`, `learn-17-other` и `learn-17-psa`.

## О чём этот модуль

Кластер общий, и по умолчанию любой Pod может обратиться к любому другому, а процесс в контейнере работает от root с широким набором привилегий. [Модуль 10](../10-namespaces-and-rbac/basics.ru.md) ограничил, кто может управлять объектами API. Этот модуль ограничивает то, что делают сами Pod'ы: сеть, права процесса и допуск в namespace.

К концу модуля читатель умеет:

- закрыть сетевой доступ политикой NetworkPolicy («запретить всё» и разрешить нужное);
- задать `securityContext` с минимальными правами процесса;
- включить Pod Security Admission в namespace и понимать отказы по сообщению;
- привести манифест к уровню `restricted`.

## Зачем это нужно

Кластер — общая среда. Если один под взломан, то по умолчанию он может обратиться к любому другому поду, а процесс внутри запущен от root с широким набором привилегий. Базовая гигиена безопасности — ограничить сеть, права процесса и то, какие поды вообще допускаются в namespace.

## NetworkPolicy: ограничиваем сеть

Подготовка: `server` (nginx с меткой `app=server` и Service), два клиента в том же namespace — `client-ok` (метка `role=frontend`) и `client-bad` (`role=other`), и `outsider` в другом namespace `learn-17-other`. Проверка доступа — `wget` с таймаутом 3 секунды.

**Без политик** все три клиента достучались до сервера:

```text
client-ok -> OK
client-bad -> OK
outsider -> OK
```

### default deny

Политика выбирает поды через `podSelector`. Пустой селектор выбирает все поды namespace; без правил `ingress` она запрещает весь входящий трафик:

```yaml
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: default-deny-ingress}
spec:
  podSelector: {}
  policyTypes: [Ingress]
```

```text
client-ok -> wget: download timed out   (BLOCKED)
client-bad -> wget: download timed out  (BLOCKED)
outsider -> wget: download timed out    (BLOCKED)
```

Правило: **как только под выбран хотя бы одной политикой с типом `Ingress`, разрешён только тот входящий трафик, который перечислен в политиках.**

### Разрешаем нужное

```yaml
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: allow-frontend}
spec:
  podSelector: {matchLabels: {app: server}}
  policyTypes: [Ingress]
  ingress:
  - from:
    - podSelector: {matchLabels: {role: frontend}}
    ports: [{protocol: TCP, port: 80}]
```

```text
client-ok -> OK
client-bad -> BLOCKED
outsider -> BLOCKED
```

Политики **складываются**: разрешено то, что разрешает хотя бы одна из них. Запретить поверх разрешения нельзя.

> ⚠️ Проверить: политики исполняет сетевой плагин (CNI); в kind это kindnet, и он их применил. Поведение в кластере с плагином без поддержки NetworkPolicy в опытах не проверялось.

## securityContext: права процесса

По умолчанию контейнер работает от root:

```text
$ kubectl -n learn-17 exec client-ok -- sh -c 'id; grep CapEff /proc/1/status; touch /x && echo rootfs-writable'
uid=0(root) gid=0(root) groups=0(root),10(wheel)
CapEff:	00000000a80425fb
rootfs-writable
```

Усиленный вариант:

```yaml
apiVersion: v1
kind: Pod
metadata: {name: secure}
spec:
  securityContext:                     # уровень пода
    runAsNonRoot: true
    runAsUser: 10001
    runAsGroup: 10001
    fsGroup: 10001
    seccompProfile: {type: RuntimeDefault}
  containers:
  - name: c
    image: busybox:1.37
    command: ["sleep","3600"]
    securityContext:                   # уровень контейнера
      allowPrivilegeEscalation: false
      readOnlyRootFilesystem: true
      capabilities: {drop: [ALL]}
    volumeMounts: [{name: tmp, mountPath: /tmp}]
  volumes: [{name: tmp, emptyDir: {}}]
```

```text
$ kubectl -n learn-17-psa exec secure -- id
uid=10001 gid=10001 groups=10001
$ kubectl -n learn-17-psa exec secure -- sh -c 'touch /x; touch /tmp/ok && echo tmp-writable'
touch: /x: Read-only file system
tmp-writable
$ kubectl -n learn-17-psa exec secure -- sh -c 'grep -E "CapEff|NoNewPrivs" /proc/1/status'
CapEff:	0000000000000000
NoNewPrivs:	1
```

- `runAsNonRoot` + `runAsUser` — процесс не root.
- `readOnlyRootFilesystem` — писать можно только в смонтированные тома (здесь `emptyDir` на `/tmp`).
- `capabilities.drop: [ALL]` — ноль capabilities (`CapEff: 0`), вместо 14 привилегий по умолчанию.
- `allowPrivilegeEscalation: false` — процесс не получит больше прав, чем имеет (`NoNewPrivs: 1`).

Если указать `runAsNonRoot: true` для образа, который запускается от root, контейнер не стартует:

```text
$ kubectl -n learn-17 get pod nonroot-fail
NAME           READY   STATUS                       RESTARTS   AGE
nonroot-fail   0/1     CreateContainerConfigError   0          6s
  Warning  Failed  kubelet  Error: container has runAsNonRoot and image will run as root (pod: "nonroot-fail_learn-17(…)", container: c)
```

## Pod Security Admission: контроль на входе

PSA — встроенный admission-контроллер. Он включается **метками namespace**:

```text
$ kubectl label ns learn-17-psa \
    pod-security.kubernetes.io/enforce=baseline \
    pod-security.kubernetes.io/warn=restricted \
    pod-security.kubernetes.io/audit=restricted
```

- **Уровни** (Pod Security Standards): `privileged` (без ограничений), `baseline` (запрещает заведомо опасное), `restricted` (жёсткая практика).
- **Режимы:** `enforce` — отказ в создании пода, `warn` — предупреждение пользователю, `audit` — запись в аудит-лог.

Что получилось в опыте:

```text
$ kubectl -n learn-17-psa run priv --image=nginx:1.29 --overrides='{…"securityContext":{"privileged":true}…}'
Error from server (Forbidden): pods "priv" is forbidden: violates PodSecurity "baseline:latest": privileged (container "priv" must not set securityContext.privileged=true)

$ kubectl -n learn-17-psa run plain --image=nginx:1.29
Warning: would violate PodSecurity "restricted:latest": allowPrivilegeEscalation != false (…), unrestricted capabilities (…), runAsNonRoot != true (…), seccompProfile (…)
pod/plain created
```

Привилегированный под отклонён (`baseline` — `enforce`), обычный создан, но с предупреждением `restricted` (`warn`). Предупреждение показывает, что именно нужно исправить.

## Сценарий: namespace с уровнем restricted

В namespace включён самый строгий уровень: `kubectl label ns learn-17-r pod-security.kubernetes.io/enforce=restricted`. Манифест `secure.yaml` содержит два Pod'а: `plain` без ограничений и `hardened`, в котором права процесса сведены к минимуму:

```yaml
apiVersion: v1
kind: Pod
metadata: {name: plain}
spec:
  containers:
    - name: app
      image: busybox:1.37
      imagePullPolicy: IfNotPresent
      command: ["sleep", "3600"]
---
apiVersion: v1
kind: Pod
metadata: {name: hardened}
spec:
  securityContext:
    runAsNonRoot: true
    runAsUser: 10001
    seccompProfile: {type: RuntimeDefault}
  containers:
    - name: app
      image: busybox:1.37
      imagePullPolicy: IfNotPresent
      command: ["sleep", "3600"]
      securityContext:
        allowPrivilegeEscalation: false
        readOnlyRootFilesystem: true
        capabilities: {drop: ["ALL"]}
```

```text
$ kubectl -n learn-17-r apply -f secure.yaml
pod/hardened created
Error from server (Forbidden): error when creating "secure.yaml": pods "plain" is forbidden: violates PodSecurity "restricted:latest": allowPrivilegeEscalation != false (container "app" must set securityContext.allowPrivilegeEscalation=false), unrestricted capabilities (container "app" must set securityContext.capabilities.drop=["ALL"]), runAsNonRoot != true (pod or container "app" must set securityContext.runAsNonRoot=true), seccompProfile (pod or container "app" must set securityContext.seccompProfile.type to "RuntimeDefault" or "Localhost")
$ kubectl -n learn-17-r get pods
NAME       READY   STATUS    RESTARTS   AGE
hardened   1/1     Running   0          6s
$ kubectl -n learn-17-r exec hardened -- id
uid=10001 gid=0(root) groups=0(root)
$ kubectl -n learn-17-r exec hardened -- touch /x
touch: /x: Read-only file system
$ kubectl -n learn-17-r exec hardened -- sh -c 'echo ok > /tmp/x'
sh: can't create /tmp/x: Read-only file system
```

### Разбор

- `plain` отклонён целиком: сообщение `Forbidden` перечисляет все нарушения сразу — четыре пункта (запрет повышения привилегий, сброс capabilities, запуск не от root, профиль seccomp) — и для каждого называет, какое поле нужно задать. Это готовый список правок.
- `hardened` принят, потому что задаёт все четыре поля. Из-за `runAsNonRoot` и `runAsUser: 10001` процесс идёт от непривилегированного пользователя (`uid=10001`), а `capabilities.drop: ["ALL"]` убирает все дополнительные привилегии ядра.
- Группа `gid=0(root)` не означает привилегий: uid не нулевой, поэтому права root у процесса нет. Это значение по умолчанию, пока не задан `runAsGroup`.
- `readOnlyRootFilesystem: true` не входит в требования `restricted`, но дополнительно защищает: запись даже в `/tmp` невозможна. Приложению, которому нужен временный каталог, монтируют `emptyDir` в `/tmp`.
- Упрощённая модель: PSA проверяет Pod'ы в момент создания. Уже работающие Pod'ы при включении уровня остаются, а проверка срабатывает при следующем создании (в том числе при перекате Deployment).

## Как вводить ограничения без простоя

Включать `enforce` сразу на действующем namespace рискованно: следующий перекат Deployment'а будет отклонён, если шаблон Pod'а нарушает уровень. Безопасный порядок состоит из трёх шагов. На первом выставляют режимы `warn` и `audit` целевого уровня: Pod'ы продолжают работать, а при каждом применении манифеста пользователь получает предупреждение со списком нарушений. На втором исправляют манифесты по этому списку: добавляют `securityContext`, подключают `emptyDir` под записываемые каталоги, меняют образы, которым нужен root, на образы с непривилегированным пользователем. На третьем включают `enforce`, и теперь новые нарушения невозможны.

Сетевые политики вводят так же осторожно, потому что политика «запретить всё» отрезает и нужный трафик. Сначала описывают, какие приложения с какими общаются (в этом помогают схема сервисов и журналы обращений), затем применяют запрет и разрешения одновременно в одном манифесте. Политики работают только при сетевом плагине, который их поддерживает: в kind это kindnet, а в других кластерах поддержку нужно проверять отдельно.

Эти меры снижают ущерб от взлома, но не заменяют обновление образов, проверку зависимостей и аккуратное управление секретами ([модуль 07](../07-config-and-secrets/basics.ru.md)).

## Когда что использовать

| Угроза | Мера | Где |
|---|---|---|
| скомпрометированный Pod ходит по кластеру | NetworkPolicy: запретить всё, разрешить нужное | namespace |
| процесс с правами root в контейнере | `runAsNonRoot`, `capabilities.drop` | `securityContext` |
| запуск привилегированных Pod'ов | Pod Security Admission `baseline` или `restricted` | метки namespace |
| запись в файловую систему образа | `readOnlyRootFilesystem` и `emptyDir` | `securityContext`, тома |
| доступ к API под чужими правами | RBAC и отдельные ServiceAccount ([модуль 10](../10-namespaces-and-rbac/basics.ru.md)) | RBAC |
| нужны свои правила (запрет `latest`, обязательные метки) | Kyverno или Gatekeeper | admission-политики |

Сравнение: в Linux те же идеи реализуют обычные пользователи без root, `capabilities`, seccomp и сетевой экран ([Linux](../../../linux/overview.ru.md)). Kubernetes собирает их в декларативные поля манифеста и проверяет при создании объекта, а не по доброй воле автора образа. Общую картину безопасности инфраструктуры даёт [трек безопасности инфраструктуры](../../../infrastructure-security/overview.ru.md).

## Попробуйте сами

1. Примените `hardened`, смонтировав `emptyDir` в `/tmp`. Получится ли записать файл в `/tmp`?
2. Удалите из `hardened` поле `allowPrivilegeEscalation`. Что ответит API-сервер?
3. Почему в `hardened` одновременно заданы `runAsNonRoot` и `runAsUser`?

<details>
<summary>Ответы</summary>

1. Да: `echo ok > /tmp/x && cat /tmp/x` выводит `ok`, потому что `/tmp` теперь отдельный записываемый том.
2. Отказ `Forbidden: violates PodSecurity "restricted:latest": allowPrivilegeEscalation != false (container "app" must set securityContext.allowPrivilegeEscalation=false)`.
3. `runAsNonRoot` — проверка: Pod не стартует, если образ запускается от root. `runAsUser` — явный uid, поэтому образ без указанного пользователя тоже получает непривилегированного; образ с пользователем `root` с одним `runAsNonRoot` не запустился бы.

</details>

## Ошибки новичка

- ❌ Считать, что без политик сеть «закрыта по умолчанию» → ✅ она открыта; закрывается `default-deny`.
- ❌ Создать `default-deny` и забыть разрешить нужный трафик → ✅ сначала карта связей, затем политики.
- ❌ `readOnlyRootFilesystem: true` без `emptyDir` для `/tmp` → ✅ смонтировать том для записи.
- ❌ `runAsNonRoot: true` для образа, который работает от root → ✅ задать `runAsUser` или взять образ без root.
- ❌ Включить `enforce: restricted` без проверки существующих приложений → ✅ сначала `warn`/`audit`.

## Итоги

- По умолчанию сеть кластера плоская: NetworkPolicy сначала закрывает всё, затем открывает нужные связи.
- `securityContext` убирает лишние права процесса: не root, без повышения привилегий, без лишних capabilities, с профилем seccomp.
- Pod Security Admission применяет уровни `privileged`, `baseline`, `restricted` по меткам namespace; сообщение об отказе перечисляет нарушения.
- Уровень `restricted` достижим для обычных приложений, если они не требуют root и записи в корневую файловую систему.
- Меры дополняют друг друга и не заменяют RBAC.

**Дальше:** с безопасностью разобрались, остаётся вопрос планировщика: на какие узлы попадают Pod'ы. [Модуль 18](../18-scheduling/basics.ru.md) показывает селекторы узлов, taints и tolerations.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — namespaceSelector, egress, режимы PSA, ValidatingAdmissionPolicy
- Сеть и Service: [06 · Service и сеть](../06-services/overview.ru.md)
- Права доступа к API: [10 · Namespaces и RBAC](../10-namespaces-and-rbac/overview.ru.md)
- Pod и контейнеры: [04 · Pod](../04-pods/overview.ru.md)

## Источники

- [Network Policies](https://kubernetes.io/docs/concepts/services-networking/network-policies/)
- [Configure a Security Context for a Pod or Container](https://kubernetes.io/docs/tasks/configure-pod-container/security-context/)
- [Pod Security Admission](https://kubernetes.io/docs/concepts/security/pod-security-admission/)
- [Pod Security Standards](https://kubernetes.io/docs/concepts/security/pod-security-standards/)
