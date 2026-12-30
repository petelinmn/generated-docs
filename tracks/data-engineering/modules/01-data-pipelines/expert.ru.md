---
title: "Конвейеры данных: экспертная теория"
lang: ru
track: data-engineering
kind: module
doc: expert
slug: 01-data-pipelines
part: 1
tags: [data-engineering, etl, elt, batch-processing, stream-processing, idempotency]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Конвейеры данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Гарантии доставки

At-most-once теряет, at-least-once дублирует. «Ровно один раз» по результату получают из at-least-once и идемпотентной записи или из транзакции, охватывающей и результат, и позицию чтения.

## Атомарная публикация

Транзакция; запись во временную таблицу с переименованием; подмена партиции. Для файлов — запись в новый каталог и переключение указателя.

## Lambda и Kappa

Lambda держит пакетный и потоковый пути; Kappa — один потоковый с переигрыванием журнала. Два пути — две реализации логики, которые расходятся.

## Подвохи

- «Вчера» зависит от часового пояса.
- Время события и время загрузки различаются.
- Источник исправляет старые записи.
- Пустой ответ API выглядит как успешная загрузка.
- Два одновременных запуска одного периода конфликтуют.

## Компромиссы

Свежесть, полнота и стоимость: чем раньше считаем, тем больше данных ещё не пришло.

## Code review

Плохо:

```python
day = date.today() - timedelta(days=1)
rows = api.get_orders(day)
for r in rows:
    db.execute("INSERT INTO orders_raw VALUES (?, ?)", (r["id"], r["total"]))
```

Замечания: дату нельзя задать; повтор дублирует; часовой пояс сервера; нет транзакции и проверки пустого ответа.

Лучше: день — параметр; замена периода или upsert в транзакции; пустой ответ считается подозрительным.

## Чек-лист code review

- Можно ли перезапустить любой период?
- Атомарна ли запись?
- Что с опоздавшими и плохими строками?
- Кто и как узнает о сбое?

## Вопросы с собеседований

**1. ETL против ELT?**

<details><summary>Ответ</summary>

Преобразование до загрузки или внутри хранилища.

</details>

**2. Что такое идемпотентность?**

<details><summary>Ответ</summary>

Повтор не меняет результат.

</details>

**3. Зачем сырой слой?**

<details><summary>Ответ</summary>

Пересчитать после исправления ошибки.

</details>

**4. Когда нужен поток?**

<details><summary>Ответ</summary>

Когда реакция нужна за секунды.

</details>

**5. Как получить «ровно один раз»?**

<details><summary>Ответ</summary>

At-least-once плюс идемпотентность или общая транзакция.

</details>

**6. Что такое backfill?**

<details><summary>Ответ</summary>

Загрузка прошлых периодов.

</details>

**7. Что делать с плохой строкой?**

<details><summary>Ответ</summary>

Отложить, сообщить, не терять.

</details>

**8. Время события или обработки?**

<details><summary>Ответ</summary>

Для бизнес-метрик — события.

</details>

**9. Чем плоха Lambda?**

<details><summary>Ответ</summary>

Двойная логика.

</details>

**10. Что такое SLA свежести?**

<details><summary>Ответ</summary>

К какому времени данные готовы.

</details>

**11. Почему не отчёты по боевой базе?**

<details><summary>Ответ</summary>

Нагрузка и нет истории.

</details>

## Шпаргалка

- Параметр периода → сырой слой → атомарная запись → проверка → сигнал.

## Связанные материалы

- [Распределённые системы](../../../distributed-systems/overview.ru.md)

## Источники

- [Kafka: Message delivery semantics](https://kafka.apache.org/documentation/#semantics)
- [Questioning the Lambda Architecture](https://www.oreilly.com/radar/questioning-the-lambda-architecture/)
