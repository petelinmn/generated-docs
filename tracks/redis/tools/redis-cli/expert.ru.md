---
title: "redis-cli: экспертный уровень"
lang: ru
track: redis
kind: library
doc: expert
slug: redis-cli
part: 2
tags: [redis-cli, redis, resp, acl, rdb, cluster, lua]
versions: "Redis 8.12.2; redis-cli 8.12.2"
status: draft
updated: 2026-12-10
---

# redis-cli: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Экспертный** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая](basics.ru.md) и [продвинутая](advanced.ru.md) теория; [14 · Безопасность и эксплуатация](../../modules/14-security-and-operations/overview.ru.md) · **Время:** ~2 ч

Все выводы получены на Redis 8.12.2 и redis-cli 8.12.2 в оболочке контейнера `learn-redis`. Полный список флагов — `redis-cli --help`; ниже он сгруппирован по назначению.

## Справочник

### Подключение и аутентификация

| Флаг | Что делает | По умолчанию |
|---|---|---|
| `-h <host>`, `-p <port>` | адрес и порт | `127.0.0.1`, `6379` |
| `-s <socket>` | Unix-сокет | — |
| `-u <uri>` | `redis://[user:pass@]host:port/db`, `rediss://` — TLS | — |
| `-n <db>` | номер базы | `0` |
| `-a <password>`, `--pass` | пароль (печатает предупреждение) | — |
| `--user <name>` | имя пользователя ACL (вместе с `-a`) | `default` |
| `--askpass` | прочитать пароль из stdin без отображения; важнее `-a` и `REDISCLI_AUTH` | — |
| `--no-auth-warning` | не печатать предупреждение о пароле в командной строке | — |
| `-t <seconds>` | тайм-аут подключения (дробный) | `0` — без ограничения (зависит от ОС) |
| `--name <name>` | имя клиента (`CLIENT SETNAME`) | — |
| `-2`, `-3` | протокол RESP2 или RESP3 | RESP2 (RESP3 с `--json`) |
| `-c` | режим кластера: следовать перенаправлениям `MOVED`/`ASK` | выкл. |
| `-4`, `-6` | предпочитать IPv4 или IPv6 при разрешении имени | — |
| `--tls`, `--sni`, `--cacert`, `--cacertdir`, `--insecure`, `--cert`, `--key`, `--tls-ciphers`, `--tls-ciphersuites` | TLS | выкл. |

### Ввод и выполнение

| Флаг | Что делает | По умолчанию |
|---|---|---|
| `-r <n>` | повторить команду `n` раз (`-1` — бесконечно) | 1 |
| `-i <seconds>` | пауза между повторами; в `--scan`, `--bigkeys` — пауза на каждые 100 `SCAN` | 0 |
| `-x` | последний аргумент — из stdin | — |
| `-X <tag>` | аргумент, равный `<tag>`, — из stdin | — |
| `-e` | ненулевой код возврата при ошибке команды | выкл. |
| `--quoted-input` | аргументы — строки в кавычках с экранированием (`"a\x00b"`) | выкл. |
| `--eval <file>` | выполнить скрипт Lua: `ключи , аргументы` | — |
| `--ldb`, `--ldb-sync-mode` | отладчик Lua (с `--eval`); sync-режим блокирует сервер | — |
| `--pipe`, `--pipe-timeout <s>` | массовая загрузка RESP из stdin | тайм-аут 30 с |

### Формат вывода

| Флаг | Что делает |
|---|---|
| `--raw` / `--no-raw` | сырой или форматированный вывод (по умолчанию: tty → форматированный) |
| `-d <delim>` | разделитель элементов ответа в сыром режиме (`\n`) |
| `-D <delim>` | разделитель между ответами в сыром режиме (`\n`) |
| `--csv` | CSV |
| `--json`, `--quoted-json` | JSON; второй выводит строки только ASCII-символами с экранированием |
| `--show-pushes yes\|no` | печатать push-сообщения RESP3 (по умолчанию — если stdout tty) |
| `--verbose` | подробный режим |

### Режимы диагностики и обслуживания

