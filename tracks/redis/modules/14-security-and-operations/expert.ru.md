---
title: "Безопасность и эксплуатация: экспертный уровень"
lang: ru
track: redis
kind: module
doc: expert
slug: 14-security-and-operations
part: 3
tags: [redis, security, acl, tls, configuration, monitoring, hotkeys, upgrades, interview]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Безопасность и эксплуатация: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Экспертный** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая](basics.ru.md) и [продвинутая](advanced.ru.md) теория · **Время:** ~3 ч

Все примеры запущены на Redis 8.12.2 и redis-py 8.2.0.

## Справочник

### Правила `ACL SETUSER`

| Правило | Значение |
|---|---|
| `on`, `off` | включить / отключить пользователя |
| `>пароль`, `<пароль` | добавить / удалить пароль |
| `#хэш`, `!хэш` | добавить / удалить пароль по хэшу SHA-256 (64 hex-символа) |
| `nopass`, `resetpass` | любой пароль не нужен / удалить все пароли |
| `~шаблон` | ключи для чтения и записи |
| `%R~шаблон`, `%W~шаблон` | ключи только для чтения / только для записи |
| `allkeys`, `resetkeys` | все ключи / сбросить шаблоны ключей |
| `&шаблон`, `allchannels`, `resetchannels` | каналы Pub/Sub |
| `+команда`, `-команда`, `+@категория`, `-@категория` | права на команды |
| `+команда|подкоманда` | разрешить подкоманду |
| `(правила)` | селектор |
| `clearselectors` | удалить селекторы |
| `reset` | сбросить пользователя к исходному состоянию |
| `sanitize-payload`, `skip-sanitize-payload` | проверка полезной нагрузки `RESTORE` |

> ⚠️ Проверить: правила `#`, `!`, `+команда|подкоманда`, `clearselectors`, `reset`, `skip-sanitize-payload`, `allkeys`, `resetkeys` сверены по документации, но не запускались (запускались `on`, `>`, `<`, `nopass`, `resetpass`, `~`, `%R~`, `%W~`, `&`, `allchannels`, `resetchannels`, `+`, `-`, `+@`, `-@`, `(…)`, `#`).

### Команды `ACL`

`ACL LIST`, `USERS`, `GETUSER`, `SETUSER`, `DELUSER`, `WHOAMI`, `CAT`, `GENPASS`, `LOG [n|RESET]`, `DRYRUN`, `LOAD`, `SAVE`.

### Параметры безопасности (значения по умолчанию на 8.12.2)

| Параметр | По умолчанию |
|---|---|
| `bind` | `* -::*` |
| `protected-mode` | `no` (в образе `redis:8`) |
| `requirepass` | пусто |
| `aclfile` | пусто |
| `acllog-max-len` | `128` |
| `enable-debug-command` | `no` |
| `enable-protected-configs` | `no` |
| `port` / `tls-port` | `6379` / `0` |
| `tls-auth-clients` | `yes` по документации; `no` при явной настройке в примере |
| `tls-auth-clients-user` | `off` |
| `tls-replication`, `tls-cluster` | `no` |
| `tls-session-caching` | `yes` |
| `tls-session-cache-size`, `tls-session-cache-timeout` | `20480`, `300` |
| `tls-prefer-server-ciphers` | `no` |
| `maxclients` | `10000` |

> ⚠️ Проверить: значение `tls-auth-clients` по умолчанию (в примере оно было задано явно).

Полный список параметров TLS, полученный от сервера: `tls-port`, `tls-cert-file`, `tls-key-file`, `tls-key-file-pass`, `tls-ca-cert-file`, `tls-ca-cert-dir`, `tls-client-cert-file`, `tls-client-key-file`, `tls-client-key-file-pass`, `tls-dh-params-file`, `tls-protocols`, `tls-ciphers`, `tls-ciphersuites`, `tls-groups`, `tls-prefer-server-ciphers`, `tls-session-caching`, `tls-session-cache-size`, `tls-session-cache-timeout`, `tls-auth-clients`, `tls-auth-clients-user`, `tls-expected-peer-name`, `tls-replication`, `tls-cluster`.

