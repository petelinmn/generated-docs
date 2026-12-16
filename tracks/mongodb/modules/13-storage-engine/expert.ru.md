---
title: "Движок хранения: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 13-storage-engine
part: 3
tags: [mongodb, wiredtiger, compression, cache, journal]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Движок хранения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## MVCC

Чтение видит снимок, писатели не блокируют читателей. Конфликт на одном документе даёт `WriteConflict`, и сервер повторяет одиночные операции сам. Долгие транзакции и курсоры не дают удалить старые версии и раздувают кэш.

## Вытеснение

Когда кэш заполнен примерно на 80% (или 5% «грязных» страниц), потоки вытеснения начинают освобождать его; при 95% (20% грязных) к работе привлекаются потоки приложения — растут задержки.

## Восстановление

После сбоя берётся последняя контрольная точка и применяется journal.

## Справочник

| Настройка | Смысл |
|---|---|
| `storage.wiredTiger.engineConfig.cacheSizeGB` | размер кэша |
| `blockCompressor` | `none`, `snappy`, `zlib`, `zstd` |
| `storage.journal.commitIntervalMs` | частота сброса journal |

| Команда | Что показывает |
|---|---|
| `db.serverStatus().wiredTiger` | кэш, вытеснение |
| `db.coll.stats()` | размеры и индексы |
| `compact` | дефрагментация коллекции |

## Подвохи

### Подвох 1. Кэш в контейнере

Ограничьте `cacheSizeGB` по лимиту контейнера и оставьте память другим буферам.

### Подвох 2. Размер данных против диска

`size` — несжатые данные, `storageSize` — занятое на диске.

### Подвох 3. `compact` как привычка

Обычно не нужен: место переиспользуется; команда нагружает узел.

## Чек-лист code review

- [ ] Размер кэша соответствует машине
- [ ] Сжатие выбрано по данным
- [ ] Мониторятся вытеснение и грязные страницы
- [ ] Диск с запасом под journal и индексы
- [ ] Долгие транзакции исключены
- [ ] Изменения проверены на реальном объёме

## Вопросы с собеседований

**1. Какой движок по умолчанию?**

<details><summary>Ответ</summary>

WiredTiger.

</details>

**2. Что такое checkpoint?**

<details><summary>Ответ</summary>

Согласованный снимок в файлах данных.

</details>

**3. Зачем journal?**

<details><summary>Ответ</summary>

Восстановить изменения после контрольной точки.

</details>

**4. Размер кэша по умолчанию?**

<details><summary>Ответ</summary>

Половина (RAM − 1 ГБ), минимум 256 МБ.

</details>

**5. Чем `zstd` лучше snappy?**

<details><summary>Ответ</summary>

Сжимает сильнее, дороже по CPU.

</details>

**6. Подвох: уменьшается ли файл после `deleteMany`?**

<details><summary>Ответ</summary>

Не сразу.

</details>

**7. Что такое MVCC?**

<details><summary>Ответ</summary>

Чтение снимков без блокировки читателей.

</details>

**8. Где индексы?**

<details><summary>Ответ</summary>

В отдельных файлах с префиксным сжатием.

</details>

**9. Что происходит при переполнении кэша?**

<details><summary>Ответ</summary>

Вытеснение, рост задержек.

</details>

**10. Что вредит кэшу?**

<details><summary>Ответ</summary>

Долгие транзакции и горячие большие документы.

</details>

## Шпаргалка

```text
WiredTiger: B-tree, compression (snappy default), MVCC
cache = 50% of (RAM - 1 GB), min 256 MB
journal + checkpoint every 60 s
stats(): size (uncompressed) vs storageSize (on disk)
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: WiredTiger storage engine](https://www.mongodb.com/docs/manual/core/wiredtiger/)
- [MongoDB Manual: Journaling](https://www.mongodb.com/docs/manual/core/journaling/)
- [MongoDB Manual: compact](https://www.mongodb.com/docs/manual/reference/command/compact/)