| Режим | Что делает | Важные параметры |
|---|---|---|
| `--scan` | ключи через `SCAN` | `--pattern`, `--quoted-pattern`, `--count` (10) |
| `--bigkeys` | самый большой ключ каждого типа по числу элементов | `-i` |
| `--memkeys` | то же по памяти (`MEMORY USAGE`) | `--memkeys-samples <n>` |
| `--keystats` | топ по памяти, перцентили, сводка по типам | `--top <n>` (10), `--cursor <n>`, `--keystats-samples` |
| `--hotkeys` | самые частые ключи (только с политикой LFU) | — |
| `--stat` | строка статистики раз в секунду | `-i` |
| `--latency`, `--latency-history`, `--latency-dist` | задержка `PING`, мс | `-i` (для истории — 15 с) |
| `--intrinsic-latency <s>` | собственная задержка хоста, без сервера | — |
| `--lru-test <keys>` | имитация кэша с распределением 80/20 | — |
| `--replica` | показать поток репликации, будто клиент — реплика | — |
| `--rdb <file>`, `--functions-rdb <file>` | снять RDB-снимок (или только функции) по протоколу репликации | — |
| `--cluster <cmd>` | менеджер кластера: `create`, `check`, `info`, `fix`, `reshard`, `rebalance`, `add-node`, `del-node`, `call`, … | `--cluster-yes` |

### Переменные окружения и файлы

| Имя | Назначение |
|---|---|
| `REDISCLI_AUTH` | пароль без показа в списке процессов |
| `REDISCLI_HISTFILE` | файл истории (по умолчанию `~/.rediscli_history`; `/dev/null` — не сохранять) |
| `REDISCLI_RCFILE` | файл настроек (по умолчанию `~/.redisclirc`), например `:set hints` / `:set nohints` |
| `REDISCLI_CLUSTER_YES` | автоматически подтверждать вопросы `--cluster` |

## Внутреннее устройство

### Как выбирается формат

При запуске клиент проверяет `isatty(stdout)`. Терминал — форматированный вывод (`(integer) 1`, `1) "a"`); файл или канал — сырой. Флаги `--raw`/`--no-raw` переопределяют выбор. Тот же признак управляет `--show-pushes` и обновлением строки «на месте» в `--latency`: в канал `--latency` печатает одну итоговую строку `min max avg samples`.

### Протокол

Каждая команда — массив RESP: `*<число аргументов>`, затем `$<длина в байтах>` и сами байты. Поэтому `redis-cli` безопасно передаёт любые бинарные значения, а оболочка участвует только в разборе аргументов. С `-3` клиент начинает сессию командой `HELLO 3`, и ответы приходят с типами RESP3: словари, множества, double, push-сообщения.

```bash
redis-cli -3 --no-raw HELLO | head -3
```

```text
1# "server" => "redis"
2# "version" => "8.12.2"
3# "proto" => (integer) 3
```

### Как работает `--pipe`

Клиент пишет stdin в сокет без ожидания ответов и параллельно читает ответы, считая их и ошибки. В конце он отправляет `ECHO` со случайной 20-байтовой строкой: когда эта строка вернулась, все предыдущие ответы точно получены. Отсюда сообщение `Waiting for the last reply...` и тайм-аут `--pipe-timeout`.

### Как работают `--rdb` и `--replica`

Оба режима притворяются репликой: отправляют `REPLCONF` и `SYNC`. Сервер делает снимок (fork) и передаёт его; `--rdb` сохраняет поток в файл, `--replica` печатает команды, которые мастер шлёт репликам.

```sh
redis-cli --rdb /tmp/dump.rdb
sending REPLCONF capa eof
sending REPLCONF rdb-only 1
SYNC sent to master, writing bytes of bulk transfer until EOF marker to '/tmp/dump.rdb'
Transfer finished with success after 13169 bytes
```

Размер зависит от данных. Снимок снимается на стороне сервера — это fork и копирование страниц при записи (copy-on-write), как при `BGSAVE` ([06 · Персистентность](../../modules/06-persistence/overview.ru.md)).

## Подвохи

### 1. Неверный пароль не останавливает команду

```bash
redis-cli SET report:day 42 > /dev/null
redis-cli ACL SETUSER reporter on '>s3cret' '~report:*' '+get' '+set' '+acl|whoami' > /dev/null
REDISCLI_AUTH=bad redis-cli -e --user reporter ACL WHOAMI; echo "rc=$?"
REDISCLI_AUTH=s3cret redis-cli --user reporter ACL WHOAMI
```

```text
AUTH failed: WRONGPASS invalid username-password pair or user is disabled.
default
rc=0
reporter
```

**Почему:** клиент печатает ошибку `AUTH` и всё равно выполняет команду в том же подключении — от имени пользователя `default`. Даже `-e` не меняет код возврата: ошибку дала не команда, а аутентификация. Если у `default` нет пароля (как на учебном сервере), скрипт с опечаткой в пароле молча работает с чужими правами. Защита — отключить `default` (`ACL SETUSER default off`) или проверять `ACL WHOAMI`.

### 2. `xargs` удаляет не те ключи