## Внутреннее устройство

### Хранение паролей

`ACL GETUSER` и `ACL LIST` показывают только SHA-256 пароля. Хэш пароля `s3cret` — `1ec1c26b50d5d3c58d9583181af8076655fe00756bf7285940ba3670f99fcba0`, и он совпадает с результатом `hashlib.sha256(b"s3cret").hexdigest()`. Хэш без соли — он защищает от случайного показа пароля, а не от подбора словарём: используйте длинные случайные пароли (`ACL GENPASS`).

### Порядок правил

Правила команд читаются слева направо, у нового пользователя в начале стоит `-@all`. Поэтому `ACL SETUSER app +@read +@write -@dangerous +set` даёт `-@all +@read +@write -@dangerous +set`. После перестановки результат другой. Правила ключей и каналов накапливаются; `resetkeys`, `resetchannels` и `reset` очищают их.

### Селекторы

Селектор — независимый набор «команды + ключи + каналы». Операция разрешена, если её разрешает основной набор **или** хотя бы один селектор. Основной набор пользователя `sel` в примере пуст (`-@all`, ключей нет), а разрешения дают два селектора: `GET a:1` проходит, `SET b:1` проходит, `SET a:1` и `GET b:1` — нет.

### Журнал `ACL LOG`

Повторяющиеся отказы одного типа объединяются в одну запись с растущим `count` (при серии неудачных входов записей не стало больше, а `count` достиг 11). Клиент указан в поле `client-info`.

### TLS и Python

При подключении клиент проверяет цепочку до доверенного ЦС и соответствие имени хоста содержимому SAN сертификата. Python 3.15 дополнительно требует у сертификата ЦС расширения `basicConstraints` и `keyUsage`; самоподписанный ЦС без них даёт `CA cert does not include key usage extension`.

## Подвохи

### 1. `ACL SETUSER default off` запирает сервер

После отключения `default` новые подключения получают отказ (`NOAUTH Authentication required`), даже `redis-cli`, которым вы пытаетесь вернуть доступ. Уже установленное соединение продолжало работать, но когда оно закрылось, пришлось перезапускать контейнер. Всегда создавайте администратора и проверяйте вход, прежде чем отключать `default`.

### 2. `ACL LOAD` заменяет, а не дополняет

Пользователь `tmp`, созданный командой и не сохранённый, исчез после `ACL LOAD`. Для постоянства вызывайте `ACL SAVE`.

### 3. `CONFIG REWRITE` дописывает модули

После `CONFIG SET maxmemory 100mb` и `CONFIG REWRITE` в файле появились `dir "/data"`, `maxmemory 100mb`, `latency-tracking-info-percentiles 50 99 99.9` и строки `loadmodule …` для встроенных модулей. Файл стал зависимым от путей этого образа: проверьте его перед переносом.

### 4. `@dangerous` включает `ACL`

Пользователь с `-@dangerous` не может выполнить даже `ACL WHOAMI` (`no permissions to run the 'acl|whoami' command`) и `CONFIG GET`, `KEYS`, `FLUSHALL`.

### 5. Права на ключ и на команду — разные ошибки

`GET other` → `No permissions to access a key`; `FLUSHALL` → `User app has no permissions to run the 'flushall' command`. Для подкоманд указывается полное имя (`config|get`).

### 6. `%R~` и `%W~`

Для `%R~ro:*` команда `GET ro:1` проходит, а `SET ro:1` — нет; для `%W~wo:*` наоборот. Команда, которой нужны и чтение, и запись, требует обоих.

### 7. Нет `~шаблона` — нет доступа к ключам

Пользователь `nk` с `+get`, но без шаблонов ключей, не смог выполнить `GET x`.

### 8. Каналы по умолчанию закрыты

`PUBLISH other hi` для пользователя с `&news:*` вернул `No permissions to access a channel`, а `PUBLISH news:1 hi` прошёл. Новый пользователь без `&…` не имеет доступа ни к одному каналу.

