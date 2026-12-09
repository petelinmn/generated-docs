---
title: "Персистентность: экспертный уровень"
lang: ru
track: redis
kind: module
doc: expert
slug: 06-persistence
part: 2
tags: [redis, persistence, rdb, aof, redis-check-aof, shutdown, fork, copy-on-write]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Персистентность: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Экспертный** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~2 ч

Все выводы получены на Redis 8.12.2 (`redis:8`), частично — во втором контейнере с томом, который убивали и перезапускали.

## Справочник

### Настройки

| Параметр | По умолчанию | Смысл |
|---|---|---|
| `save` | `3600 1 300 100 60 10000` | правила RDB «через N секунд, если не меньше M изменений»; `""` отключает |
| `dir` | `/data` (образ) | рабочий каталог для всех файлов персистентности |
| `dbfilename` | `dump.rdb` | имя файла RDB |
| `rdbcompression` | `yes` | сжимать строковые значения в RDB алгоритмом LZF |
| `rdbchecksum` | `yes` | контрольная сумма CRC в конце RDB |
| `stop-writes-on-bgsave-error` | `yes` | отвергать записи, пока последнее фоновое сохранение неудачно |
| `appendonly` | `no` | включить AOF |
| `appenddirname` | `appendonlydir` | каталог файлов AOF (внутри `dir`) |
| `appendfilename` | `appendonly.aof` | базовое имя файлов AOF |
| `appendfsync` | `everysec` | `always`, `everysec`, `no` |
| `no-appendfsync-on-rewrite` | `no` | пропускать `fsync` во время переписывания (долговечность в обмен на задержку) |
| `auto-aof-rewrite-percentage` | `100` | переписывать, когда AOF удвоился с прошлого переписывания; `0` отключает |
| `auto-aof-rewrite-min-size` | `64mb` | не переписывать ниже этого размера |
| `aof-use-rdb-preamble` | `yes` | переписанная база — RDB |
| `aof-timestamp-enabled` | `no` | писать в AOF аннотации с временем |
| `aof-load-truncated` | `yes` | стартовать, даже если AOF оканчивается половиной команды |
| `rdb-save-incremental-fsync`, `aof-rewrite-incremental-fsync` | `yes` | `fsync` каждые несколько МБ при записи, чтобы избежать большой паузы в конце |
| `shutdown-on-sigterm` | `default` | `default`, `save`, `nosave`, `now`, `force` |
| `shutdown-timeout` | `10` | секунд ожидания, пока реплики догонят при остановке |

### Команды

| Команда | Что делает |
|---|---|
| `SAVE` | синхронное сохранение RDB; блокирует сервер |
| `BGSAVE [SCHEDULE]` | RDB в дочернем процессе; `SCHEDULE` ставит в очередь, если идёт переписывание AOF |
| `LASTSAVE` | Unix-время последнего успешного сохранения |
| `BGREWRITEAOF` | переписать AOF в фоне (отвечает `scheduled`, если идёт другое сохранение) |
| `SHUTDOWN [NOSAVE\|SAVE] [NOW] [FORCE] [ABORT]` | остановить сервер; сохраняет по точкам сохранения, если не `NOSAVE`; `NOW` не ждёт реплики; `FORCE` игнорирует ошибки сохранения; `ABORT` отменяет ожидающую остановку |
| `CONFIG SET / GET / REWRITE` | изменить настройки на лету / прочитать / записать в файл конфигурации |

### Поля `INFO persistence`

