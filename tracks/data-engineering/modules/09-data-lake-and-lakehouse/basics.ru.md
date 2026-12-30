---
title: "Data lake и lakehouse: базовая теория"
lang: ru
track: data-engineering
kind: module
doc: basics
slug: 09-data-lake-and-lakehouse
part: 3
tags: [data-engineering, data-lake, lakehouse, delta-lake, iceberg, compaction]
versions: "Python 3.13; deltalake 1.7"
status: draft
updated: 2026-12-30
---

# Data lake и lakehouse: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-file-formats/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

«Лавка чая» складывает Parquet-файлы в облачное хранилище. Пока задача переписывает папку за день, отчёт читает половину файлов. Покупатель просит удалить свои данные. Кто-то по ошибке перезаписал вчерашний день, и вернуть его нечем.

К концу модуля читатель может объяснить, что добавляет табличный формат, и увидеть версии таблицы своими глазами.

## Модель

Склад коробок с описью. Коробки (файлы) не переделывают: кладут новые и делают запись в описи, что теперь действуют они. Читающий смотрит в опись и видит цельную картину.

```mermaid
flowchart TB
  L["transaction log: version 0, 1, 2"] --> F1["part-1.parquet"]
  L --> F2["part-2.parquet"]
  L --> F3["part-3.parquet"]
```

## Основные понятия

**Объектное хранилище** — хранилище файлов по ключам (S3, Azure Blob): дёшево и практически безгранично, но без изменения файла на месте.

**Data lake** — сырые и обработанные файлы в таком хранилище.

**Табличный формат** — соглашение о метаданных, превращающее файлы в таблицу с транзакциями.

**Lakehouse** — озеро с таблицами, по которым можно работать как с хранилищем.

**Time travel** — чтение прошлой версии.

**Компакция** — объединение мелких файлов.

**Vacuum** — физическое удаление файлов, не нужных действующим версиям.

## Версии своими глазами

Используется библиотека `deltalake`; кластер не нужен.

```python
import os, tempfile
import pyarrow as pa
from deltalake import DeltaTable, write_deltalake

path = tempfile.mkdtemp()
def rows(ids, status):
    return pa.table({"id": ids, "status": [status] * len(ids)})

write_deltalake(path, rows([1, 2], "new"))
write_deltalake(path, rows([3], "new"), mode="append")
write_deltalake(path, rows([4], "new"), mode="append")
dt = DeltaTable(path)
print("version", dt.version(), "| data files:", len(dt.file_uris()))
print("log:", sorted(os.listdir(os.path.join(path, "_delta_log")))[:3])

dt.update(updates={"status": "'paid'"}, predicate="id = 1")
print("version", dt.version(), "| now: ", sorted(zip(*dt.to_pyarrow_dataset().to_table().to_pydict().values()))[:2])
old = DeltaTable(path, version=0)
print("version 0 still reads:", sorted(zip(*old.to_pyarrow_dataset().to_table().to_pydict().values())))

dt.optimize.compact()
print("after compaction: data files:", len(dt.file_uris()), "| parquet files on disk:",
      sum(f.endswith(".parquet") for f in os.listdir(path)))

try:
    write_deltalake(path, pa.table({"id": [5], "status": ["new"], "coupon": ["SPRING"]}), mode="append")
except Exception as error:
    print("extra column:", type(error).__name__)
```

```text
version 2 | data files: 3
log: ['00000000000000000000.json', '00000000000000000001.json', '00000000000000000002.json']
version 3 | now:  [(1, 'paid'), (2, 'new')]
version 0 still reads: [(1, 'new'), (2, 'new')]
after compaction: data files: 1 | parquet files on disk: 5
extra column: SchemaMismatchError
```

Разбор:

- Три записи — три версии и три файла; в `_delta_log` по файлу на версию.
- Обновление одной строки создало версию 3. Parquet не изменяют: файл со строкой переписан.
- Версия 0 читается по-прежнему: старый файл не удалён.
- Компакция заменила три действующих файла одним, а на диске их пять: прежние нужны прошлым версиям.
- Запись с лишним столбцом отклонена: схема таблицы проверяется.

Из четвёртого пункта следует важное: после `DELETE` данные покупателя физически остаются в старых файлах, пока не выполнена очистка.

## Что это даёт по сравнению с папкой файлов

| | Папка Parquet | Табличный формат |
|---|---|---|
| читатель во время записи | видит половину | видит одну версию |
| обновление и удаление | переписать вручную | операция |
| откат | из копии | прошлая версия |
| контроль схемы | нет | есть |

## Delta, Iceberg, Hudi

Задача общая, различаются устройство метаданных, каталоги и поддержка движков. Выбор обычно определяется тем, что поддерживают уже используемые инструменты.

> ⚠️ Проверить: Iceberg и Hudi здесь не запускались.

## Когда не нужно

Если данные помещаются в [PostgreSQL](../../../postgresql/overview.ru.md) или хранилище и читаются одним движком, озеро добавит работу без пользы.

## Попробуйте сами

<details>
<summary>Прочитайте <code>DeltaTable(path, version=1)</code>.</summary>

Будут строки 1, 2 и 3: состояние после первого добавления.

</details>

<details>
<summary>Выполните <code>dt.delete("id = 2")</code> и прочитайте версию 0.</summary>

В текущей версии строки нет, в версии 0 — есть.

</details>

<details>
<summary>Уберите вызов компакции.</summary>

Действующих файлов останется столько же, сколько было; чтение большой таблицы с тысячами мелких файлов замедлилось бы.

</details>

## Ошибки новичка

- ❌ Читать файлы таблицы напрямую, минуя журнал.
- ❌ Считать `DELETE` удалением с диска.
- ❌ `vacuum` с нулевым сроком при работающих читателях.
- ❌ Никогда не делать компакцию.
- ❌ Партиционировать по почти уникальному полю.

## Итоги

- Журнал делает из файлов таблицу.
- Файлы неизменяемы, версии — это разные наборы.
- Очистка и компакция — регулярные работы.

**Дальше:** транзакции не проверяют, что данные верны — [модуль 10](../10-data-quality/overview.ru.md). `MERGE` — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [ClickHouse](../../../clickhouse/overview.ru.md)

## Источники

- [delta-rs: Python usage](https://delta-io.github.io/delta-rs/)
- [Delta Lake: Documentation](https://docs.delta.io/latest/index.html)
- [Apache Iceberg: Docs](https://iceberg.apache.org/docs/latest/)