### 9. `AUTH` с паролем без настроенного пароля

```text
> AUTH wrong
(error) ERR AUTH <password> called without any password configured for the default user. Are you sure your configuration is correct?
```

### 10. Нельзя удалить `default`

`ACL DELUSER default` → `The 'default' user cannot be removed`.

### 11. Подключение без TLS к TLS-порту

`redis-cli` без `--tls` на TLS-порту получил `I/O error`: сервер ждёт рукопожатия TLS.

### 12. Имя хоста и SAN

Сертификат со SAN `DNS:localhost,IP:127.0.0.1` принят и для `localhost`, и для `127.0.0.1`. Сертификат без нужного адреса в SAN отвергается клиентом.

### 13. Опасная лёгкость: `ssl_cert_reqs="none"`

Отключает проверку сертификата, соединение «работает», но защиты от подмены нет.

### 14. `HOTKEYS RESET` только после остановки

По справке команды `RESET` освобождает память, и сбор должен быть остановлен (`STOP`); результаты после `RESET` недоступны.

### 15. `HOTKEYS` учитывает и записи

В примере `SET hot2` (100 раз) набрал почти столько же процессорного времени (298 мкс), сколько `GET hot1` (300 раз, 304 мкс): запись дороже чтения.

## Обновления и эксплуатационные операции

Типичный порядок обновления версии с репликацией ([модуль 09](../09-replication-and-sentinel/overview.ru.md)): сначала обновить реплики, затем выполнить плановое переключение (`FAILOVER`), обновить прежний мастер. Перед этим проверить совместимость конфигурации и формата RDB/AOF.

> ⚠️ Проверить: рекомендованный порядок и ограничения совместимости между версиями (по заметкам о выпуске нужной версии); процедура здесь не запускалась.

Резервные копии и восстановление — [модуль 06](../06-persistence/overview.ru.md). Для проверки состояния перед и после обновления сравните `INFO` (`redis_version`, `role`, `master_link_status`), число ключей (`DBSIZE`) и `keyspace_hits`/`misses`.

## Компромиссы и альтернативы

| Решение | Выигрыш | Цена |
|---|---|---|
| ACL с минимальными правами | ограничение ущерба при утечке пароля | настройка и сопровождение пользователей |
| `aclfile` | пользователи переживают перезапуск | дополнительный файл со сведениями о доступе |
| TLS | шифрование и проверка сервера | нагрузка на процессор, управление сертификатами |
| mTLS | проверка клиента | выпуск и ротация клиентских сертификатов |
| Отдельная сеть / firewall | исключает доступ извне | не защищает от внутренних клиентов |
| `HOTKEYS` вместо `MONITOR` | сводка без потока всех команд | нужно запускать вручную и интерпретировать |

## Вопросы с собеседований

<details>
<summary>1. Какой доступ даёт свежий Redis и как его закрыть?</summary>

Пользователь `default` без пароля с правами на все ключи, каналы и команды. Закрывают сеть (`bind`, firewall), создают пользователей ACL с минимальными правами и отключают или защищают `default`, добавляют TLS.
</details>

<details>
<summary>2. Как устроена строка `~app:* &chan:* +@read -@dangerous` в ACL?</summary>

Шаблон ключей (чтение и запись), шаблон каналов, разрешённая категория команд и запрещённая. Команды читаются слева направо: сначала `-@all`, затем перечисленные правила.
</details>

<details>
<summary>3. Как проверить права пользователя, не выполняя команду?</summary>

`ACL DRYRUN пользователь команда аргументы`: `OK` или причина отказа.
</details>

<details>
<summary>4. Чем отличаются отказ по ключу и отказ по команде?</summary>

`No permissions to access a key` — ключ не подходит под шаблоны пользователя; `User … has no permissions to run the '…' command` — команда не разрешена. Для подкоманд в сообщении полное имя (`config|get`).
</details>

<details>
<summary>5. Как хранятся пароли ACL?</summary>

