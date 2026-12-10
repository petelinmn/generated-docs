---
title: "clickhouse-client и clickhouse-local: экспертный уровень"
lang: ru
track: clickhouse
kind: library
doc: expert
slug: clickhouse-client
part: 2
tags: [clickhouse-client, clickhouse-local, clickhouse, native-protocol, cli]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# clickhouse-client и clickhouse-local: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая](basics.ru.md) и [продвинутая](advanced.ru.md) теория; [12 · Эксплуатация и безопасность](../../modules/12-operations-and-security/overview.ru.md) · **Время:** ~2 ч

Все выводы получены на ClickHouse 26.8.54.12 в оболочке контейнера `clickhouse`. Полный список флагов — `clickhouse-client --help` (с `--verbose` — вместе со всеми настройками).

## Справочник

### Подключение и аутентификация

| Флаг | Что делает | По умолчанию |
|---|---|---|
| `-h`, `--host` | сервер; можно указать несколько раз для перебора при отказе | `localhost` |
| `--port` | порт родного протокола | `9000` |
| `-s`, `--secure` / `--no-secure` | TLS вкл./выкл. | выкл. |
| `--accept-invalid-certificate` | не проверять сертификат | выкл. |
| `-u`, `--user` | пользователь | `default` |
| `--password`, `--ask-password` | пароль / спросить пароль | — |
| `--ssh-key-file`, `--jwt`, `--one-time-password`, `--login` | вход по SSH-ключу, JWT, TOTP, OAuth 2.0 | — |
| `-d`, `--database` | база | `default` |
| `--connection <name>` | именованное подключение из конфигурации клиента | имя хоста |
| `-C`, `--config-file` | файл конфигурации | `~/.clickhouse-client/config.xml` и др. |
| `--compression` | сжатие трафика | вкл. для удалённых серверов, выкл. для localhost |
| `--quota_key` | ключ квоты | — |

### Запросы и вывод

| Флаг | Что делает | По умолчанию |
|---|---|---|
| `-q`, `--query` | запрос; можно повторять, можно `;` | — |
| `--queries-file` | запросы из файлов | — |
| `-m`, `--multiline` | Enter не отправляет запрос без `;` | выкл. |
| `-n`, `--multiquery` | устарел, ничего не делает | — |
| `-f`, `--format`; `--output-format` | формат вывода | `TabSeparated` в пакетном режиме, `PrettyCompact` в интерактивном |
| `-E`, `--vertical` | формат `Vertical` | — |
| `--param_<name>` | значение параметра `{name:Type}` | — |
| `--<setting>=<value>` | любая настройка сессии | — |
| `--query_id` | свой идентификатор запроса | случайный UUID |
| `--echo`, `--echo-formatted`, `--echo-query-id` | печатать запрос и его ID | вкл. в интерактивном, выкл. в пакетном |
| `-t`, `--time`; `--memory-usage` | время и память в stderr (пакетный режим) | выкл. |
| `--progress`, `--progress-table` | прогресс (`tty`, `err`, `off`) | в tty — интерактивно |
| `--ignore-error` | продолжать после ошибки | выкл. |
| `--stacktrace` | трассировка стека в ошибках | выкл. |
| `--pager` | передавать вывод программе (`less`) | — |
| `--interactive` | выполнить `-q`/файл и остаться в оболочке | — |
| `--history_file`, `--history_max_entries` | история команд | 1 000 000 записей |
| `--inline-insert-data` | отправлять данные `INSERT` текстом, без разбора на клиенте | выкл. |

### Внешние таблицы

`--external --file=<path> --name=<name> --structure='a UInt32, b String' --format=CSV` отправляет локальный файл вместе с запросом как временную таблицу: её можно использовать в `JOIN` или `IN` на сервере без загрузки в базу.

### clickhouse-local

| Флаг | Что делает |
|---|---|
| `-q`, `--queries-file` | запросы, как у клиента |
| `--input-format`, `--structure`, `--file` | данные stdin (или файла) как таблица `table` |
| `--output-format` | формат вывода |
| `--path <dir>` | хранить базы на диске (без него — всё в памяти) |
| `--<setting>=<value>` | настройки |

