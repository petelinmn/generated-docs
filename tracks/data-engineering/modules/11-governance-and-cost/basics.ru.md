---
title: "Управление данными и стоимость: базовая теория"
lang: ru
track: data-engineering
kind: module
doc: basics
slug: 11-governance-and-cost
part: 3
tags: [data-engineering, data-governance, data-catalog, pii, access-control, cost-optimization]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Управление данными и стоимость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-data-warehouse-modeling/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В хранилище «Лавки чая» триста таблиц. Новый аналитик выбирает между `sales`, `sales_v2` и `sales_final`. Адреса электронной почты видны всем. Счёт за облако вырос вдвое, и никто не знает почему.

К концу модуля читатель может навести базовый порядок: владельцы и описания, ограничение доступа, защита персональных данных и контроль расходов.

## Модель

Библиотека: каталог говорит, что есть и где; у отделов есть хранители; часть фондов выдают не всем; старое списывают по правилам; за площадь платят.

```mermaid
flowchart LR
  C["catalog: what and whose"] --> A["access: who may see"] --> R["retention: how long"] --> M["cost: what it takes"]
```

## Основные понятия

**Каталог данных** — список наборов с описаниями, владельцами и происхождением.

**Владелец** — тот, кто отвечает за смысл и качество набора.

**Персональные данные** (PII) — всё, что позволяет узнать человека прямо или вместе с другими сведениями.

**Минимальные привилегии** — доступ только к тому, что нужно для работы.

**Маскирование** — показывать часть значения. **Псевдонимизация** — заменять идентификатор на устойчивый код, оставляя возможность соединять таблицы.

**Срок хранения** — через сколько данные удаляются.

## Защита идентификатора и цена чтения

```python
import hashlib, hmac, os, tempfile
import duckdb

KEY = b"keep-this-in-a-secret-store"
emails = ["anna@example.com", "boris@example.com"]

def plain_hash(value):
    return hashlib.sha256(value.encode()).hexdigest()[:12]

def keyed_hash(value):
    return hmac.new(KEY, value.encode(), hashlib.sha256).hexdigest()[:12]

# anyone who can guess the address can reverse a plain hash
guess = "anna@example.com"
print("plain hash found by guessing:", plain_hash(guess) == plain_hash(emails[0]))
print("keyed values:", [keyed_hash(e) for e in emails])
print("same person joins across tables:", keyed_hash("anna@example.com") == keyed_hash(emails[0]))

# cost: how much is read with and without partitions
os.chdir(tempfile.mkdtemp())
con = duckdb.connect()
con.execute("""COPY (SELECT i AS id, DATE '2026-01-01' + CAST(i % 90 AS INTEGER) AS day, i % 100 AS total
    FROM range(900000) t(i)) TO 'sales' (FORMAT parquet, PARTITION_BY (day))""")
sizes = {d: sum(os.path.getsize(os.path.join("sales", d, f)) for f in os.listdir(os.path.join("sales", d)))
         for d in os.listdir("sales")}
print("partitions:", len(sizes))
print(f"one day is {100 * sizes['day=2026-03-01'] / sum(sizes.values()):.1f}% of the bytes")
```

```text
plain hash found by guessing: True
keyed values: ['ce1c0bf43e70', 'db6d72f51be5']
same person joins across tables: True
partitions: 90
one day is 1.1% of the bytes
```

Разбор:

- Обычный SHA-256 адреса раскрывается перебором: достаточно угадать адрес и сравнить. Списки утёкших адресов делают это массовым.
- HMAC с секретным ключом нельзя воспроизвести без ключа, а одинаковые адреса дают одинаковый код, поэтому соединения работают.
- Псевдонимизированные данные остаются персональными: владелец ключа может сопоставить их с людьми.
- Из 90 партиций запрос за один день читает около 1% байт. Без фильтра по дате — всё.

## Из чего складываются расходы

| Статья | Что уменьшает |
|---|---|
| хранение | сроки, удаление копий, сжатие |
| вычисления | фильтр по партиции, только нужные столбцы, инкремент |
| простой | автоостановка кластеров |
| пересылка между регионами | держать вычисления рядом с данными |

Начинают с измерения: какие запросы и таблицы дают основную часть счёта.

## Уровни доступа

| Слой | Кто |
|---|---|
| сырые данные с PII | конвейер и немногие инженеры |
| очищенные, псевдонимизированные | аналитики |
| агрегированные витрины | все сотрудники |

Права выдают ролям, а не людям, и периодически пересматривают.

> ⚠️ Проверить: требования законов (например, GDPR) зависят от страны и случая; здесь описаны инженерные приёмы, а не юридические обязанности.

## Когда что делать

Маленькой команде достаточно описаний в репозитории, ролей и бюджета с уведомлением. Отдельный каталог (DataHub, OpenMetadata) окупается, когда найти данные стало заметной проблемой.

## Попробуйте сами

<details>
<summary>Смените <code>KEY</code> и посчитайте коды снова.</summary>

Коды изменятся: старые и новые таблицы перестанут соединяться. Смену ключа нужно планировать.

</details>

<details>
<summary>Приведите адрес к <code>Anna@Example.com</code>.</summary>

Код другой. Значения нужно приводить к одному виду до хеширования.

</details>

<details>
<summary>Партиционируйте по <code>id</code> вместо дня.</summary>

Получились бы сотни тысяч крошечных каталогов: запись и чтение станут очень медленными. Не запускайте на этом объёме.

</details>

## Ошибки новичка

- ❌ Хеш без ключа как «анонимизация».
- ❌ Боевые персональные данные в тестовой среде.
- ❌ Хранить всё вечно.
- ❌ Таблицы без владельца.
- ❌ Узнавать о расходах из счёта.

## Итоги

- Владелец и описание у каждого набора.
- Доступ по ролям и минимуму.
- Идентификаторы — под ключом, а лучше не собирать.
- Расходы измеряют и привязывают к владельцам.

Это последний модуль трека. Маскирование и удаление по запросу — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Identity](../../../identity/overview.ru.md)

## Источники

- [Python: hmac](https://docs.python.org/3/library/hmac.html)
- [ICO: Pseudonymisation](https://ico.org.uk/for-organisations/uk-gdpr-guidance-and-resources/data-sharing/anonymisation/pseudonymisation/)
- [DuckDB: Partitioned writes](https://duckdb.org/docs/stable/data/partitioning/partitioned_writes)
