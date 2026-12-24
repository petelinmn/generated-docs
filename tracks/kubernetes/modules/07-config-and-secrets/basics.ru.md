---
title: "ConfigMap и Secret: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 07-config-and-secrets
part: 1
tags: [configmap, secret, environment-variables, volume, base64]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-12-24
---

# ConfigMap и Secret: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/) · [6. Тесты](code/tests/)

**Пререквизиты:** [04 · Pod](../04-pods/overview.ru.md) · **Время:** ~2 ч

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Все примеры выполнены в kind (Kubernetes 1.37.0), namespace `learn-07`: `kubectl create namespace learn-07`.

## О чём этот модуль

Образ собирается один раз, а запускается в разных средах, где адреса баз, уровни журналов и пароли различаются. [Модуль 06](../06-services/basics.ru.md) дал приложению стабильный адрес, а этот модуль решает, как передать ему настройки, не пересобирая образ и не храня секреты в коде.

К концу модуля читатель умеет:

- создавать ConfigMap и Secret из значений, файлов и манифестов;
- передавать их в Pod переменными окружения и файлами;
- объяснить, какие способы подхватывают изменения «на лету», а какие нет;
- понимать, что Secret защищает не шифрованием, а доступом (base64 — не шифр).

## Зачем это нужно

Образ собирают один раз, а запускают в разных местах: в разработке, тестах, продакшене. Адреса баз данных, пароли и флаги в образ «зашивать» нельзя. ConfigMap и Secret позволяют менять настройки, не пересобирая образ, и хранить их отдельно от кода.

## ConfigMap

### Создание

**Код:** [`examples/01-config.yaml`](code/examples/01-config.yaml), [`examples/02-create-from-sources.sh`](code/examples/02-create-from-sources.sh)

Три способа: из значений, из файла, из файла переменных.

```text
$ kubectl -n learn-07 create configmap app-config --from-literal=MODE=prod --from-literal=TIMEOUT=30 --from-file=nginx.conf
configmap/app-config created
$ kubectl -n learn-07 get cm app-config -o jsonpath='{.data}'
{"MODE":"prod","TIMEOUT":"30","nginx.conf":"server { listen 80; }\n"}
```

`--from-file` кладёт содержимое файла под ключ, равный имени файла (`nginx.conf`). Для файла `app.env` с парами `KEY=value`:

```text
$ kubectl -n learn-07 create configmap from-env --from-env-file=app.env
$ kubectl -n learn-07 get cm from-env -o jsonpath='{.data}'
{"GREETING":"hello","LOG_LEVEL":"debug"}
```

`--from-env-file` нельзя смешивать с `--from-file` и `--from-literal`:

```text
error: from-env-file cannot be combined with from-file or from-literal
```

В виде манифеста ConfigMap выглядит так:

```yaml
apiVersion: v1
kind: ConfigMap
metadata:
  name: app-config
data:
  MODE: prod
  TIMEOUT: "30"
  nginx.conf: |
    server { listen 80; }
```

Значения всегда строки: число `30` нужно писать в кавычках. Имена ключей — латинские буквы, цифры, `-`, `_`, `.`:

```text
error: "bad key" is not a valid key name for a ConfigMap: a valid config key must consist of alphanumeric characters, '-', '_' or '.' …
```

## Secret

Secret создаётся так же, но значения хранятся в base64:

```text
$ kubectl -n learn-07 create secret generic db --from-literal=username=admin --from-literal=password='S3cr3t!'
secret/db created
$ kubectl -n learn-07 get secret db -o yaml
data:
  password: UzNjcjN0IQ==
  username: YWRtaW4=
$ kubectl -n learn-07 get secret db -o jsonpath='{.data.password}' | base64 -d
S3cr3t!
```

> ⚠️ base64 — это кодировка, а не шифрование. Любой, кто может прочитать Secret, декодирует значение одной командой.

В манифесте удобнее поле `stringData`: значения пишутся открытым текстом, а API сохраняет их в `data` в base64.

```yaml
apiVersion: v1
kind: Secret
metadata: {name: db2}
stringData:
  token: plain-text-in-manifest
```

```text
$ kubectl -n learn-07 get secret db2 -o jsonpath='{.data.token}'
cGxhaW4tdGV4dC1pbi1tYW5pZmVzdA==
```