### Конфигурация и переменные окружения

| Что | Назначение |
|---|---|
| `~/.clickhouse-client/config.xml` | настройки клиента; `<connections_credentials>` — именованные подключения для `--connection` |
| `CLICKHOUSE_HOST`, `CLICKHOUSE_USER`, `CLICKHOUSE_PASSWORD` | значения по умолчанию для хоста, пользователя и пароля |
| `clickhouse://user:pass@host:port/db` | строка подключения первым аргументом |

```bash
mkdir -p ~/.clickhouse-client
cat > ~/.clickhouse-client/config.xml <<'XML'
<config>
    <connections_credentials>
        <connection>
            <name>analytics</name>
            <hostname>localhost</hostname>
            <database>system</database>
        </connection>
    </connections_credentials>
</config>
XML
clickhouse-client --connection analytics -q "SELECT currentDatabase()"
rm -rf ~/.clickhouse-client
```

```text
system
```

## Внутреннее устройство

### Родной протокол

`clickhouse-client` говорит с сервером по TCP пакетами родного протокола: приветствие (`Hello`), запрос (`Query`), данные (`Data`), прогресс (`Progress`), события профилирования (`ProfileEvents`), конец потока (`EndOfStream`). Данные идут **колоночными блоками** в формате `Native` — тем же, в котором сервер обрабатывает их внутри, — и сжимаются (по умолчанию LZ4, настройка `network_compression_method`). Поэтому родной протокол экономнее HTTP для больших результатов и вставок, а прогресс и `ProfileEvents` приходят во время выполнения.

### Как идёт `INSERT ... FORMAT`

1. Клиент отправляет текст запроса без данных.
2. Сервер отвечает пустым блоком со структурой таблицы.
3. Клиент **сам** разбирает CSV/JSON/Parquet по этой структуре и шлёт готовые блоки `Native`.

Отсюда два следствия: ошибки разбора данных возникают на клиенте (в них нет `Received from ...`), а нагрузка разбора не ложится на сервер. Флаг `--inline-insert-data` отключает это поведение: данные уходят текстом, и разбирает их сервер.

```bash
clickhouse-client -q "DROP DATABASE IF EXISTS cli; CREATE DATABASE cli"
clickhouse-client -d cli -q "CREATE TABLE kv (k String, v UInt8) ENGINE = Memory"
printf 'k,v\nx,notanumber\n' | clickhouse-client -d cli -q "INSERT INTO kv FORMAT CSVWithNames" 2>&1 | grep -o 'ERROR: .*'
```

```text
ERROR: text "notanumber" is not like UInt8
```

Сообщение показывает строку и колонку, на которой разбор остановился.

### clickhouse-local

Это тот же движок, что и у сервера, но в одном процессе без сетевого слоя: те же функции, форматы и табличные функции (`file`, `s3`, `url`, `remote`, `postgresql`). Без `--path` база `default` живёт в памяти. `clickhouse-local` подходит как «sed/awk для данных»: преобразовать, отфильтровать, агрегировать, конвертировать формат.

## Подвохи

### 1. Код возврата — это код ошибки по модулю 256

```bash
clickhouse-client -q "SELECT * FROM no_such_table" 2>/dev/null; echo "rc=$?"
CLICKHOUSE_USER=nobody clickhouse-client -q "SELECT 1" 2>/dev/null; echo "rc=$?"
```

```text
rc=60
rc=4
```

**Почему:** клиент возвращает код ошибки ClickHouse, а код возврата процесса в Unix — один байт. Ошибка аутентификации 516 (`AUTHENTICATION_FAILED`) превращается в 4. Проверяйте `rc != 0`, а не конкретное значение; причину берите из текста ошибки.

### 2. Забытая переменная окружения

```bash
CLICKHOUSE_PASSWORD=wrong clickhouse-client -q "SELECT 1" 2>&1 | head -1
```