```bash
redis-cli FLUSHALL > /dev/null
redis-cli SET "tmp:my key" 1 > /dev/null
redis-cli SET tmp:my 2 > /dev/null
redis-cli SET key 3 > /dev/null
redis-cli --scan --pattern 'tmp:*' | xargs redis-cli DEL
redis-cli --no-raw --scan
```

```text
2
"tmp:my key"
```

**Почему:** `xargs` делит строки по пробелам, и имя `tmp:my key` превратилось в два ключа — `tmp:my` и `key`. Оба удалены, хотя `key` под шаблон не подходил, а нужный ключ остался. Для произвольных имён удаляйте скриптом Lua на сервере (`SCAN` + `UNLINK`) или клиентской библиотекой.

### 3. Предупреждение о пароле попадает в вывод

```bash
redis-cli SET report:day 42 > /dev/null
redis-cli --user reporter -a s3cret GET report:day 2>&1
```

```text
Warning: Using a password with '-a' or '-u' option on the command line interface may not be safe.
42
```

**Почему:** предупреждение пишется в stderr; при `2>&1` оно смешивается с данными. Кроме того, пароль из `-a` виден в `ps` и истории оболочки. Используйте `REDISCLI_AUTH`, `--askpass` или хотя бы `--no-auth-warning`.

### 4. `--cluster` на одиночном сервере

```bash
redis-cli --cluster info 127.0.0.1:6379; echo "rc=$?"
```

```text
[ERR] Node 127.0.0.1:6379 is not configured as a cluster node.
rc=1
```

**Почему:** `--cluster` — менеджер кластера, а не режим подключения. Для выполнения команд в кластере нужен `-c`: без него клиент печатает ошибку `MOVED` вместо перехода на нужный узел ([10 · Кластер](../../modules/10-cluster/overview.ru.md)).

### 5. Вывод зависит от окружения

Одна и та же команда в терминале печатает `(integer) 1`, а в cron или в `$(...)` — `1`. Скрипт, проверенный «руками» в терминале, может по-другому работать в cron. Задавайте формат явно (`--raw`, `--csv`, `--json`).

### 6. Бинарные имена ключей

```bash
redis-cli FLUSHALL > /dev/null
redis-cli --quoted-input SET '"a\x00b"' v
redis-cli --no-raw --scan
```

```text
OK
"a\x00b"
```

**Почему:** без `--quoted-input` оболочка не может передать нулевой байт в аргументе. В сыром режиме имя напечаталось бы с настоящим `\0` и сломало обработку строк, а `--no-raw` экранирует его.

### 7. Нагрузка от диагностики

По документации, даже один клиент `MONITOR` может снизить пропускную способность сервера больше чем вдвое; `--bigkeys`/`--memkeys` на базе в сотни миллионов ключей идут часами и нагружают сервер (`-i 0.1` снижает нагрузку). Безопаснее запускать их на реплике.

## Компромиссы и альтернативы

| Инструмент | Когда лучше | Ограничения |
|---|---|---|
| `redis-cli` | разовые команды, диагностика, shell-скрипты, массовая загрузка | разбор вывода в shell хрупок; нет пула подключений |
| Клиентская библиотека ([redis-py](../../libraries/redis-py/overview.ru.md)) | логика, циклы, произвольные имена ключей, повторные попытки | нужен код и окружение |
| Redis Insight | обзор данных и памяти мышкой, профилировщик | GUI; не для скриптов |
| `--rdb` + анализ офлайн | анализ памяти большой базы без нагрузки на сервер (кроме fork) | снимок устаревает сразу |

## Вопросы с собеседований

<details><summary>1. Почему `redis-cli GET k` в терминале и в скрипте печатает по-разному?</summary>

Формат выбирается по `isatty(stdout)`: в терминале — форматированный (`"value"`, `(integer) 1`, `(nil)`), в канале и файле — сырой. Явно: `--raw`/`--no-raw`.

</details>

<details><summary>2. Чем `--scan` лучше `KEYS *`?</summary>

`KEYS` обходит всё пространство ключей одним вызовом и блокирует однопоточный сервер; `--scan` делает много коротких `SCAN` по курсору. Цена — возможные повторы и неопределённый порядок.

</details>

<details><summary>3. Ключ может встретиться в `--scan` дважды. Почему?</summary>

`SCAN` гарантирует, что ключи, существовавшие всё время обхода, будут возвращены хотя бы раз, но при перестройке хеш-таблицы (rehash) элемент может вернуться повторно. Обработка должна быть идемпотентной.

</details>

<details><summary>4. Чем отличаются `--bigkeys` и `--memkeys`?</summary>