| Поле | Смысл |
|---|---|
| `rdb_changes_since_last_save` | записи после последнего сохранения: потеря при сбое |
| `rdb_bgsave_in_progress`, `rdb_last_bgsave_status`, `rdb_last_bgsave_time_sec` | состояние фонового сохранения |
| `rdb_saves`, `rdb_saves_consecutive_failures` | счётчики |
| `rdb_last_cow_size`, `current_cow_size` | байты copy-on-write |
| `aof_enabled`, `aof_rewrite_in_progress`, `aof_rewrite_scheduled` | состояние AOF |
| `aof_last_bgrewrite_status`, `aof_last_write_status` | `ok` или `err` |
| `aof_current_size`, `aof_base_size` | размеры файлов |
| `aof_pending_bio_fsync`, `aof_delayed_fsync` | ожидающие задания `fsync` и записи, задержанные идущим `fsync` |
| `aof_rewrites`, `aof_rewrites_consecutive_failures` | счётчики |

### Инструменты

| Инструмент | Назначение |
|---|---|
| `redis-check-aof [--fix] manifest-or-file` | проверить AOF; `--fix` обрезает по первой плохой команде |
| `redis-check-rdb file` | проверить RDB (контрольная сумма, число ключей) |

## Внутреннее устройство

**Запись RDB.** `BGSAVE` делает fork; дочерний процесс обходит набор данных и пишет временный файл, затем переименовывает его поверх `dump.rdb`, так что файл всегда целый. Родитель только делает fork и продолжает обслуживать. В файле — заголовок с версией, вспомогательные поля (версия Redis, время создания, `aof-base`), ключи по базам и контрольная сумма:

```text
[offset 80] AUX FIELD aof-base = '0'
[offset 82] Selecting DB ID 0
[offset 99] Checksum OK
[offset 99] \o/ RDB looks OK! \o/
[info] 1 keys read
```

**Запись AOF.** Каждая команда, меняющая данные, добавляется в буфер в памяти, записывается в файл в конце цикла событий (до отправки ответов) и `fsync`-ится по политике. Команды с относительным временем (`EXPIRE`) переписываются в абсолютные, чтобы проигрывание позже дало тот же результат.

**Переписывание AOF.** Родитель делает fork дочернего процесса, который пишет новую базу из снимка своей памяти. Тем временем родитель открывает новый файл приращений для свежих записей, так что ничего не теряется и второго буфера в памяти не держится (изменение 7.0). Когда дочерний процесс закончил, манифест атомарно обновляется, перечисляя новую базу и приращение, а старые файлы удаляются.

**Запуск.** Если `appendonly yes`, Redis загружает AOF по манифесту (база, затем приращения). Если AOF выключен, он загружает `dump.rdb`, если файл есть. Обрезанные хвосты допускаются при `aof-load-truncated yes`:

```text
# !!! Truncating the AOF appendonly.aof.1.incr.aof at offset 139 !!!
# AOF appendonlydir/appendonly.aof.1.incr.aof loaded anyway because aof-load-truncated is enabled
```

**Остановка.** По `SIGTERM` или `SHUTDOWN`, если задана хотя бы одна точка сохранения, Redis пишет итоговый RDB (и сбрасывает AOF), дав отстающим репликам до `shutdown-timeout` секунд, чтобы догнать.

## Подвохи

### 1. Включение AOF при старте игнорирует существующий `dump.rdb`

Мы сохранили ключ через `SAVE`, удалили контейнер и запустили новый на том же томе с `--appendonly yes`:

```text
Creating AOF base file appendonly.aof.1.base.rdb on server start
Creating AOF incr file appendonly.aof.1.incr.aof on server start
> GET k
(nil)
> DBSIZE
(integer) 0
```

AOF не существовало, поэтому Redis создал пустой и не читал `dump.rdb`, хотя файл остался в каталоге. Чтобы перейти с RDB на AOF на живом сервере, выполните `CONFIG SET appendonly yes` (он строит AOF из текущих данных), затем добавьте настройку в конфигурацию.

### 2. `CONFIG SET` не сохраняется, а `CONFIG REWRITE` требует файл конфигурации

```text
> CONFIG REWRITE
ERR The server is running without a config file
```

Официальный образ запускается без него, если не передать. После перезапуска настройка, изменённая через `CONFIG SET appendonly yes`, исчезла, и загрузился старый RDB.

