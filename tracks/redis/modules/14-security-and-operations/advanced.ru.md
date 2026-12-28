---
title: "Безопасность и эксплуатация: продвинутый уровень"
lang: ru
track: redis
kind: module
doc: advanced
slug: 14-security-and-operations
part: 3
tags: [redis, security, acl, aclfile, tls, mtls, configuration, monitoring, hotkeys]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Безопасность и эксплуатация: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~4 ч

Все выводы получены на Redis 8.12.2 и redis-py 8.2.0. Примеры меняют права и конфигурацию — только в учебных контейнерах.

## Категории команд

Права на команды удобно выдавать категориями. `ACL CAT` показывает их список, а `ACL CAT категория` — команды категории:

```text
> ACL CAT
 1) "keyspace"   2) "read"       3) "write"      4) "set"        5) "sortedset"
 6) "list"       7) "hash"       8) "string"     9) "array"     10) "bitmap"
11) "hyperloglog" 12) "geo"     13) "stream"    14) "pubsub"    15) "admin"
16) "fast"      17) "slow"      18) "blocking"  19) "dangerous" 20) "connection"
21) "transaction" 22) "scripting" 23) "bloom"   24) "cuckoo"    25) "cms"
26) "topk"      27) "tdigest"   28) "search"    29) "timeseries" 30) "json"
```

Категории Redis 8 включают и модули: `json`, `search`, `timeseries`, `bloom`, `cuckoo`, `cms`, `topk`, `tdigest`. Категория `@dangerous` содержит, например, `slowlog|get`, `bgrewriteaof`, `cluster|*` и команды `ACL`. Исключая её (`-@dangerous`), вы запрещаете их разом.

## Ключи: чтение и запись отдельно

Шаблон `~app:*` даёт и чтение, и запись. Для разделения есть `%R~` (только чтение) и `%W~` (только запись):

```text
> ACL SETUSER rw on >p %R~ro:* %W~wo:* ~rw:* +@all -@dangerous allchannels
OK
```

Проверка под этим пользователем:

```text
> SET ro:1 x        (error) No permissions to access a key
> GET ro:1          (nil)
> SET wo:1 x        OK
> GET wo:1          (error) No permissions to access a key
> SET rw:1 x        OK
> GET rw:1          "x"
```

В `ro:*` можно читать, но не писать; в `wo:*` — писать, но не читать. Без правил для ключей (только `+get`) любое обращение к ключу отвергается: `GET x` для пользователя без `~шаблона` дал `No permissions to access a key`.

## Каналы Pub/Sub

Права на каналы задаются `&шаблон`; `allchannels` разрешает все, `resetchannels` сбрасывает:

```text
> ACL SETUSER ps on >p ~* +@all resetchannels &news:*
> PUBLISH news:1 hi       (integer) 0
> PUBLISH other hi        (error) No permissions to access a channel
```

По умолчанию (при Redis 8) у нового пользователя доступа к каналам нет. Подробнее о Pub/Sub — [модуль 08](../08-pubsub-and-streams/overview.ru.md).

## Пароли

У пользователя может быть несколько паролей, что удобно при ротации:

```text
> ACL SETUSER multi on >p1 >p2 ~* +@read
> ACL SETUSER multi <p1                  удалить пароль p1
> ACL SETUSER pw resetpass               удалить все пароли
```

Вместо открытого пароля можно указать его хэш SHA-256 с префиксом `#`: `ACL SETUSER x on #<64 hex-символа>`. Redis всё равно хранит и показывает только хэши: для `s3cret` это `1ec1c26b50d5d3c58d9583181af8076655fe00756bf7285940ba3670f99fcba0`, и он совпадает с `SHA-256("s3cret")`. Такой способ позволяет держать в конфигурации хэши, а не пароли. Если после `resetpass` пароль не задан, а `nopass` не указан, войти нельзя (в `ACL GETUSER` список `passwords` пуст). `ACL GENPASS` выдаёт случайный пароль (64 hex-символа по умолчанию).

## Селекторы

**Селектор** — отдельный набор правил в скобках: он разрешает операции, которые не разрешены основным набором. Каждый селектор — это самостоятельная пара «команды + ключи»:

```text
> ACL SETUSER sel on >p (~a:* +get) (~b:* +set)
> ACL GETUSER sel
... commands: "-@all", keys: "",
    selectors: [ [commands "-@all +get", keys "~a:*"],
                 [commands "-@all +set", keys "~b:*"] ]
```

Пользователь `sel` может `GET` только ключи `a:*` и `SET` только ключи `b:*`, а `SET` ключа `a:*` не может. Без селекторов такое не выразить: общий набор правил применил бы `+get +set` ко всем шаблонам сразу.

## Файл ACL: `aclfile`

Пользователей, созданных командами, Redis по умолчанию не сохраняет: после перезапуска они исчезнут. Для постоянства задают файл:

```text
# users.acl
user default off
user admin on >adminpw ~* &* +@all
user app on >apppw ~app:* +@read +@write +ping
```