```text
Code: 516. DB::Exception: Received from localhost:9000. DB::Exception: default: Authentication failed: password is incorrect, or there is no user with such name
```

**Почему:** `CLICKHOUSE_PASSWORD`, `CLICKHOUSE_USER` и `CLICKHOUSE_HOST` молча подставляются, если флаг не указан. Переменная, оставшаяся в окружении CI или контейнера, ломает подключение или направляет скрипт на другой сервер.

### 3. `TabSeparated` экранирует данные

```bash
clickhouse-client -q "SELECT 'a\tb' AS s, 'line1\nline2' AS t"
```

```text
a\tb	line1\nline2
```

**Почему:** табуляция и перевод строки внутри значения сломали бы формат, поэтому они выводятся как `\t` и `\n`. Если скрипту нужны исходные байты, используйте `TabSeparatedRaw`, `CSV` или `JSONEachRow`.

### 4. `\G` работает только в интерактивном режиме

В `-q "SELECT 1\G"` клиент вернёт синтаксическую ошибку: `\G` — команда оболочки, а не SQL. В пакетном режиме — `-E` или `FORMAT Vertical`.

### 5. `file()` смотрит на сервер, а не на клиент

Разобрано в [продвинутой теории](advanced.ru.md#файлы-на-сервере-функция-file): `file('/tmp/x.csv')` из `clickhouse-client` ищет файл в `user_files` сервера. В `clickhouse-local` та же функция читает локальный файл — одинаковый SQL ведёт себя по-разному.

### 6. Типы из вывода схемы

`clickhouse-local` и `file()` выводят `Nullable(Int64)`, `Nullable(String)` там, где в таблице нужны `UInt32` и `LowCardinality(String)`. Таблица, созданная через `CREATE TABLE ... AS SELECT * FROM file(...)`, унаследует эти типы — лишний `Nullable` стоит памяти и скорости ([02 · Типы данных и схема](../../modules/02-data-types-and-schema/overview.ru.md)).

## Компромиссы и альтернативы

| Инструмент | Когда | Ограничения |
|---|---|---|
| `clickhouse-client` | работа руками, скрипты, быстрая загрузка файлов | нужен родной протокол (порт 9000/9440) |
| HTTP (`curl` на 8123) | среды, где открыт только HTTP; простые интеграции | разбор данных на сервере, прогресс — только в заголовках |
| `clickhouse-local` | разовая обработка файлов без сервера | нет общей базы; без `--path` данные теряются |
| Клиентская библиотека ([clickhouse-connect](../../libraries/clickhouse-connect/overview.ru.md), [ClickHouse.Driver](../../libraries/clickhouse-driver-dotnet/overview.ru.md)) | приложения | нужен код |
| GUI (DBeaver, встроенный Play UI на `/play`) | исследование данных | не для автоматизации |

## Вопросы с собеседований

<details><summary>1. Чем `clickhouse-client` отличается от запросов по HTTP?</summary>

Клиент использует родной протокол (порт 9000): колоночные блоки `Native` со сжатием, прогресс и `ProfileEvents` во время запроса, разбор входных данных на клиенте. HTTP (8123) проще для интеграций, но данные разбирает сервер.

</details>

<details><summary>2. Почему в скрипте вывод без рамок и заголовков?</summary>

В пакетном режиме формат по умолчанию — `TabSeparated`; `PrettyCompact` — только в интерактивном. Формат задают `-f` или `FORMAT`.

</details>

<details><summary>3. Как безопасно подставить значение в запрос?</summary>

Параметры: `{name:Type}` в тексте и `--param_name=value`. Сервер подставляет значение с типом, а не текст SQL, — инъекция невозможна.

</details>

<details><summary>4. Где выполняется разбор CSV при `INSERT ... FORMAT CSV` через клиент?</summary>

На клиенте: сервер присылает структуру таблицы, клиент разбирает данные и шлёт блоки `Native`. С `--inline-insert-data` — на сервере.

</details>

<details><summary>5. Ловушка: скрипт проверяет `if [ $? -eq 516 ]` после ошибки аутентификации. Сработает?</summary>

Нет: код возврата — код ошибки по модулю 256, то есть 4. Проверяйте ненулевой код, а причину — по тексту.

</details>

<details><summary>6. Чем `FROM INFILE` отличается от `file()`?</summary>

`FROM INFILE` читает файл на машине клиента и работает только в `INSERT` через клиент. `file()` — табличная функция, выполняется на сервере и видит только `user_files`.

</details>

<details><summary>7. Зачем нужен `clickhouse-local`?</summary>

SQL над файлами без сервера: анализ CSV/JSON/Parquet, конвертация форматов, подготовка данных к загрузке. Тот же движок, функции и форматы, что у сервера.

</details>

<details><summary>8. Как передать на сервер небольшой локальный список для фильтра, не создавая таблицу?</summary>

Внешняя таблица: `--external --file=ids.csv --name=ids --structure='id UInt64'`, затем `WHERE id IN ids` в запросе.

</details>

<details><summary>9. Почему `clickhouse-local` вывел `Nullable(Int64)` для колонки с числами?</summary>

Вывод схемы по умолчанию делает колонки `Nullable` (`schema_inference_make_columns_nullable`) и берёт широкие типы. Для таблицы задайте типы явно.

</details>

<details><summary>10. Как одним конвейером загрузить CSV, предварительно отфильтровав его?</summary>

`clickhouse-local -q "SELECT ... FROM file('x.csv') WHERE ... FORMAT Native" | clickhouse-client -q "INSERT INTO t FORMAT Native"` — данные передаются колоночными блоками без повторного разбора текста.

</details>

<details><summary>11. Что даёт `--connection`?</summary>

Именованные параметры подключения из `<connections_credentials>` в `~/.clickhouse-client/config.xml`: хост, порт, пользователь, пароль, база. Секреты не попадают в историю оболочки.

</details>

<details><summary>12. Почему `-n` в старых инструкциях можно не писать?</summary>

Режим нескольких запросов включён всегда; флаг `--multiquery` устарел и ничего не делает.

</details>

## Шпаргалка

```text
connect   clickhouse-client -h host --port 9000 -u user --ask-password -d db [--secure]
          clickhouse-client "clickhouse://user@host:9000/db" | --connection name
batch     -q "SQL; SQL" | --queries-file f.sql | -f JSONEachRow | -E | -t
params    --param_x=42  →  {x:UInt32}
load      INSERT INTO t FORMAT CSVWithNames < f.csv | FROM INFILE 'f.csv.gz' COMPRESSION 'gzip'
export    SELECT ... INTO OUTFILE 'f.parquet' [TRUNCATE|APPEND] FORMAT Parquet
local     clickhouse-local -q "SELECT ... FROM file('*.csv')" | ... FROM table --input-format ...
pipe      clickhouse-local ... FORMAT Native | clickhouse-client -q "INSERT INTO t FORMAT Native"
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md); самопроверка: [квиз](quiz.ru.md), [упражнения](exercises.ru.md).
- [12 · Эксплуатация и безопасность](../../modules/12-operations-and-security/overview.ru.md); [13 · Интеграции](../../modules/13-integrations/overview.ru.md); [02 · Типы данных и схема](../../modules/02-data-types-and-schema/overview.ru.md).

## Источники

- [ClickHouse Client](https://clickhouse.com/docs/interfaces/cli)
- [clickhouse-local](https://clickhouse.com/docs/operations/utilities/clickhouse-local)
- [Native protocol](https://clickhouse.com/docs/native-protocol/basics)
- [INSERT INTO ... FROM INFILE](https://clickhouse.com/docs/sql-reference/statements/insert-into#inserting-data-from-a-file), [SELECT ... INTO OUTFILE](https://clickhouse.com/docs/sql-reference/statements/select/into-outfile)
- [Query parameters](https://clickhouse.com/docs/interfaces/cli#cli-queries-with-parameters)