`kubectl describe secret` не показывает значения, только размеры:

```text
$ kubectl -n learn-07 describe secret db
Data
====
password:  7 bytes
username:  5 bytes
```

Тип по умолчанию — `Opaque` (произвольные данные). Манифест с `stringData` нельзя безопасно хранить в Git: значения лежат открытым текстом (см. [экспертную теорию](expert.ru.md#внешние-хранилища-секретов-и-альтернативы)).

## Как подключить к поду

**Код:** [`examples/03-app-pod.yaml`](code/examples/03-app-pod.yaml), [`examples/04-inside-the-pod.sh`](code/examples/04-inside-the-pod.sh)

Под, который использует оба объекта и тремя способами:

```yaml
apiVersion: v1
kind: Pod
metadata: {name: app}
spec:
  containers:
    - name: c
      image: alpine:3.22
      command: ["sh", "-c", "sleep 3600"]
      env:
        - name: APP_MODE
          valueFrom: {configMapKeyRef: {name: app-config, key: MODE}}
        - name: DB_PASSWORD
          valueFrom: {secretKeyRef: {name: db, key: password}}
      envFrom:
        - configMapRef: {name: from-env}
      volumeMounts:
        - {name: cfg, mountPath: /etc/cfg}
        - {name: sec, mountPath: /etc/sec, readOnly: true}
  volumes:
    - name: cfg
      configMap: {name: app-config}
    - name: sec
      secret: {secretName: db}
```

- `env` + `valueFrom` — одно значение под нужным именем переменной.
- `envFrom` — все ключи объекта сразу как переменные; можно задать `prefix`.
- `volumes` + `volumeMounts` — каждый ключ становится файлом.

### Переменные окружения

```text
$ kubectl -n learn-07 exec app -- env | grep -E "^(APP_MODE|DB_PASSWORD|LOG_LEVEL|GREETING)="
GREETING=hello
LOG_LEVEL=debug
APP_MODE=prod
DB_PASSWORD=S3cr3t!
```

Переменные из `envFrom` (`GREETING`, `LOG_LEVEL`) пришли из ConfigMap `from-env`. Секрет в переменной виден и в `/proc/1/environ`: `cat /proc/1/environ | tr '\0' '\n'` внутри контейнера показывает `DB_PASSWORD=S3cr3t!`.

### Файлы

```text
$ kubectl -n learn-07 exec app -- ls -la /etc/cfg
drwxrwxrwx .
drwxr-xr-x ..
drwxr-xr-x ..2026_11_22_18_24_28.326056211
lrwxrwxrwx ..data -> ..2026_11_22_18_24_28.326056211
lrwxrwxrwx MODE -> ..data/MODE
lrwxrwxrwx TIMEOUT -> ..data/TIMEOUT
lrwxrwxrwx nginx.conf -> ..data/nginx.conf
$ kubectl -n learn-07 exec app -- cat /etc/cfg/MODE
prod
```

Каждый ключ — файл (на самом деле символическая ссылка на `..data/<ключ>`; приём нужен для атомарного обновления). В нашем kind том ConfigMap смонтирован только для чтения (`ext4`), а том Secret — как `tmpfs` (в памяти), чтобы секрет не попадал на диск ноды:

```text
/dev/sdd on /etc/cfg type ext4 (ro,relatime)
tmpfs on /etc/sec type tmpfs (ro,relatime,size=32736456k,noswap)
```

## Сценарий: настройки и пароль магазина

Приложению `shop` нужны уровень журнала, файл флагов функций и пароль к базе. Уровень и пароль передаются переменными окружения, флаги монтируются файлом. Один манифест `cfg.yaml` создаёт ConfigMap, Secret и Pod (`stringData` позволяет писать пароль открытым текстом — API-сервер сам сохранит его в `data` в base64):

```yaml
apiVersion: v1
kind: ConfigMap
metadata: {name: shop-config}
data:
  LOG_LEVEL: info
  feature.flags: |
    new_checkout=false
---
apiVersion: v1
kind: Secret
metadata: {name: shop-db}
type: Opaque
stringData:
  DB_PASSWORD: s3cret-pass
---
apiVersion: v1
kind: Pod
metadata: {name: shop}
spec:
  containers:
    - name: app
      image: busybox:1.37
      imagePullPolicy: IfNotPresent
      command: ["sh", "-c", "sleep 3600"]
      env:
        - name: LOG_LEVEL
          valueFrom: {configMapKeyRef: {name: shop-config, key: LOG_LEVEL}}
        - name: DB_PASSWORD
          valueFrom: {secretKeyRef: {name: shop-db, key: DB_PASSWORD}}
      volumeMounts:
        - {name: cfg, mountPath: /etc/shop}
  volumes:
    - name: cfg
      configMap: {name: shop-config}
```

Затем в работающем Pod'е меняются значения ConfigMap, и через минуту проверяется, что увидело приложение (`show` печатает переменную `LOG_LEVEL`, файл `LOG_LEVEL` и файл флагов):

```text
$ kubectl -n learn-s07 apply -f cfg.yaml
configmap/shop-config created
secret/shop-db created
pod/shop created
$ show
env: info | file: info | flags: new_checkout=false
$ kubectl -n learn-s07 patch cm shop-config --type merge -p '{"data":{"LOG_LEVEL":"debug","feature.flags":"new_checkout=true\n"}}'
$ show        # сразу, через 15, 30 и 45 секунд
env: info | file: info | flags: new_checkout=false
$ show        # через 60 секунд
env: info | file: debug | flags: new_checkout=true
$ kubectl -n learn-s07 get secret shop-db -o jsonpath='{.data.DB_PASSWORD}'
czNjcmV0LXBhc3M=
$ kubectl -n learn-s07 get secret shop-db -o jsonpath='{.data.DB_PASSWORD}' | base64 -d
s3cret-pass
$ kubectl -n learn-s07 describe secret shop-db | tail -3
DB_PASSWORD:  11 bytes
```

### Разбор

- Переменная окружения `LOG_LEVEL` осталась `info` и через минуту: переменные окружения процесса задаются **один раз при старте** контейнера и не меняются. Чтобы приложение увидело новое значение, Pod нужно пересоздать (для Deployment — `kubectl rollout restart`).
- Файлы, смонтированные из ConfigMap, обновились: спустя около минуты `LOG_LEVEL` и `feature.flags` содержат новые значения. Kubelet периодически синхронизирует смонтированные тома, поэтому задержка до минуты и более — норма, а приложение должно уметь перечитывать файл.
- В проверке значения менялись за 60 секунд, но гарантии срока нет: задержка зависит от периода синхронизации kubelet и кеша.
- Secret не шифрует: значение в `data` — это `base64`, и `base64 -d` возвращает пароль. `describe secret` значений не показывает (только размер), но прочитать их может каждый, у кого есть право `get` на Secret. Защита строится правами доступа ([модуль 10](../10-namespaces-and-rbac/basics.ru.md)), шифрованием etcd и внешними хранилищами секретов.
- Пароль в Pod'е доступен как переменная окружения: он виден через `printenv` любому, кто может выполнить команду в контейнере, и может попасть в дампы и журналы приложения. Монтирование секрета файлом обычно безопаснее.

## Как выбрать способ передачи

Переменные окружения просты и поддерживаются любым приложением, но не обновляются без пересоздания Pod'а и попадают в дамп окружения. Файлы обновляются на лету, подходят для больших конфигураций (nginx, файлы флагов) и приложений, умеющих перечитывать конфигурацию по сигналу или таймеру. На практике небольшие значения и «пароли для старта» передают переменными, объёмные и изменяемые конфигурации — файлами. Если приложение читает конфигурацию только при старте, изменение ConfigMap требует перезапуска, и Deployment нужно перезапускать вместе с изменением (например, хешем конфигурации в аннотации шаблона Pod'а).

Отдельный вопрос — что хранить в кластере вообще. ConfigMap и Secret подходят для настроек среды. Данные приложения (заказы, пользователи) хранятся в базе или томах ([модуль 08](../08-storage/basics.ru.md)), а не в ConfigMap, объём которого ограничен 1 МиБ.

## Когда что использовать

| Данные | Объект | Способ | Почему |
|---|---|---|---|
| уровень журнала, режим | ConfigMap | переменная окружения | просто |
| конфигурационный файл (nginx.conf) | ConfigMap | том-файл | обновляется без пересоздания |
| пароль, токен, ключ | Secret | файл или переменная | доступ ограничивается правами |
| секреты в Git без раскрытия | Sealed Secrets, SOPS, External Secrets | зашифрованный манифест | в репозитории нет открытого текста |
| секреты с ротацией и аудитом | Vault, облачное хранилище | внешний оператор | централизованный контроль |
| данные приложения | база или том | — | ConfigMap ограничен 1 МиБ |

Сравнение: в Docker аналоги — `--env`, `--env-file` и Docker secrets; в twelve-factor подходе конфигурация живёт в окружении ([рецепт конфигурации на Python](../../../python/recipes/config-management/overview.ru.md)). Kubernetes добавляет раздельное хранение настроек и права доступа к ним.

## Попробуйте сами

1. Измените `LOG_LEVEL` в ConfigMap. Какое значение увидит переменная окружения в работающем Pod'е и когда?
2. Через сколько файл в томе покажет новое значение? Гарантирован ли срок?
3. Расшифруйте значение Secret командой из одной строки.
4. Как заставить Pod подхватить новое значение переменной?

<details>
<summary>Ответы</summary>

1. Прежнее (`info`) и никогда, пока Pod не пересоздан: переменные окружения задаются при старте контейнера.
2. В проверке — примерно через минуту (через 45 секунд ещё старое значение, через 60 новое). Срок не гарантирован: он зависит от периода синхронизации kubelet.
3. `kubectl get secret shop-db -o jsonpath='{.data.DB_PASSWORD}' | base64 -d` выводит `s3cret-pass`.
4. Пересоздать Pod: для отдельного Pod'а — удалить и применить заново, для Deployment — `kubectl rollout restart deploy/<имя>`.

</details>

## Ошибки новичка

- ❌ Считать Secret шифрованным → ✅ это base64; ограничивайте доступ RBAC и шифруйте etcd ([экспертная теория](expert.ru.md#шифрование-secret-в-etcd)).
- ❌ Писать число в ConfigMap без кавычек (`TIMEOUT: 30`) → ✅ значения строки: `"30"`.
- ❌ Хранить пароли в ConfigMap → ✅ пароли и токены — в Secret.
- ❌ Ждать, что переменные окружения обновятся после правки ConfigMap → ✅ переменные фиксируются при старте контейнера ([продвинутая теория](advanced.ru.md#обновление-значений)).
- ❌ Коммитить манифест Secret с `stringData` в Git → ✅ использовать внешнее хранилище секретов или шифрование (Sealed Secrets, SOPS).

## Итоги

- ConfigMap хранит несекретные настройки, Secret — секретные; оба отделяют конфигурацию от образа.
- В Pod значения попадают переменными окружения (фиксируются при старте) или файлами (обновляются примерно за минуту).
- Secret кодирует значения в base64, но не шифрует: защита — права доступа, шифрование etcd и внешние хранилища.
- Для приложений, читающих конфигурацию только при старте, изменение требует перезапуска Pod'ов.
- Большие и изменяемые данные в ConfigMap не хранят: лимит 1 МиБ.

**Дальше:** Pod'ы одноразовы, и данные внутри них исчезают вместе с ними. [Модуль 08](../08-storage/basics.ru.md) показывает тома и PersistentVolumeClaim для постоянного хранения.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — обновление, `subPath`, `immutable`, отсутствующие ссылки
- Следующий модуль: [08 · Хранилище](../08-storage/overview.ru.md)
- Предыдущий модуль: [06 · Service и сеть](../06-services/overview.ru.md)
- В других треках: [DI, конфигурация и логирование в C#](../../../csharp/modules/13-di-config-logging/overview.ru.md)

## Источники

- [ConfigMaps](https://kubernetes.io/docs/concepts/configuration/configmap/)
- [Secrets](https://kubernetes.io/docs/concepts/configuration/secret/)
- [Configure a Pod to Use a ConfigMap](https://kubernetes.io/docs/tasks/configure-pod-container/configure-pod-configmap/)
- [Distribute Credentials Securely Using Secrets](https://kubernetes.io/docs/tasks/inject-data-application/distribute-credentials-secure/)
- [Good practices for Kubernetes Secrets](https://kubernetes.io/docs/concepts/security/secrets-good-practices/)
