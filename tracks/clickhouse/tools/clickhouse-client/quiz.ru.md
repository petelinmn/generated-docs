---
title: "Квиз: clickhouse-client и clickhouse-local"
lang: ru
track: clickhouse
kind: library
doc: quiz
slug: clickhouse-client
part: 2
tags: [clickhouse-client, clickhouse-local, clickhouse, cli]
status: draft
updated: 2026-12-10
---

# Квиз: clickhouse-client и clickhouse-local

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами. Метка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 В каком формате `clickhouse-client -q "SELECT ..."` выводит результат без флага `-f`?

- A) `PrettyCompact`
- B) `TabSeparated`
- C) `CSV`
- D) `JSON`

<details><summary>Ответ</summary>

**B.** В пакетном режиме — `TabSeparated` без заголовка; рамки `PrettyCompact` — в интерактивном режиме.
→ [Базовая теория](basics.ru.md#пакетный-режим---query)

</details>

## 2. 🟢 Какой порт использует `clickhouse-client` по умолчанию?

- A) 8123
- B) 9000
- C) 5432
- D) 9440 всегда

<details><summary>Ответ</summary>

**B.** Клиент говорит на родном протоколе (9000; с TLS обычно 9440). Порт 8123 — HTTP-интерфейс.
→ [Базовая теория](basics.ru.md#подключение)

</details>

## 3. 🟢 Как безопасно подставить имя сервиса из переменной оболочки `$s`?

- A) `-q "SELECT ... WHERE service = '$s'"`
- B) `--param_s="$s" -q "SELECT ... WHERE service = {s:String}"`
- C) `-q "SELECT ... WHERE service = \"$s\""`
- D) `--s="$s"`

<details><summary>Ответ</summary>

**B.** Значение передаётся как типизированный параметр, а не вклеивается в текст SQL. Варианты A и C открывают дорогу SQL-инъекции, D задаёт настройку с именем `s`.
→ [Базовая теория](basics.ru.md#параметры-запроса)

</details>

## 4. 🟢 Как загрузить `data.csv` с заголовком в таблицу `t`?

- A) `clickhouse-client -q "INSERT INTO t FORMAT CSVWithNames" < data.csv`
- B) `clickhouse-client -q "INSERT INTO t VALUES" < data.csv`
- C) `clickhouse-client -q "LOAD DATA INFILE 'data.csv' INTO t"`
- D) `clickhouse-client --file data.csv t`

<details><summary>Ответ</summary>

**A.** `INSERT ... FORMAT` читает данные из stdin. `VALUES` ждёт кортежи SQL, `LOAD DATA` — синтаксис MySQL, `--file` относится к внешним таблицам.
→ [Базовая теория](basics.ru.md#загрузка-данных-из-stdin)

</details>

## 5. 🟢 Для чего `clickhouse-local`?

- A) Чтобы запустить локальный сервер в фоне
- B) Чтобы выполнять SQL над файлами без сервера
- C) Чтобы делать резервные копии
- D) Чтобы подключаться к серверу по HTTP

<details><summary>Ответ</summary>

**B.** Движок ClickHouse работает внутри процесса: `file()`, форматы, функции — без сервера.
→ [Базовая теория](basics.ru.md#clickhouse-local-sql-над-файлами)

</details>

## 6. 🟡 `clickhouse-client -q "SELECT count() FROM file('/home/me/a.csv')"` вернул `DATABASE_ACCESS_DENIED`. Почему?

- A) У пользователя нет прав на `SELECT`
- B) `file()` выполняется на сервере и видит только его каталог `user_files`
- C) CSV не поддерживается
- D) Нужен флаг `--multiquery`

<details><summary>Ответ</summary>

**B.** Для файла на своей машине — `INSERT ... FROM INFILE`, stdin или `clickhouse-local`.
→ [Продвинутая теория](advanced.ru.md#файлы-на-сервере-функция-file)

</details>

## 7. 🟡 Повторный запуск `SELECT ... INTO OUTFILE 'r.csv' FORMAT CSV` завершился ошибкой. Как исправить? (несколько верных)

- A) Добавить `TRUNCATE` после имени файла
- B) Добавить `APPEND`
- C) Удалить файл перед запуском
- D) Добавить `--force`

<details><summary>Ответ</summary>

**A, B и C.** Клиент не перезаписывает существующий файл молча (`FILE_ALREADY_EXISTS`). Флага `--force` нет.
→ [Продвинутая теория](advanced.ru.md#файлы-на-клиенте-from-infile-и-into-outfile)

</details>

## 8. 🟡 Что выведет скрипт, если второй запрос в `q.sql` ошибочный?

```bash
clickhouse-client --ignore-error --queries-file q.sql 2>/dev/null; echo "rc=$?"
```

- A) Результаты до ошибки и `rc=60`
- B) Результаты всех правильных запросов и `rc=0`
- C) Ничего, `rc=1`
- D) Только `rc=0`

<details><summary>Ответ</summary>

**B.** `--ignore-error` продолжает выполнение и не меняет код возврата — ошибку придётся искать в stderr.
→ [Продвинутая теория](advanced.ru.md#скрипты-из-файла)

</details>

## 9. 🟡 Какой тип `clickhouse-local` выведет для колонки с целыми числами из CSV по умолчанию?

- A) `UInt32`
- B) `Int64`
- C) `Nullable(Int64)`
- D) `String`

<details><summary>Ответ</summary>

**C.** Вывод схемы делает колонки `Nullable` и выбирает широкий тип. Отключается `schema_inference_make_columns_nullable = 0`.
→ [Продвинутая теория](advanced.ru.md#вывод-схемы)

</details>

## 10. 🟡 Найдите ошибку

```bash
clickhouse-client -q "INSERT INTO kv FORMAT CSV
a,1
SELECT count() FROM kv"
```

<details><summary>Ответ</summary>

После данных `INSERT ... FORMAT` следующий запрос нужно отделить пустой строкой, иначе `SELECT count() FROM kv` будет разобран как строка CSV.
→ [Продвинутая теория](advanced.ru.md#скрипты-из-файла)

</details>

## 11. 🔴 Скрипт проверяет `[ $? -eq 516 ]`, чтобы поймать ошибку аутентификации. Почему проверка не срабатывает?

<details><summary>Ответ</summary>

Клиент возвращает код ошибки, но код возврата процесса — один байт: 516 по модулю 256 даёт 4. Проверяйте ненулевой код, а причину — по тексту (`AUTHENTICATION_FAILED`).
→ [Экспертная теория](expert.ru.md#1-код-возврата--это-код-ошибки-по-модулю-256)

</details>

## 12. 🔴 Где разбирается CSV при `clickhouse-client -q "INSERT INTO t FORMAT CSV" < f.csv`?

- A) На сервере
- B) На клиенте: сервер присылает структуру таблицы, клиент шлёт блоки `Native`
- C) В `clickhouse-local`
- D) В Keeper

<details><summary>Ответ</summary>

**B.** Поэтому ошибки разбора приходят без `Received from ...`. `--inline-insert-data` переносит разбор на сервер.
→ [Экспертная теория](expert.ru.md#как-идёт-insert--format)

</details>