### 3. Убийство процесса и корректная остановка различаются

`docker restart` (SIGTERM) сохранил ключ, записанный после последнего снимка; `docker kill` (SIGKILL) потерял его. При включённом AOF все подтверждённые записи пережили `SIGKILL`.

### 4. `SAVE` замораживает сервер

Она выполняется в главном потоке. На маленьком наборе данных этого не видно; на большом она останавливает каждого клиента. Используйте `BGSAVE`.

### 5. Пересекающиеся фоновые задания

```text
> BGSAVE
Background saving started
> BGSAVE
(error) ERR Background save already in progress
> BGREWRITEAOF
Background append only file rewriting scheduled
```

Одновременно работает только одно задание на основе fork; `BGREWRITEAOF` встаёт в очередь, `BGSAVE` падает, если не указать `SCHEDULE`.

### 6. Повреждённый хвост AOF

```text
$ redis-check-aof --fix appendonlydir/appendonly.aof.manifest
0x              9c: Expected to read 3 bytes, got 0 bytes
AOF analyzed: filename=appendonly.aof.1.incr.aof, size=156, ok_up_to=139, ok_up_to_line=39, diff=17
This will shrink the AOF appendonly.aof.1.incr.aof from 156 bytes, with 17 bytes, to 139 bytes
Continue? [y/N]: Successfully truncated AOF appendonly.aof.1.incr.aof
All AOF files and manifest are valid
```

Мы дописали в файл половину команды: `redis-check-aof` нашёл последнее корректное смещение и отрезал 17 байт после него. Повреждение в середине (не в хвосте) тоже требует `--fix` и теряет всё после плохой команды, поэтому держите резервные копии.

### 7. Проблемы с диском проявляются ошибками, а не падением

Если сохранение RDB не удалось, `rdb_last_bgsave_status` становится `err`, и записи отвергаются (`stop-writes-on-bgsave-error yes`); если не удалась запись AOF, `aof_last_write_status` становится `err`. Настройте оповещения по обоим.

## Компромиссы и альтернативы

| Выбор | Долговечность | Скорость | Перезапуск | Размер |
|---|---|---|---|---|
| нет | нет | лучшая | пусто | — |
| только RDB | потеря после последнего снимка | высокая | быстрый | малый |
| AOF `everysec` | около 1 с | высокая | медленнее | больше (переписывается) |
| AOF `always` | подтверждённые записи | низкая | медленнее | больше |
| RDB + AOF | как AOF | как AOF | проигрывание AOF (база RDB быстрая) | оба |
| Репликация | переживает одну машину | высокая | переключение | копии в RAM |

Персистентность защищает один экземпляр от перезапуска; репликация — от потери машины; резервные копии — от ошибок. Серьёзное развёртывание использует все три.

## Вопросы с собеседований

<details><summary>1. Что такое RDB и AOF, и чем они различаются?</summary>

RDB — снимок на момент времени, записываемый с интервалом: компактный, быстро загружается, но теряет записи после последнего снимка. AOF журналирует каждую запись и проигрывает её при старте: долговечнее (вплоть до `always`), больше, загружается медленнее и переписывается, чтобы оставаться небольшим.

</details>

<details><summary>2. Что гарантирует `appendfsync everysec`?</summary>

При сбое питания или ОС можно потерять не больше около секунды подтверждённых записей; крах только процесса Redis теряет меньше, так как данные уже переданы ОС.

</details>

<details><summary>3. Почему `BGSAVE` не блокирует сервер, и чего это стоит?</summary>

Он делает fork; дочерний процесс пишет файл из представления памяти с copy-on-write. Цена — пауза `fork()`, пропорциональная таблицам страниц набора данных, и дополнительная память под страницы, изменённые во время сохранения.

</details>

<details><summary>4. Как работает переписывание AOF и безопасно ли оно для записей, приходящих в это время?</summary>