Сервер запускают с `aclfile /conf/users.acl`. Тогда:

```text
> ACL LIST
1) "user admin on sanitize-payload #5fcf82bc... ~* &* +@all"
2) "user app on sanitize-payload #71d3d4e3... ~app:* resetchannels -@all +@read +@write +ping"
3) "user default off sanitize-payload resetchannels -@all"
> ACL SETUSER tmp on >t ~t:* +get
OK
> ACL LOAD
OK                      перечитать файл: пользователь tmp пропал
> ACL SETUSER tmp on >t ~t:* +get
> ACL SAVE
OK                      записать текущих пользователей в файл
```

`ACL LOAD` заменяет текущих пользователей содержимым файла, поэтому несохранённые изменения исчезают (после `ACL LOAD` пользователь `tmp` пропал). `ACL SAVE` записывает пользователей в файл (после неё в `users.acl` появилась строка `user tmp ...` с хэшем пароля). Так можно управлять доступом во время работы, не перезапуская сервер.

В этом файле `default` отключён. Клиент без учётных данных получает отказ при подключении (в redis-py при рукопожатии: `HELLO must be called with the client already authenticated…`).

## TLS

**TLS** шифрует трафик и подтверждает подлинность сервера (и по желанию клиента). Сервер запускают с отдельным TLS-портом; обычный порт можно отключить (`--port 0`):

```text
redis-server --port 0 --tls-port 6380 \
  --tls-cert-file /certs/srv.crt --tls-key-file /certs/srv.key \
  --tls-ca-cert-file /certs/ca.crt --tls-auth-clients no --requirepass tlspass
```

`CONFIG GET port` вернул `0`, а `tls-port` — `6380`. Подключение из redis-py:

```python
import redis
t = redis.Redis(host="localhost", port=6391, password="tlspass",
                ssl=True, ssl_ca_certs="tls/ca.crt")
print(t.ping())
```

```text
True
```

Варианты и результаты:

| Подключение | Результат |
|---|---|
| `ssl=True, ssl_ca_certs="ca.crt"` | `True` |
| `ssl=True` без `ssl_ca_certs` (ЦС не из системного хранилища) | `CERTIFICATE_VERIFY_FAILED … self-signed certificate in certificate chain` |
| `ssl=True, ssl_cert_reqs="none"` | `True`, но проверка сертификата отключена: так нельзя на проде |
| `host="127.0.0.1"` с сертификатом, у которого в SAN есть `IP:127.0.0.1` | `True` |
| неверный пароль | `invalid username-password pair or user is disabled` |
| обычное подключение без TLS к TLS-порту | `redis-cli` вернул `I/O error` |

Сертификат должен содержать адрес, по которому вы подключаетесь, в поле SAN (`subjectAltName`). Современный Python (в проверке — 3.15) проверяет цепочку строго: сертификат ЦС должен иметь расширения `basicConstraints` (`CA:TRUE`) и `keyUsage` (`keyCertSign`), иначе ошибка `CA cert does not include key usage extension`.

**Взаимная аутентификация** (mTLS): сервер с `--tls-auth-clients yes` требует клиентский сертификат:

```python
m = redis.Redis(host="localhost", port=6391, ssl=True, ssl_ca_certs="tls/ca.crt",
                ssl_certfile="tls/cli.crt", ssl_keyfile="tls/cli.key")
print(m.ping())           # True
```

Клиент без сертификата получил `TLSV13_ALERT_CERTIFICATE_REQUIRED`. Параметр `tls-auth-clients-user` позволяет сопоставлять сертификат с пользователем ACL (по умолчанию `off`).

> ⚠️ Проверить: допустимые значения `tls-auth-clients-user` и порядок сопоставления сертификата с пользователем ACL (по документации); здесь подтверждено только значение по умолчанию `off`.

Остальные параметры TLS (`tls-protocols`, `tls-ciphers`, `tls-replication`, `tls-cluster`) по умолчанию пусты или `no`; репликация и кластер используют TLS, только если включены `tls-replication yes` и `tls-cluster yes`.

## Управление конфигурацией

- `CONFIG GET шаблон` читает параметры, `CONFIG SET` меняет их на лету. Часть параметров неизменяема: `CONFIG SET io-threads 4` отвечает `can't set immutable config`. Неверное значение возвращает список допустимых.
- `CONFIG REWRITE` записывает текущие параметры обратно в файл конфигурации. Redis дописал блок `# Generated by CONFIG REWRITE` с изменённым `maxmemory 100mb` и каталогом `dir "/data"`; в файл попали и строки `loadmodule …` для встроенных модулей (они нужны, чтобы модули загружались при следующем запуске).
- `enable-debug-command` и `enable-protected-configs` по умолчанию `no`: `DEBUG` и защищённые параметры отключены. Включать их стоит только на тестовом сервере.
- Секреты (`requirepass`, пароли TLS-ключа `tls-key-file-pass`) не пишите в командную строку: они видны в списке процессов. Передавайте файл конфигурации с ограниченными правами или секрет платформы.

## Мониторинг