Как SHA-256 без соли; `ACL GETUSER` показывает хэш. Пароль можно задать и сразу хэшем с префиксом `#`.
</details>

<details>
<summary>6. Для чего нужны селекторы?</summary>

Чтобы выдать несколько независимых пар «команды + ключи»: например, `GET` только ключей `a:*` и `SET` только ключей `b:*`. В одном наборе правил такого не выразить.
</details>

<details>
<summary>7. В чём разница между `ACL SAVE` и `ACL LOAD`?</summary>

`ACL SAVE` записывает текущих пользователей в `aclfile`, `ACL LOAD` заменяет текущих пользователей содержимым файла (несохранённые изменения теряются).
</details>

<details>
<summary>8. Почему нельзя просто отключить пользователя `default`?</summary>

Новые подключения без учётных данных получат отказ, и без другого пользователя с правами администратора вы потеряете управление. Сначала создайте и проверьте администратора.
</details>

<details>
<summary>9. Что нужно, чтобы клиент Python подключился к серверу с TLS?</summary>

`ssl=True` и `ssl_ca_certs` с сертификатом ЦС; сертификат сервера должен содержать нужное имя или адрес в SAN, а у ЦС — корректные расширения. Для mTLS добавляют `ssl_certfile` и `ssl_keyfile`.
</details>

<details>
<summary>10. Что делает `tls-auth-clients yes`?</summary>

Сервер требует от клиента сертификат, подписанный доверенным ЦС. Клиент без сертификата получает `TLSV13_ALERT_CERTIFICATE_REQUIRED`.
</details>

<details>
<summary>11. Как найти ключи, которые больше всего нагружают сервер?</summary>

`HOTKEYS START METRICS 2 CPU NET`, дать нагрузке поработать, `HOTKEYS GET` (разбивка по процессорному времени и сетевым байтам), затем `STOP` и `RESET`. Для разбора команд есть также `SLOWLOG`, `INFO commandstats`.
</details>

<details>
<summary>12. Почему не стоит передавать пароль в аргументах запуска?</summary>

Аргументы видны в списке процессов и в истории оболочки. Используйте файл конфигурации с ограниченными правами или секрет платформы.
</details>

<details>
<summary>13. Что показывает `ACL LOG`?</summary>

Отказы: причину (`command`, `key`, `channel`, `auth`), объект, пользователя, число повторений и сведения о клиенте. Неудачные входы тоже попадают сюда.
</details>

## Шпаргалка

```text
ACL SETUSER name on >pw ~prefix:* &chan:* +@read +@write -@dangerous
ACL GETUSER name · ACL LIST · ACL DRYRUN name CMD args · ACL LOG [n|RESET]
ACL SAVE · ACL LOAD · ACL GENPASS · ACL DELUSER name
redis-server --tls-port 6380 --port 0 --tls-cert-file … --tls-key-file … --tls-ca-cert-file …
CONFIG GET/SET/REWRITE · INFO [section] · CLIENT LIST/SETNAME/KILL
HOTKEYS START METRICS 2 CPU NET COUNT 5 · HOTKEYS GET · HOTKEYS STOP · HOTKEYS RESET
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md); проверка знаний: [квиз](quiz.ru.md), [упражнения](exercises.ru.md).
- [06 · Персистентность](../06-persistence/overview.ru.md); [09 · Репликация и Sentinel](../09-replication-and-sentinel/overview.ru.md); [15 · Внутреннее устройство](../15-internals/overview.ru.md).

## Источники

- [ACL](https://redis.io/docs/latest/operate/oss_and_stack/management/security/acl/), [Security](https://redis.io/docs/latest/operate/oss_and_stack/management/security/), [TLS](https://redis.io/docs/latest/operate/oss_and_stack/management/security/encryption/)
- [`ACL SETUSER`](https://redis.io/docs/latest/commands/acl-setuser/), [`HOTKEYS`](https://redis.io/docs/latest/commands/hotkeys/), [`CONFIG REWRITE`](https://redis.io/docs/latest/commands/config-rewrite/)
