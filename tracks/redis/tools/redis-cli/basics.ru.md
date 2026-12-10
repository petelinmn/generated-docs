---
title: "redis-cli: базовый уровень"
lang: ru
track: redis
kind: library
doc: basics
slug: redis-cli
part: 2
tags: [redis-cli, redis, cli, resp]
versions: "Redis 8.12.2; redis-cli 8.12.2"
status: draft
updated: 2026-12-10
---

# redis-cli: базовый уровень

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Основы Redis](../../modules/01-redis-basics/overview.ru.md) · **Время:** ~45 мин

Все выводы получены на Redis 8.12.2 и redis-cli 8.12.2 в контейнере `learn-redis` из [обзора трека](../../overview.ru.md). Команды в блоках `bash` выполняются в оболочке контейнера: `docker exec -it learn-redis sh`.

## Зачем это нужно

`redis-cli` — штатный клиент командной строки Redis. Он поставляется вместе с сервером и нужен, чтобы выполнить команду руками, посмотреть ключи, проверить подключение, написать shell-скрипт или найти проблему на работающем сервере. Клиент говорит с сервером на протоколе RESP (тот же, что у библиотек), поэтому команды в нём такие же, как в коде приложения.

## Два режима: интерактивный и одной командой

Без аргументов-команды `redis-cli` открывает интерактивную оболочку (REPL) с подсказкой `адрес:порт>`, историей и подсказками синтаксиса:

```text
$ redis-cli
127.0.0.1:6379> SET greeting "hello world"
OK
127.0.0.1:6379> GET greeting
"hello world"
127.0.0.1:6379> INCR visits
(integer) 1
127.0.0.1:6379> GET missing
(nil)
127.0.0.1:6379> exit
```

Если команда передана аргументами, клиент выполняет её, печатает ответ и завершается. Так `redis-cli` вызывают из скриптов:

```bash
redis-cli FLUSHALL
redis-cli PING
redis-cli SET greeting "hello world"
redis-cli GET greeting
redis-cli INCR visits
```

```text
OK
PONG
OK
hello world
1
```

`FLUSHALL` удаляет все ключи всех баз: выполняйте его только на учебном сервере.

## Форматированный и «сырой» вывод

Ответы в двух примерах выше выглядят по-разному, и это не случайность. Если стандартный вывод — терминал (tty), клиент **форматирует** ответ: подписывает тип (`(integer)`, `(nil)`), берёт строки в кавычки и нумерует элементы списков. Если вывод перенаправлен в файл или канал (pipe), включается **сырой** (raw) режим: только значения, по одному на строку — так их удобно обрабатывать `grep`, `while read` и т. п.

Режим можно выбрать явно: `--no-raw` — форматировать всегда, `--raw` — никогда.

```bash
redis-cli --no-raw INCR visits
redis-cli --no-raw GET missing
redis-cli --no-raw RPUSH langs python go rust
redis-cli --no-raw LRANGE langs 0 -1
redis-cli LRANGE langs 0 -1
```

```text
(integer) 2
(nil)
(integer) 3
1) "python"
2) "go"
3) "rust"
python
go
rust
```

В сыром режиме несуществующий ключ и пустая строка неразличимы: оба печатают пустую строку.

```bash
redis-cli GET missing
redis-cli SET empty ""
redis-cli GET empty
```

```text

OK

```

## Подключение: хост, порт, база

| Флаг | Что задаёт | По умолчанию |
|---|---|---|
| `-h <host>` | адрес сервера | `127.0.0.1` |
| `-p <port>` | порт | `6379` |
| `-s <socket>` | Unix-сокет (вместо `-h`/`-p`) | — |
| `-n <db>` | номер базы | `0` |
| `-u <uri>` | всё сразу: `redis://user:pass@host:port/db` (`rediss://` — TLS) | — |

У каждой базы свой набор ключей:

```bash
redis-cli -n 1 SET only.in.db1 yes
redis-cli -n 1 DBSIZE
redis-cli DBSIZE
redis-cli -u redis://127.0.0.1:6379/1 GET only.in.db1
```

```text
OK
1
4
yes
```

В интерактивном режиме базу меняют командой `SELECT 1`, а подсказка показывает её номер: `127.0.0.1:6379[1]>`.

## Аргументы с пробелами и значение из stdin

Аргументы разбирает оболочка, поэтому значение с пробелом берут в кавычки (`SET greeting "hello world"`). Длинное или многострочное значение удобнее передать через стандартный ввод: флаг `-x` дописывает прочитанное из stdin последним аргументом команды.

```bash
printf 'line one\nline two' | redis-cli -x SET note
redis-cli --no-raw GET note
```

```text
OK
"line one\nline two"
```

Так же в Redis кладут содержимое файла: `redis-cli -x SET config < app.json`.

## Ошибки и код возврата

Ошибку сервера клиент печатает, но по умолчанию завершается с кодом 0 — для скрипта это «успех». Флаг `-e` делает код возврата ненулевым:

```bash
redis-cli INCR langs; echo "exit=$?"
redis-cli -e INCR langs; echo "exit=$?"
```

```text
WRONGTYPE Operation against a key holding the wrong kind of value

exit=0
WRONGTYPE Operation against a key holding the wrong kind of value
exit=1
```

В скриптах с `set -e` используйте `redis-cli -e`, иначе ошибка Redis пройдёт незамеченной.

## Повтор команды

`-r <count>` повторяет команду заданное число раз, `-i <seconds>` задаёт паузу между повторами (можно дробную: `-i 0.1`). `-r -1` повторяет бесконечно — удобно, чтобы следить за значением.

```bash
redis-cli -r 3 INCR counter
```

```text
1
2
3
```

## Справка по командам

В интерактивном режиме `HELP <команда>` печатает синтаксис, краткое описание, версию появления и группу; `HELP @string` — все команды группы. Кнопка Tab дополняет имена команд.

```text
127.0.0.1:6379> HELP SET

  SET key value [NX|XX|IFEQ ifeq-value|IFNE ifne-value|IFDEQ ifdeq-digest|IFDNE ifdne-digest] [GET] [EX seconds|PX milliseconds|EXAT unix-time-seconds|PXAT unix-time-milliseconds|KEEPTTL]
  summary: Sets the string value of a key, ignoring its type. The key is created if it doesn't exist.
  since: 1.0.0
  group: string
```

Полный список флагов клиента — `redis-cli --help`.

## Частые ошибки новичков

- ❌ Разбирать вывод `redis-cli` в скрипте и ждать `(integer) 1` → ✅ в канале вывод сырой (`1`); формат зависит от того, терминал ли stdout.
- ❌ Проверять `$?` после `redis-cli` без `-e` → ✅ ошибка Redis без `-e` даёт код 0.
- ❌ `SET greeting hello world` → ✅ `SET greeting "hello world"`: без кавычек это четыре аргумента и ошибка синтаксиса.
- ❌ Забыть `-n` и искать ключ не в той базе → ✅ номер базы виден в подсказке `[1]`.
- ❌ Выполнить `FLUSHALL` не на том сервере → ✅ сначала посмотрите на подсказку `host:port`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — поиск ключей, анализ памяти, задержки, массовая загрузка.
- [01 · Основы Redis](../../modules/01-redis-basics/overview.ru.md); [02 · Строки и ключи](../../modules/02-strings-and-keys/overview.ru.md).
- Клиент для кода: [redis-py](../../libraries/redis-py/overview.ru.md).