Дочерний процесс пишет новую минимальную базу, а родитель переключается на новый файл приращений; по завершении манифест обновляется на новые файлы. Новые записи идут в файл приращений, так что не теряются.

</details>

<details><summary>5. Что лежит в `appendonlydir`?</summary>

Манифест, базовый файл (по умолчанию в формате RDB) и один или несколько файлов приращений; начиная с Redis 7.0.

</details>

<details><summary>6. Если включены и AOF, и RDB, что загружается при старте?</summary>

AOF, потому что он полнее.

</details>

<details><summary>7. Вы запускаете Redis с `--appendonly yes` в каталоге, где есть `dump.rdb`, но нет AOF. Что произойдёт?</summary>

Redis создаст пустой AOF и стартует без данных; RDB игнорируется. Включите AOF на лету через `CONFIG SET appendonly yes`, чтобы построить его из живых данных.

</details>

<details><summary>8. Как починить обрезанный AOF?</summary>

Redis стартует и так при `aof-load-truncated yes` (отбросив половину команды); либо выполните `redis-check-aof --fix`, который обрежет файл по последней корректной команде.

</details>

<details><summary>9. Почему `SAVE` опасна в production?</summary>

Она пишет снимок в главном потоке и блокирует всех клиентов; `BGSAVE` делает это в дочернем процессе.

</details>

<details><summary>10. Персистентность — это резервная копия?</summary>

Нет: удалённый файл, ошибочная запись или испорченный диск тоже сохраняются. Копируйте файлы на другую машину, держите поколения и проверяйте восстановление.

</details>

<details><summary>11. Почему во время `BGSAVE` память может почти удвоиться?</summary>

Copy-on-write: каждая страница, изменённая родителем, пока работает дочерний процесс, дублируется; нагрузка с большим числом записей на большом наборе данных затрагивает много страниц.

</details>

<details><summary>12. Как корректная остановка избегает потери данных?</summary>

По `SIGTERM`/`SHUTDOWN` при заданных точках сохранения Redis пишет RDB (и сбрасывает AOF), недолго подождав, пока реплики догонят; `SHUTDOWN NOSAVE` это пропускает.

</details>

<details><summary>13. Что будет, если диск переполнен во время фонового сохранения?</summary>

Сохранение не удастся, `rdb_last_bgsave_status` станет `err`, а при `stop-writes-on-bgsave-error yes` Redis будет отвергать записи, пока сохранение не удастся.

</details>

## Шпаргалка

```text
SAVE  BGSAVE [SCHEDULE]  LASTSAVE  BGREWRITEAOF  SHUTDOWN [NOSAVE|SAVE]
CONFIG SET save "60 1000"   CONFIG SET appendonly yes   CONFIG SET appendfsync everysec
INFO persistence      redis-check-aof [--fix] appendonlydir/appendonly.aof.manifest      redis-check-rdb dump.rdb
docker run -v redis-data:/data redis:8 redis-server --appendonly yes
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md). Дальше: [07 · Транзакции и скрипты](../07-transactions-and-scripting/overview.ru.md).
- [09 · Репликация и Sentinel](../09-replication-and-sentinel/overview.ru.md); [14 · Безопасность и эксплуатация](../14-security-and-operations/overview.ru.md); [15 · Внутреннее устройство](../15-internals/overview.ru.md).

## Источники

- [Redis persistence](https://redis.io/docs/latest/operate/oss_and_stack/management/persistence/)
- [`BGSAVE`](https://redis.io/docs/latest/commands/bgsave/), [`SHUTDOWN`](https://redis.io/docs/latest/commands/shutdown/), [`CONFIG REWRITE`](https://redis.io/docs/latest/commands/config-rewrite/)
- [Конфигурация Redis](https://redis.io/docs/latest/operate/oss_and_stack/management/config/)
- Вывод `CONFIG GET`, `redis-check-aof` и `redis-check-rdb` на Redis 8.12.2