`--bigkeys` меряет число элементов (у строк — длину), `--memkeys` — память через `MEMORY USAGE`. Хеш из 10 элементов по мегабайту «маленький» для первого и «большой» для второго. `--keystats` показывает обе метрики и перцентили.

</details>

<details><summary>5. Как передать пароль безопасно?</summary>

`REDISCLI_AUTH` или `--askpass`; не `-a` — он виден в `ps` и истории оболочки. С ACL — вместе с `--user`.

</details>

<details><summary>6. Ловушка: скрипт с неверным паролем отработал. Как так?</summary>

Ошибка `AUTH` не прерывает `redis-cli`: команда выполняется от `default`, а код возврата 0 даже с `-e`. Если `default` без пароля, ошибка не видна. Отключайте `default` в рабочих средах.

</details>

<details><summary>7. Зачем `-e`?</summary>

Без него ошибка Redis (`WRONGTYPE`, `ERR`) даёт код возврата 0, и `set -e` в скрипте её не заметит. С `-e` код ненулевой.

</details>

<details><summary>8. Как загрузить миллион ключей быстро?</summary>

Сгенерировать команды в протоколе RESP и подать в `redis-cli --pipe`: клиент шлёт поток без ожидания ответов и в конце сверяет число ответов. Отдельные вызовы `redis-cli SET` в цикле упираются в подключение и сетевую задержку на каждую команду.

</details>

<details><summary>9. Как `--pipe` понимает, что получен последний ответ?</summary>

Он добавляет в конец `ECHO` со случайной 20-байтовой строкой и ждёт, когда она вернётся: ответы приходят по порядку, значит все предыдущие уже получены.

</details>

<details><summary>10. Что значит запятая в `--eval script.lua a b , 1 2`?</summary>

Отделяет имена ключей (`KEYS[1]=a`, `KEYS[2]=b`) от аргументов (`ARGV`). Запятая должна стоять отдельным аргументом, с пробелами вокруг.

</details>

<details><summary>11. Как снять снимок данных с удалённого сервера без доступа к его диску?</summary>

`redis-cli --rdb dump.rdb`: клиент выдаёт себя за реплику, сервер делает снимок (fork) и передаёт его по сети.

</details>

<details><summary>12. Чем `-c` отличается от `--cluster`?</summary>

`-c` — режим подключения к кластеру: клиент следует `MOVED`/`ASK`. `--cluster` — менеджер: создание кластера, проверка, перенос слотов, добавление узлов.

</details>

<details><summary>13. Почему `--latency` показывает 0,1 мс, а приложение видит 5 мс?</summary>

`--latency` мерит `PING` — самую дешёвую команду — с машины, где запущен клиент. Приложение платит ещё за тяжёлые команды, большие ответы, свою сеть, пул подключений и паузы сборщика мусора. Для поиска медленных команд — `SLOWLOG` и `LATENCY` ([13 · Производительность и память](../../modules/13-performance-and-memory/overview.ru.md)).

</details>

## Шпаргалка

```text
connect:  -h -p -n | -u redis://user:pass@host:port/db | --tls | -c (cluster)
auth:     REDISCLI_AUTH=… redis-cli --user u   (not -a)
scripts:  --raw | --csv | --json ; -e for exit code ; -x / -X from stdin
keys:     --scan --pattern 'p:*' --count 100
size:     --bigkeys | --memkeys | --keystats --top 20   (-i 0.1 to go easy)
health:   --latency | --latency-history | --intrinsic-latency 5 | --stat
debug:    MONITOR (seconds only) ; --eval f.lua k , a ; --ldb
bulk:     gen-resp | redis-cli --pipe
backup:   --rdb dump.rdb
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md); самопроверка: [квиз](quiz.ru.md), [упражнения](exercises.ru.md).
- [14 · Безопасность и эксплуатация](../../modules/14-security-and-operations/overview.ru.md); [06 · Персистентность](../../modules/06-persistence/overview.ru.md); [10 · Кластер](../../modules/10-cluster/overview.ru.md); [15 · Внутреннее устройство](../../modules/15-internals/overview.ru.md).

## Источники

- [Redis CLI (redis.io)](https://redis.io/docs/latest/develop/tools/cli/)
- [Bulk loading](https://redis.io/docs/latest/develop/clients/patterns/bulk-loading/)
- [SCAN](https://redis.io/docs/latest/commands/scan/), [MONITOR](https://redis.io/docs/latest/commands/monitor/), [MEMORY USAGE](https://redis.io/docs/latest/commands/memory-usage/)
- [Redis serialization protocol specification](https://redis.io/docs/latest/develop/reference/protocol-spec/)
- [`redis-cli.c` (исходный код)](https://github.com/redis/redis/blob/unstable/src/redis-cli.c)