`INFO` разбит на секции: `Server`, `Clients`, `Memory`, `Persistence`, `Threads`, `Stats`, `Replication`, `CPU`, `Hotkeys`, `Modules`, `Errorstats`, `Cluster`, `Keyspace`, `Keysizes`. Полезные счётчики:

| Секция | Поля |
|---|---|
| `Stats` | `keyspace_hits`, `keyspace_misses` (доля попаданий кэша), `rejected_connections`, `expired_keys`, `evicted_keys`, `total_connections_received` |
| `Persistence` | `loading`, `rdb_last_save_time`, `rdb_last_bgsave_status`, `aof_enabled` |
| `Replication` | `role`, `connected_slaves`, `master_failover_state` |
| `Clients` | `connected_clients`, `blocked_clients`, `maxclients` (10000) |
| `Threads` | нагрузка по потокам ввода-вывода: `io_thread_0:clients=2,reads=128,writes=116` |
| `Keysizes` | распределение размеров значений: `db0_distrib_strings_sizes:1=1` |
| `Errorstats` | число ошибок по типам |

`redis-cli --stat` печатает сводку раз в секунду, `redis-cli --latency` измеряет задержку ответа (в проверке: минимум 0,074, максимум 0,725, среднее 0,159 мс).

`CLIENT LIST` показывает клиентов: адрес, имя (`CLIENT SETNAME worker-1` задаёт его), пользователя (`user=admin`), возраст, последнюю команду, память, номер потока ввода-вывода. Библиотека передаёт своё имя (`lib-name=redis-py lib-ver=8.2.0`). `CLIENT KILL` разрывает соединения.

### `HOTKEYS`: самые «горячие» ключи

В Redis 8.6 добавлена команда `HOTKEYS` для поиска ключей, которые больше всего нагружают процессор и сеть. Сначала запускают сбор, затем читают результат:

```text
> HOTKEYS START METRICS 2 CPU NET COUNT 5
OK
... нагрузка: 300 GET hot1, 100 SET hot2 1, один GET cold ...
> HOTKEYS GET
tracking-active              1
sample-ratio                 1
selected-slots               0 16383
total-cpu-time-user-ms       89
total-net-bytes              11928
by-cpu-time-us               hot1 304, hot2 298, cold 2
by-net-bytes                 hot1 8400, hot2 3500, cold 28
> HOTKEYS STOP
> HOTKEYS RESET
```

Метрики — по времени процессора (`CPU`, микросекунды) и по трафику (`NET`, байты). Параметры: `COUNT k` (размер топа, по умолчанию 10), `DURATION` в секундах (0 — до остановки), `SAMPLE ratio` (учитывать ключи с вероятностью 1/ratio) и `SLOTS` в кластере. `STOP` останавливает сбор, результат остаётся доступным, `RESET` освобождает память. В отличие от `MONITOR`, это сводка, а не поток всех команд.

## Лучшие практики

- Сначала сетевая изоляция, затем ACL, затем TLS; каждый слой дополняет остальные.
- Каждому приложению — свой пользователь с минимальными категориями, префиксами ключей и каналов; администратору — отдельный.
- Храните пользователей в `aclfile`; отслеживайте `ACL LOG`.
- Периодически ротируйте пароли (несколько паролей на пользователя помогают сделать это без остановки).
- Проверяйте цепочку сертификатов и имя хоста; не отключайте проверку на проде.
- Включайте `DEBUG` и защищённые параметры только в тестовой среде.
- Следите за `keyspace_hits`/`misses`, `evicted_keys`, `rejected_connections`, `used_memory`, задержками.

## Частые ошибки

- ❌ Считать, что созданные через `ACL SETUSER` пользователи переживут перезапуск → ✅ `aclfile` и `ACL SAVE`.
- ❌ Ожидать, что `ACL LOAD` объединит файл с текущим состоянием → ✅ он заменяет его.
- ❌ Отключать проверку сертификата, чтобы «заработало» → ✅ исправить ЦС и SAN.
- ❌ Писать пароли в аргументы запуска → ✅ файл конфигурации или секрет платформы.
- ❌ Выдавать `@all` всем приложениям → ✅ минимум прав.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [08 · Pub/Sub и Streams](../08-pubsub-and-streams/overview.ru.md); [09 · Репликация и Sentinel](../09-replication-and-sentinel/overview.ru.md); [13 · Производительность и память](../13-performance-and-memory/overview.ru.md).
- [Kubernetes](../../../kubernetes/overview.ru.md): секреты и сетевые политики.

## Источники

- [ACL](https://redis.io/docs/latest/operate/oss_and_stack/management/security/acl/), [TLS](https://redis.io/docs/latest/operate/oss_and_stack/management/security/encryption/)
- [Конфигурация](https://redis.io/docs/latest/operate/oss_and_stack/management/config/), [`INFO`](https://redis.io/docs/latest/commands/info/), [`CLIENT LIST`](https://redis.io/docs/latest/commands/client-list/)
- [`HOTKEYS`](https://redis.io/docs/latest/commands/hotkeys/)
